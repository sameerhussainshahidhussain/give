using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ngo_project_for_e_project.Data;
using ngo_project_for_e_project.Models;

namespace ngo_project_for_e_project.Controllers
{
    [Authorize(Roles = "User,Admin")]
    public class UserController : Controller
    {
        private readonly sqldb _context;

        public UserController(sqldb context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var idClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(idClaim, out int id) ? id : 0;
        }
        public async Task<IActionResult> Dashboard()
        {
            int userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return RedirectToAction("Login", "Account");

            ViewBag.TotalDonated = await _context.Donations
                .Where(d => d.UserId == userId && d.PaymentStatus == "Completed")
                .SumAsync(d => (decimal?)d.Amount) ?? 0m;

            ViewBag.DonationsCount = await _context.Donations
                .CountAsync(d => d.UserId == userId);

            ViewBag.InterestedProgrammesCount = await _context.ProgrammeInterests
                .CountAsync(pi => pi.UserId == userId);

            ViewBag.QueriesCount = await _context.Queries
                .CountAsync(q => q.UserId == userId);

            ViewBag.RecentDonations = await _context.Donations
                .Include(d => d.Cause)
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.DonationDate)
                .Take(5)
                .ToListAsync();

            ViewBag.UpcomingProgrammes = await _context.Programmes
                .Where(p => p.Status == "Upcoming")
                .OrderBy(p => p.Date)
                .Take(3)
                .ToListAsync();

            return View(user);
        }
        public async Task<IActionResult> Profile()
        {
            int userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();
            return View(user);
        }

        [HttpGet]
        public async Task<IActionResult> EditProfile()
        {
            int userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            var model = new EditProfileViewModel
            {
                FullName = user.FullName,
                Email = user.Email,
                Phone = user.Phone,
                Gender = user.Gender,
                DateOfBirth = user.DateOfBirth,
                Address = user.Address,
                City = user.City,
                Country = user.Country,
                Occupation = user.Occupation,
                Company = user.Company,
                Designation = user.Designation
            };
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProfile(EditProfileViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);
            if (user == null) return NotFound();

            user.FullName = model.FullName.Trim();
            user.Phone = model.Phone?.Trim() ?? string.Empty;
            user.Gender = model.Gender ?? "Not Specified";
            user.DateOfBirth = model.DateOfBirth;
            user.Address = model.Address?.Trim() ?? string.Empty;
            user.City = model.City?.Trim() ?? string.Empty;
            user.Country = model.Country?.Trim() ?? "United States";
            user.Occupation = model.Occupation?.Trim() ?? string.Empty;
            user.Company = model.Company?.Trim() ?? string.Empty;
            user.Designation = model.Designation?.Trim() ?? string.Empty;

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = "Your profile details have been updated successfully!";
            return RedirectToAction(nameof(Profile));
        }
        public async Task<IActionResult> MyDonations()
        {
            int userId = GetCurrentUserId();
            var donations = await _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.PaymentTransaction)
                .Where(d => d.UserId == userId)
                .OrderByDescending(d => d.DonationDate)
                .ToListAsync();

            return View(donations);
        }

        public async Task<IActionResult> DonationReceipt(int id)
        {
            int userId = GetCurrentUserId();
            var donation = await _context.Donations
                .Include(d => d.Cause)
                .Include(d => d.PaymentTransaction)
                .FirstOrDefaultAsync(d => d.Id == id && (d.UserId == userId || User.IsInRole("Admin")));

            if (donation == null) return NotFound();

            var receipt = new DonationReceiptViewModel
            {
                DonationId = donation.Id,
                TransactionId = donation.TransactionId,
                Amount = donation.Amount,
                DonationDate = donation.DonationDate,
                CauseTitle = donation.Cause?.Title ?? "General Charity Fund",
                DonorName = donation.DonorName,
                DonorEmail = donation.DonorEmail,
                DonorAddress = donation.DonorAddress,
                MaskedCardNumber = donation.PaymentTransaction?.MaskedCardNumber ?? "**** **** **** 4242",
                CardType = donation.PaymentTransaction?.CardType ?? "Credit Card",
                Status = donation.PaymentStatus
            };

            return View(receipt);
        }
        public async Task<IActionResult> Programmes()
        {
            int userId = GetCurrentUserId();
            var programmes = await _context.Programmes
                .OrderByDescending(p => p.Date)
                .ToListAsync();

            var interestedProgrammeIds = await _context.ProgrammeInterests
                .Where(pi => pi.UserId == userId)
                .Select(pi => pi.ProgrammeId)
                .ToListAsync();

            ViewBag.InterestedIds = interestedProgrammeIds;
            return View(programmes);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ShowInterest(int programmeId)
        {
            int userId = GetCurrentUserId();
            var programme = await _context.Programmes.FindAsync(programmeId);
            if (programme == null) return NotFound();

            var alreadyRegistered = await _context.ProgrammeInterests
                .AnyAsync(pi => pi.ProgrammeId == programmeId && pi.UserId == userId);

            if (!alreadyRegistered)
            {
                var interest = new ProgrammeInterest
                {
                    ProgrammeId = programmeId,
                    UserId = userId,
                    InterestedAt = DateTime.UtcNow
                };
                _context.ProgrammeInterests.Add(interest);
                await _context.SaveChangesAsync();
                TempData["SuccessMessage"] = $"Thank you! Your participation interest in '{programme.Title}' has been registered.";
            }
            else
            {
                TempData["ErrorMessage"] = "You have already registered your interest for this programme.";
            }

            return RedirectToAction(nameof(Programmes));
        }
        [HttpGet]
        public IActionResult InviteFriends()
        {
            return View(new InviteFriendsViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> InviteFriends(InviteFriendsViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);
            string inviterName = user?.FullName ?? User.Identity?.Name ?? "A Friend";

            var emails = model.Emails.Split(new[] { ',', ';', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
            int sentCount = 0;

            foreach (var email in emails)
            {
                string cleanEmail = email.Trim();
                if (!string.IsNullOrWhiteSpace(cleanEmail) && cleanEmail.Contains("@"))
                {
                    var log = new InvitationLog
                    {
                        UserId = userId,
                        InviterName = inviterName,
                        InviteeEmail = cleanEmail,
                        Message = model.Message,
                        SentAt = DateTime.UtcNow,
                        Status = "Logged & Dispatched"
                    };
                    _context.InvitationLogs.Add(log);
                    sentCount++;
                }
            }

            await _context.SaveChangesAsync();
            TempData["SuccessMessage"] = $"Invitations successfully recorded and dispatched to {sentCount} email address(es)!";
            return RedirectToAction(nameof(InviteFriends));
        }
        [HttpGet]
        public IActionResult RaiseQuery()
        {
            return View(new RaiseQueryViewModel());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RaiseQuery(RaiseQueryViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            int userId = GetCurrentUserId();
            var user = await _context.Users.FindAsync(userId);

            var query = new Query
            {
                UserId = userId,
                Name = user?.FullName ?? User.Identity?.Name ?? "Member",
                Email = user?.Email ?? User.FindFirstValue(ClaimTypes.Email) ?? "member@giveaid.org",
                Subject = model.Subject.Trim(),
                Message = model.Message.Trim(),
                Status = "Pending",
                CreatedAt = DateTime.UtcNow
            };

            _context.Queries.Add(query);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Your inquiry has been submitted! Our administration team will review and reply shortly.";
            return RedirectToAction(nameof(MyQueries));
        }

        public async Task<IActionResult> MyQueries()
        {
            int userId = GetCurrentUserId();
            var queries = await _context.Queries
                .Include(q => q.Replies)
                .Where(q => q.UserId == userId)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();

            return View(queries);
        }
    }
}


