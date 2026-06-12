using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using EventEaseSystem.Models;

namespace EventEase.Controllers
{
    // Only users in the "Admin" role can access this controller
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly RoleManager<IdentityRole> _roleManager;

        // Constructor injects UserManager and RoleManager
        public AdminController(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            _userManager = userManager;
            _roleManager = roleManager;
        }

        /// <summary>
        /// Displays a list of all registered users.
        /// Admin can view and manage roles for each user.
        /// </summary>
        public IActionResult Users()
        {
            var users = _userManager.Users.ToList();
            return View(users);
        }

        /// <summary>
        /// GET: Displays the Edit Roles page for a specific user.
        /// Admin can assign or remove roles for this user.
        /// </summary>
        /// <param name="id">User ID</param>
        public async Task<IActionResult> EditRoles(string id)
        {
            if (id == null) return NotFound(); // Return 404 if no user ID provided

            // Find the user by ID
            var user = await _userManager.FindByIdAsync(id);
            if (user == null) return NotFound(); // Return 404 if user not found

            // Build the ViewModel containing user info and role selection checkboxes
            var model = new EditRolesViewModel
            {
                UserId = user.Id,
                Email = user.Email,
                Roles = _roleManager.Roles.Select(r => new RoleSelection
                {
                    RoleName = r.Name,
                    // Check if the user already has this role
                    Selected = _userManager.IsInRoleAsync(user, r.Name).Result
                }).ToList()
            };

            return View(model);
        }

        /// <summary>
        /// POST: Updates the roles of a user based on the form selection.
        /// Adds roles if selected, removes roles if unchecked.
        /// </summary>
        /// <param name="model">EditRolesViewModel containing role selections</param>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditRoles(EditRolesViewModel model)
        {
            // Find the user by ID
            var user = await _userManager.FindByIdAsync(model.UserId);
            if (user == null) return NotFound(); // Return 404 if user not found

            // Loop through each role checkbox
            foreach (var role in model.Roles)
            {
                // If selected and user does NOT have role → add role
                if (role.Selected && !await _userManager.IsInRoleAsync(user, role.RoleName))
                {
                    await _userManager.AddToRoleAsync(user, role.RoleName);
                }
                // If not selected and user DOES have role → remove role
                else if (!role.Selected && await _userManager.IsInRoleAsync(user, role.RoleName))
                {
                    await _userManager.RemoveFromRoleAsync(user, role.RoleName);
                }
            }

            // Redirect back to the user list after updating roles
            return RedirectToAction(nameof(Users));
        }

        [HttpPost]
        public async Task<IActionResult> ChangeRole(string userId, string role)
        {
            if (string.IsNullOrEmpty(userId) || string.IsNullOrEmpty(role))
                return BadRequest();

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null) return NotFound();

            var currentRoles = await _userManager.GetRolesAsync(user);

            // Remove user from all current roles
            await _userManager.RemoveFromRolesAsync(user, currentRoles);

            // Add the new role
            if (!await _roleManager.RoleExistsAsync(role))
                await _roleManager.CreateAsync(new IdentityRole(role));

            await _userManager.AddToRoleAsync(user, role);

            return RedirectToAction("Users"); // reload the table
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] // Critical: Only Admins can delete users
        public async Task<IActionResult> DeleteUser(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);

            if (user == null)
            {
                return NotFound();
            }

            // Optional: Prevent the current admin from deleting themselves
            var currentUserId = _userManager.GetUserId(User);
            if (userId == currentUserId)
            {
                TempData["Error"] = "You cannot remove your own administrator account.";
                return RedirectToAction("ManageUsers");
            }

            var result = await _userManager.DeleteAsync(user);
            if (result.Succeeded)
            {
                TempData["Success"] = "User successfully removed.";
            }
            else
            {
                TempData["Error"] = "An error occurred while trying to delete the user.";
            }

            return RedirectToAction("Users");
        }
    }



    // ViewModel for editing user roles
    public class EditRolesViewModel
    {
        public string UserId { get; set; }        // ID of the user being edited
        public string Email { get; set; }         // User email (displayed on page)
        public List<RoleSelection> Roles { get; set; } // List of roles with selection status
    }

    // Represents a single role checkbox in the EditRoles form
    public class RoleSelection
    {
        public string RoleName { get; set; }  // Name of the role (Admin, BookingSpecialist, etc.)
        public bool Selected { get; set; }    // Is this role assigned to the user?
    }
}