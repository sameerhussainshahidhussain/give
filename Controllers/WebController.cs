using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ngo_project_for_e_project.Data;
using ngo_project_for_e_project.Helpers;
using ngo_project_for_e_project.Models;

namespace ngo_project_for_e_project.Controllers
{
    public class WebController : Controller
    {
        private readonly sqldb _context;

        public WebController(sqldb context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index()
        {
            ViewBag.TotalDonations = await _context.Donations.SumAsync(d => (decimal?)d.Amount) ?? 0m;
            ViewBag.TotalNgos = await _context.Ngos.CountAsync();
            ViewBag.TotalProgrammes = await _context.Programmes.CountAsync();
            ViewBag.TotalUsers = await _context.Users.CountAsync(u => u.Role == "User");

            ViewBag.FeaturedCauses = await _context.Causes
                .Where(c => c.IsActive)
                .OrderByDescending(c => c.RaisedAmount)
                .Take(6)
                .ToListAsync();

            ViewBag.UpcomingProgrammes = await _context.Programmes
                .Where(p => p.Status == "Upcoming")
                .OrderBy(p => p.Date)
                .Take(3)
                .ToListAsync();

            ViewBag.AssociatedNgos = await _context.Ngos
                .Where(n => n.IsApproved)
                .Take(6)
                .ToListAsync();

            ViewBag.Partners = await _context.Partners
                .Take(6)
                .ToListAsync();

            ViewBag.GalleryItems = await _context.GalleryItems
                .Take(6)
                .ToListAsync();

            return View();
        }
        [HttpGet]
        public async Task<IActionResult> donate(string? cause = null)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["ErrorMessage"] = "Please sign in to your account first to make a donation.";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("donate", "Web", new { cause = cause }) });
            }

            var causes = await _context.Causes.Where(c => c.IsActive).ToListAsync();
            ViewBag.Causes = causes;

            int selectedCauseId = 0;
            if (!string.IsNullOrWhiteSpace(cause))
            {
                var match = causes.FirstOrDefault(c => c.Slug.Equals(cause, StringComparison.OrdinalIgnoreCase)
                                                    || c.Category.Equals(cause, StringComparison.OrdinalIgnoreCase));
                if (match != null) selectedCauseId = match.Id;
            }
            if (selectedCauseId == 0 && causes.Any())
            {
                selectedCauseId = causes.First().Id;
            }

            var model = new DonateViewModel
            {
                CauseId = selectedCauseId,
                Amount = 100
            };
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (int.TryParse(idClaim, out int uId))
            {
                var user = await _context.Users.FindAsync(uId);
                if (user != null)
                {
                    model.DonorName = user.FullName;
                    model.DonorEmail = user.Email;
                    model.DonorPhone = user.Phone;
                    model.DonorAddress = $"{user.Address}, {user.City}, {user.Country}";
                }
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> donate(DonateViewModel model)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["ErrorMessage"] = "Please sign in to your account first to make a donation.";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("donate", "Web") });
            }

            var causes = await _context.Causes.Where(c => c.IsActive).ToListAsync();
            ViewBag.Causes = causes;

            var cardDigits = System.Text.RegularExpressions.Regex.Replace(model.CardNumber ?? string.Empty, @"[^\d]", "");
            if (cardDigits.Length != 16)
            {
                ModelState.AddModelError("CardNumber", "Invalid card number. Please provide a valid 16-digit credit/debit card number.");
            }
            var now = DateTime.Now;
            if (model.ExpiryYear < now.Year || (model.ExpiryYear == now.Year && model.ExpiryMonth < now.Month))
            {
                ModelState.AddModelError("ExpiryMonth", "The specified card expiry date has already expired.");
            }
            if (string.IsNullOrWhiteSpace(model.CVV) || model.CVV.Length < 3 || model.CVV.Length > 4)
            {
                ModelState.AddModelError("CVV", "CVV code must be 3 or 4 numeric digits.");
            }

            var causeObj = await _context.Causes.FindAsync(model.CauseId);
            if (causeObj == null)
            {
                ModelState.AddModelError("CauseId", "Please select a valid welfare cause.");
            }

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int? currentUserId = null;
            if (User.Identity?.IsAuthenticated == true)
            {
                var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(idClaim, out int parsedId) && await _context.Users.AnyAsync(u => u.Id == parsedId))
                {
                    currentUserId = parsedId;
                }
            }

            string txnId = "TXN-" + Guid.NewGuid().ToString("N").Substring(0, 10).ToUpper();
            var donation = new Donation
            {
                UserId = currentUserId,
                CauseId = model.CauseId,
                Amount = model.Amount,
                DonationDate = DateTime.UtcNow,
                DonorName = model.DonorName.Trim(),
                DonorEmail = model.DonorEmail.Trim(),
                DonorPhone = model.DonorPhone?.Trim() ?? string.Empty,
                DonorAddress = model.DonorAddress?.Trim() ?? string.Empty,
                PaymentStatus = "Completed",
                TransactionId = txnId,
                Note = model.Note,
                PaymentTransaction = new PaymentTransaction
                {
                    TransactionId = txnId,
                    CardType = model.CardType,
                    CardHolderName = model.CardHolderName.Trim().ToUpper(),
                    MaskedCardNumber = SecurityHelper.MaskCardNumber(model.CardNumber),
                    Last4Digits = SecurityHelper.GetLast4Digits(model.CardNumber),
                    ExpiryMonth = model.ExpiryMonth,
                    ExpiryYear = model.ExpiryYear,
                    Amount = model.Amount,
                    Status = "Success",
                    CreatedAt = DateTime.UtcNow
                }
            };

            try
            {
                _context.Donations.Add(donation);
                causeObj!.RaisedAmount += model.Amount;
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, $"Unable to save donation: {ex.GetBaseException().Message}");
                return View(model);
            }

            TempData["SuccessMessage"] = $"Donation of ${model.Amount:N2} processed successfully! Transaction ID: {txnId}";
            return RedirectToAction(nameof(DonationSuccess), new { id = donation.Id });
        }

        public async Task<IActionResult> DonationSuccess(int id)
        {
            var donation = await _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.PaymentTransaction)
                .FirstOrDefaultAsync(d => d.Id == id);

            if (donation == null) return RedirectToAction(nameof(Index));

            var receipt = new DonationReceiptViewModel
            {
                DonationId = donation.Id,
                TransactionId = donation.TransactionId,
                Amount = donation.Amount,
                DonationDate = donation.DonationDate,
                CauseTitle = donation.Cause?.Title ?? "Humanitarian Fund",
                DonorName = donation.DonorName,
                DonorEmail = donation.DonorEmail,
                DonorAddress = donation.DonorAddress,
                MaskedCardNumber = donation.PaymentTransaction?.MaskedCardNumber ?? "**** **** **** 4242",
                CardType = donation.PaymentTransaction?.CardType ?? "Credit Card",
                Status = donation.PaymentStatus
            };

            return View(receipt);
        }
        private async Task<IActionResult> RenderAboutPage(string slug, string defaultTitle)
        {
            var page = await _context.AboutPages.FirstOrDefaultAsync(p => p.Slug == slug);
            if (page == null)
            {
                page = new AboutPage
                {
                    Slug = slug,
                    Title = defaultTitle,
                    Subtitle = "Give-AID Global Welfare Foundation",
                    Content = "<p>Content is being updated by the administration team.</p>"
                };
            }
            return View(page);
        }

        public async Task<IActionResult> about_what_we_do() => await RenderAboutPage("what-we-do", "What We Do");
        public async Task<IActionResult> about_mission() => await RenderAboutPage("mission", "Our Mission & Vision");
        public async Task<IActionResult> about_team() => await RenderAboutPage("team", "Executive Leadership Team");
        public async Task<IActionResult> about_career() => await RenderAboutPage("career", "Careers With Us");
        public async Task<IActionResult> about_achievements() => await RenderAboutPage("achievements", "Our Achievements");
        public async Task<IActionResult> about_supporters() => await RenderAboutPage("supporters", "Supporters & Patrons");
        public async Task<IActionResult> about_read() => await RenderAboutPage("read", "Read About Give-AID");
        public async Task<IActionResult> help_centre(string? search)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["ErrorMessage"] = "Please sign in to your account first to access the Help Centre.";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("help_centre", "Web", new { search = search }) });
            }

            var query = _context.HelpArticles.Where(h => h.IsActive).AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(h => h.Question.Contains(search) || h.Answer.Contains(search));
            }
            var faqs = await query.OrderBy(h => h.SortOrder).ToListAsync();
            ViewBag.SearchTerm = search;
            return View(faqs);
        }
        public async Task<IActionResult> ngo_directory(string? city, string? search)
        {
            var query = _context.Ngos.Where(n => n.IsApproved).AsQueryable();

            if (!string.IsNullOrWhiteSpace(city))
            {
                query = query.Where(n => n.City.ToLower() == city.ToLower());
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(n => n.Name.Contains(search) || n.Description.Contains(search) || n.City.Contains(search));
            }

            var ngos = await query.OrderBy(n => n.Name).ToListAsync();
            ViewBag.Cities = await _context.Ngos.Select(n => n.City).Distinct().ToListAsync();
            ViewBag.SelectedCity = city;
            ViewBag.SearchTerm = search;
            return View(ngos);
        }
        public async Task<IActionResult> partners()
        {
            var partners = await _context.Partners.OrderBy(p => p.Name).ToListAsync();
            return View(partners);
        }
        public async Task<IActionResult> programmes(string? status)
        {
            var query = _context.Programmes.AsQueryable();
            if (!string.IsNullOrWhiteSpace(status))
            {
                query = query.Where(p => p.Status.ToLower() == status.ToLower());
            }

            var list = await query.OrderByDescending(p => p.Date).ToListAsync();
            ViewBag.SelectedStatus = status;
            if (User.Identity?.IsAuthenticated == true)
            {
                var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
                if (int.TryParse(idClaim, out int uId))
                {
                    ViewBag.UserInterests = await _context.ProgrammeInterests
                        .Where(pi => pi.UserId == uId)
                        .Select(pi => pi.ProgrammeId)
                        .ToListAsync();
                }
            }

            return View(list);
        }

        public async Task<IActionResult> events()
        {
            var upcoming = await _context.Programmes
                .Where(p => p.Status == "Upcoming")
                .OrderBy(p => p.Date)
                .ToListAsync();
            return View(upcoming);
        }
        public async Task<IActionResult> gallery(string? category)
        {
            var query = _context.GalleryItems.AsQueryable();
            if (!string.IsNullOrWhiteSpace(category))
            {
                query = query.Where(g => g.Category.ToLower() == category.ToLower());
            }

            var items = await query.OrderByDescending(g => g.UploadedAt).ToListAsync();
            ViewBag.Categories = await _context.GalleryItems.Select(g => g.Category).Distinct().ToListAsync();
            ViewBag.SelectedCategory = category;
            return View(items);
        }
        [HttpGet]
        public IActionResult contact()
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["ErrorMessage"] = "Please sign in to your account first to contact us or submit a query.";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("contact", "Web") });
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> contact(ContactMessage model)
        {
            if (User.Identity?.IsAuthenticated != true)
            {
                TempData["ErrorMessage"] = "Please sign in to your account first.";
                return RedirectToAction("Login", "Account", new { returnUrl = Url.Action("contact", "Web") });
            }

            if (ModelState.IsValid)
            {
                model.SentAt = DateTime.UtcNow;
                model.IsRead = false;
                _context.ContactMessages.Add(model);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Thank you! Your message has been sent to our humanitarian support desk. We will get back to you shortly.";
                return RedirectToAction(nameof(contact));
            }
            return View(model);
        }
    }
}

