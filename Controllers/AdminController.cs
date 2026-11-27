using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ngo_project_for_e_project.Data;
using ngo_project_for_e_project.Models;

namespace ngo_project_for_e_project.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly sqldb _context;
        private readonly IWebHostEnvironment _env;

        public AdminController(sqldb context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }
        public async Task<IActionResult> Dashboard()
        {
            ViewBag.TotalDonationsAmount = await _context.Donations.SumAsync(d => (decimal?)d.Amount) ?? 0m;
            ViewBag.TotalDonationsCount = await _context.Donations.CountAsync();
            ViewBag.TotalNgosCount = await _context.Ngos.CountAsync();
            ViewBag.TotalProgrammesCount = await _context.Programmes.CountAsync();
            ViewBag.TotalUsersCount = await _context.Users.CountAsync(u => u.Role == "User");
            ViewBag.PendingQueriesCount = await _context.Queries.CountAsync(q => q.Status == "Pending");

            ViewBag.RecentDonations = await _context.Donations
                .Include(d => d.Cause)
                .OrderByDescending(d => d.DonationDate)


                  
                .Take(5)
                .ToListAsync();

            ViewBag.CausesList = await _context.Causes.OrderByDescending(c => c.RaisedAmount).Take(4).ToListAsync();
            ViewBag.RecentQueries = await _context.Queries.OrderByDescending(q => q.CreatedAt).Take(5).ToListAsync();

            return View();
        }
        public async Task<IActionResult> Causes()
        {
            var causes = await _context.Causes.OrderByDescending(c => c.Id).ToListAsync();
            return View(causes);
        }

        [HttpGet]
        public IActionResult CreateCause()
        {
            return View(new Cause());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateCause(Cause cause)
        {
            if (ModelState.IsValid)
            {
                if (string.IsNullOrWhiteSpace(cause.Slug))
                {
                    cause.Slug = cause.Title.ToLower().Replace(" ", "-");
                }
                _context.Causes.Add(cause);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cause created successfully!";
                return RedirectToAction(nameof(Causes));
            }
            return View(cause);
        }

        [HttpGet]
        public async Task<IActionResult> EditCause(int id)
        {
            var cause = await _context.Causes.FindAsync(id);
            if (cause == null) return NotFound();
            return View(cause);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditCause(Cause cause)
        {
            if (ModelState.IsValid)
            {
                _context.Update(cause);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cause updated successfully!";
                return RedirectToAction(nameof(Causes));
            }
            return View(cause);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteCause(int id)
        {
            var cause = await _context.Causes.FindAsync(id);
            if (cause != null)
            {
                _context.Causes.Remove(cause);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Cause deleted successfully.";
            }
            return RedirectToAction(nameof(Causes));
        }
        public async Task<IActionResult> Donations(int? causeId, string? search)
        {
            var query = _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.PaymentTransaction)
                .AsQueryable();

            if (causeId.HasValue && causeId.Value > 0)
            {
                query = query.Where(d => d.CauseId == causeId.Value);
            }

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(d => d.DonorName.Contains(search) || d.DonorEmail.Contains(search) || d.TransactionId.Contains(search));
            }

            var list = await query.OrderByDescending(d => d.DonationDate).ToListAsync();
            ViewBag.Causes = await _context.Causes.ToListAsync();
            ViewBag.SelectedCauseId = causeId;
            ViewBag.SearchTerm = search;
            ViewBag.TotalSum = list.Sum(d => d.Amount);

            return View(list);
        }

        public async Task<IActionResult> ExportDonationsCsv()
        {
            var donations = await _context.Donations
                .Include(d => d.Cause)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();

            var sb = new StringBuilder();
            sb.AppendLine("DonationID,TransactionID,DonorName,DonorEmail,Amount,Cause,Date,Status");

            foreach (var item in donations)
            {
                sb.AppendLine($"{item.Id},\"{item.TransactionId}\",\"{item.DonorName}\",\"{item.DonorEmail}\",{item.Amount},\"{item.Cause?.Title}\",\"{item.DonationDate:yyyy-MM-dd HH:mm}\",\"{item.PaymentStatus}\"");
            }

            var bytes = Encoding.UTF8.GetBytes(sb.ToString());
            return File(bytes, "text/csv", $"GiveAid_Donations_{DateTime.UtcNow:yyyyMMdd_HHmm}.csv");
        }
        public async Task<IActionResult> Ngos()
        {
            var list = await _context.Ngos.OrderByDescending(n => n.Id).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult CreateNgo() => View(new Ngo());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateNgo(Ngo ngo)
        {
            if (ModelState.IsValid)
            {
                _context.Ngos.Add(ngo);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "NGO added successfully!";
                return RedirectToAction(nameof(Ngos));
            }
            return View(ngo);
        }

        [HttpGet]
        public async Task<IActionResult> EditNgo(int id)
        {
            var item = await _context.Ngos.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditNgo(Ngo ngo)
        {
            if (ModelState.IsValid)
            {
                _context.Update(ngo);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "NGO updated successfully!";
                return RedirectToAction(nameof(Ngos));
            }
            return View(ngo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteNgo(int id)
        {
            var item = await _context.Ngos.FindAsync(id);
            if (item != null)
            {
                _context.Ngos.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "NGO removed.";
            }
            return RedirectToAction(nameof(Ngos));
        }
        public async Task<IActionResult> Partners()
        {
            var list = await _context.Partners.OrderByDescending(p => p.Id).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult CreatePartner() => View(new Partner());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreatePartner(Partner partner)
        {
            if (ModelState.IsValid)
            {
                _context.Partners.Add(partner);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Partner added successfully!";
                return RedirectToAction(nameof(Partners));
            }
            return View(partner);
        }

        [HttpGet]
        public async Task<IActionResult> EditPartner(int id)
        {
            var item = await _context.Partners.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditPartner(Partner partner)
        {
            if (ModelState.IsValid)
            {
                _context.Update(partner);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Partner updated successfully!";
                return RedirectToAction(nameof(Partners));
            }
            return View(partner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeletePartner(int id)
        {
            var item = await _context.Partners.FindAsync(id);
            if (item != null)
            {
                _context.Partners.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Partner removed.";
            }
            return RedirectToAction(nameof(Partners));
        }
        public async Task<IActionResult> Programmes()
        {
            var list = await _context.Programmes.OrderByDescending(p => p.Date).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult CreateProgramme() => View(new Programme());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProgramme(Programme programme)
        {
            if (ModelState.IsValid)
            {
                _context.Programmes.Add(programme);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Programme created successfully!";
                return RedirectToAction(nameof(Programmes));
            }
            return View(programme);
        }

        [HttpGet]
        public async Task<IActionResult> EditProgramme(int id)
        {
            var item = await _context.Programmes.FindAsync(id);
            if (item == null) return NotFound();
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProgramme(Programme programme)
        {
            if (ModelState.IsValid)
            {
                _context.Update(programme);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Programme updated successfully!";
                return RedirectToAction(nameof(Programmes));
            }
            return View(programme);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProgramme(int id)
        {
            var item = await _context.Programmes.FindAsync(id);
            if (item != null)
            {
                _context.Programmes.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Programme deleted.";
            }
            return RedirectToAction(nameof(Programmes));
        }
        public async Task<IActionResult> ProgrammeInterests()
        {
            var list = await _context.ProgrammeInterests
                .Include(pi => pi.Programme)
                .Include(pi => pi.User)
                .OrderByDescending(pi => pi.InterestedAt)
                .ToListAsync();
            return View(list);
        }
        public async Task<IActionResult> Gallery()
        {
            var list = await _context.GalleryItems.OrderByDescending(g => g.UploadedAt).ToListAsync();
            return View(list);
        }

        [HttpGet]
        public IActionResult CreateGalleryItem() => View(new GalleryItem());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateGalleryItem(GalleryItem item, IFormFile? imageFile)
        {
            if (imageFile != null && imageFile.Length > 0)
            {
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                var ext = Path.GetExtension(imageFile.FileName).ToLowerInvariant();
                if (string.IsNullOrEmpty(ext) || !allowedExtensions.Contains(ext))
                {
                    ModelState.AddModelError(nameof(GalleryItem.ImageUrl), "Only .jpg, .jpeg, .png, .gif, and .webp image files are allowed.");
                }
                else if (imageFile.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError(nameof(GalleryItem.ImageUrl), "Image file size must be 10 MB or less.");
                }
                else
                {
                    var uploadsFolder = Path.Combine(_env.WebRootPath, "images", "gallery");
                    Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{Guid.NewGuid():N}{ext}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await imageFile.CopyToAsync(stream);
                    }

                    item.ImageUrl = $"/images/gallery/{fileName}";
                    ModelState.Remove(nameof(GalleryItem.ImageUrl));
                }
            }
            else if (string.IsNullOrWhiteSpace(item.ImageUrl))
            {
                ModelState.AddModelError(nameof(GalleryItem.ImageUrl), "Please browse and select an image from your computer or enter an Image URL.");
            }

            if (ModelState.IsValid)
            {
                item.UploadedAt = DateTime.UtcNow;
                _context.GalleryItems.Add(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Gallery image added successfully!";
                return RedirectToAction(nameof(Gallery));
            }
            return View(item);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteGalleryItem(int id)
        {
            var item = await _context.GalleryItems.FindAsync(id);
            if (item != null)
            {
                _context.GalleryItems.Remove(item);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Image removed from gallery.";
            }
            return RedirectToAction(nameof(Gallery));
        }
        public async Task<IActionResult> AboutPages()
        {
            var pages = await _context.AboutPages.OrderBy(p => p.Id).ToListAsync();
            return View(pages);
        }

        [HttpGet]
        public async Task<IActionResult> EditAboutPage(int id)
        {
            var page = await _context.AboutPages.FindAsync(id);
            if (page == null) return NotFound();
            return View(page);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditAboutPage(AboutPage page)
        {
            if (ModelState.IsValid)
            {
                page.LastUpdated = DateTime.UtcNow;
                _context.Update(page);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"About page '{page.Title}' updated successfully!";
                return RedirectToAction(nameof(AboutPages));
            }
            return View(page);
        }
        public async Task<IActionResult> HelpCentre()
        {
            var faqs = await _context.HelpArticles.OrderBy(h => h.SortOrder).ToListAsync();
            return View(faqs);
        }

        [HttpGet]
        public IActionResult CreateFaq() => View(new HelpArticle());

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateFaq(HelpArticle faq)
        {
            if (ModelState.IsValid)
            {
                _context.HelpArticles.Add(faq);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "FAQ created successfully!";
                return RedirectToAction(nameof(HelpCentre));
            }
            return View(faq);
        }

        [HttpGet]
        public async Task<IActionResult> EditFaq(int id)
        {
            var faq = await _context.HelpArticles.FindAsync(id);
            if (faq == null) return NotFound();
            return View(faq);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditFaq(HelpArticle faq)
        {
            if (ModelState.IsValid)
            {
                _context.Update(faq);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "FAQ updated successfully!";
                return RedirectToAction(nameof(HelpCentre));
            }
            return View(faq);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteFaq(int id)
        {
            var faq = await _context.HelpArticles.FindAsync(id);
            if (faq != null)
            {
                _context.HelpArticles.Remove(faq);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "FAQ deleted.";
            }
            return RedirectToAction(nameof(HelpCentre));
        }
        public async Task<IActionResult> ContactMessages()
        {
            var messages = await _context.ContactMessages.OrderByDescending(m => m.SentAt).ToListAsync();
            return View(messages);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> MarkMessageRead(int id)
        {
            var msg = await _context.ContactMessages.FindAsync(id);
            if (msg != null)
            {
                msg.IsRead = true;
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(ContactMessages));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteMessage(int id)
        {
            var msg = await _context.ContactMessages.FindAsync(id);
            if (msg != null)
            {
                _context.ContactMessages.Remove(msg);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = "Message deleted.";
            }
            return RedirectToAction(nameof(ContactMessages));
        }
        public async Task<IActionResult> Queries()
        {
            var queries = await _context.Queries
                .Include(q => q.Replies)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();
            return View(queries);
        }

        [HttpGet]
        public async Task<IActionResult> QueryDetails(int id)
        {
            var query = await _context.Queries
                .Include(q => q.Replies)
                .Include(q => q.User)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (query == null) return NotFound();
            return View(query);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReplyQuery(int queryId, string replyText)
        {
            if (string.IsNullOrWhiteSpace(replyText))
            {
                TempData["ErrorMessage"] = "Reply text cannot be blank.";
                return RedirectToAction(nameof(QueryDetails), new { id = queryId });
            }

            var query = await _context.Queries.FindAsync(queryId);
            if (query == null) return NotFound();

            var reply = new QueryReply
            {
                QueryId = queryId,
                ReplyText = replyText.Trim(),
                RepliedByAdminName = User.Identity?.Name ?? "Administrator",
                RepliedAt = DateTime.UtcNow
            };

            _context.QueryReplies.Add(reply);
            query.Status = "Replied";
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Reply sent and saved to user's portal successfully!";
            return RedirectToAction(nameof(QueryDetails), new { id = queryId });
        }
        public async Task<IActionResult> Users(string? search)
        {
            var query = _context.Users.AsQueryable();
            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(u => u.FullName.Contains(search) || u.Email.Contains(search) || u.City.Contains(search));
            }
            var list = await query.OrderByDescending(u => u.CreatedAt).ToListAsync();
            ViewBag.SearchTerm = search;
            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleUserStatus(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                if (user.Role == "Admin")
                {
                    TempData["ErrorMessage"] = "Cannot deactivate master administrator account.";
                    return RedirectToAction(nameof(Users));
                }
                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"User status updated to {(user.IsActive ? "Active" : "Inactive")}.";
            }
            return RedirectToAction(nameof(Users));
        }
        public async Task<IActionResult> Reports()
        {
            ViewBag.TotalDonations = await _context.Donations.SumAsync(d => (decimal?)d.Amount) ?? 0m;
            ViewBag.DonationCount = await _context.Donations.CountAsync();
            ViewBag.CausesCount = await _context.Causes.CountAsync();
            ViewBag.NgosCount = await _context.Ngos.CountAsync();
            ViewBag.ProgrammesCount = await _context.Programmes.CountAsync();
            ViewBag.MembersCount = await _context.Users.CountAsync(u => u.Role == "User");

            var causes = await _context.Causes
                .Select(c => new { c.Title, c.RaisedAmount, c.TargetAmount })
                .ToListAsync();

            ViewBag.CausesSummary = causes;
            return View();
        }
        public async Task<IActionResult> Settings()
        {
            var settings = await _context.SiteSettings.ToListAsync();
            return View(settings);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SaveSetting(string key, string value)
        {
            var setting = await _context.SiteSettings.FirstOrDefaultAsync(s => s.SettingKey == key);
            if (setting != null)
            {
                setting.SettingValue = value;
            }
            else
            {
                _context.SiteSettings.Add(new SiteSetting { SettingKey = key, SettingValue = value });
            }
            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Setting updated successfully!";
            return RedirectToAction(nameof(Settings));
        }
    }
}

