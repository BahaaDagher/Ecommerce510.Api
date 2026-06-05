
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce510.Api.Areas.Identity.Controllers
{
    [Area("Identity")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    [Authorize]
    public class ProfileController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;

        public ProfileController(UserManager<ApplicationUser> userManager)
        {
            _userManager = userManager;
        }
        [HttpGet]
        public async Task<IActionResult> GetInfo()
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            //var applicationUserVM = new ApplicationUserVM() ;
            //applicationUserVM.Name = user.Name; 
            //applicationUserVM.Email = user.Email; 
            //applicationUserVM.PhoneNumber = user.PhoneNumber; 
            //applicationUserVM.Address = user.Address;
            //

            var applicationUserVM = user.Adapt<ApplicationUserResponse>();
            return Ok(applicationUserVM);
        }
        [HttpPost("UpdateProfile")]
        public async Task<IActionResult> UpdateProfile(ApplicationUserRequest applicationUserRequest)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            user.Name = applicationUserRequest.Name;
            user.PhoneNumber = applicationUserRequest.PhoneNumber;
            user.Address = applicationUserRequest.Address;
            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                //TempData["Error-Notification"] = "Invalid data";
                return BadRequest(result.Errors);
            }
            return Ok( ); 
            //TempData["Success-Notification"] = "updated user Successfully";
            //return RedirectToAction(nameof(Index));
        }
        [HttpPost("UpdatePassword")]
        public async Task<IActionResult> UpdatePassword(ApplicationUserRequest applicationUserVM)
        {
            var user = await _userManager.GetUserAsync(User);
            if (user is null)
            {
                return NotFound();
            }
            var result = await _userManager.ChangePasswordAsync(user, applicationUserVM.CurrentPassword, applicationUserVM.NewPassword);
            if (!result.Succeeded)
            {
                var erros = string.Join(", ", result.Errors.Select(e => e.Description));
                //TempData["Error-Notification"] = erros;
                return BadRequest(erros);
                //return View(nameof(Index), applicationUserVM);
            }
            return Ok(); 
            //TempData["Success-Notification"] = "change password Successfully";
            //return RedirectToAction(nameof(Index));
        }
    }
}
