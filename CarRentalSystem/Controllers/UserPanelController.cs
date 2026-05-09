using CarRentalSystem.Data;
using CarRentalSystem.Models;
using CarRentalSystem.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace CarRentalSystem.Controllers
{
    [Authorize] //Only logged-in users can access
    public class UserPanelController : Controller
    {
        private readonly UserManager<Users> _userManager;
        private readonly AppDbContext _context;

        public UserPanelController(UserManager<Users> userManager, AppDbContext context)
        {
            _userManager = userManager;
            _context = context;
        }

        public async Task<IActionResult> Index()
        {
            //Get current user
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            //Get user's rental history
            var rentals = await _context.Rentals
                .Where(r => r.UserId == user.Id)
                .ToListAsync();

            //Pass both user info + rentals to view
            var model = new UserPanelViewModel
            {
                User = user,
                Rentals = rentals
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Update(UserPanelViewModel model)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user == null) return RedirectToAction("Login", "Account");

            // Update fields in-memory (not saved yet)
            user.FullName = model.User.FullName;
            user.Email = model.User.Email;
            user.UserName = model.User.Email; // Identity requires username

            // Handle password change (if NewPassword provided)
            if (!string.IsNullOrEmpty(model.NewPassword))
            {
                // If user supplied current password, prefer ChangePasswordAsync
                if (!string.IsNullOrEmpty(model.CurrentPassword))
                {
                    var changeResult = await _userManager.ChangePasswordAsync(user, model.CurrentPassword, model.NewPassword);
                    if (!changeResult.Succeeded)
                    {
                        foreach (var error in changeResult.Errors)
                            ModelState.AddModelError("", error.Description);

                        model.Rentals = await _context.Rentals
                            .Where(r => r.UserId == user.Id)
                            .ToListAsync();
                        return View("Index", model);
                    }
                }
                else
                {
                    // No current password supplied — fallback to reset token (like admin/forgot-password)
                    var token = await _userManager.GeneratePasswordResetTokenAsync(user);
                    var resetResult = await _userManager.ResetPasswordAsync(user, token, model.NewPassword);
                    if (!resetResult.Succeeded)
                    {
                        foreach (var error in resetResult.Errors)
                            ModelState.AddModelError("", error.Description);

                        model.Rentals = await _context.Rentals
                            .Where(r => r.UserId == user.Id)
                            .ToListAsync();
                        return View("Index", model);
                    }
                }
            }

            // Save profile changes
            var updateResult = await _userManager.UpdateAsync(user);
            if (!updateResult.Succeeded)
            {
                foreach (var error in updateResult.Errors)
                    ModelState.AddModelError("", error.Description);

                model.Rentals = await _context.Rentals
                    .Where(r => r.UserId == user.Id)
                    .ToListAsync();
                return View("Index", model);
            }

            // Reload rentals and show success
            model.Rentals = await _context.Rentals
                .Where(r => r.UserId == user.Id)
                .ToListAsync();

            ViewBag.Message = "Profile updated successfully!";
            return View("Index", model);
        }

    }
}
