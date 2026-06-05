
using Mapster;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ApiExplorer;
using Microsoft.VisualStudio.Web.CodeGenerators.Mvc.Templates.BlazorIdentity.Pages;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Ecommerce510.Api.Areas.Identity.Controllers
{
    [Area("Identity")]
    [Route("api/[area]/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IRepository<ApplicationUserOTP> _applicationUserOTPRepository;
        private readonly IEmailSender _emailSender;
        private readonly IJwtHandler _jwtHandler;

        public AccountController(UserManager<ApplicationUser> userManager, SignInManager<ApplicationUser> signInManager, IEmailSender emailSender, IRepository<ApplicationUserOTP> applicationUserOTPRepository, IJwtHandler jwtHandler)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _emailSender = emailSender;
            _applicationUserOTPRepository = applicationUserOTPRepository;
            _jwtHandler = jwtHandler;
        }
        [HttpPost("Register")]
        public async Task<IActionResult> Register(RegisterRequest registerRequest)
        {
            ApplicationUser user = registerRequest.Adapt<ApplicationUser>();
            //var user = new ApplicationUser();
            //applicationUser.Name = registerVM.Name;
            //applicationUser.UserName = registerVM.UserName;
            //applicationUser.Email = registerVM.Email;
            //applicationUser.Address  = registerVM.Address;

            var result = await _userManager.CreateAsync(user, registerRequest.Password);
            if (!result.Succeeded)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "the User create Seccessfully",
                    Errors = result.Errors.Select(e => e.Description)
                });
            }
            await _userManager.AddToRoleAsync(user, CD.CUSTOMER_ROLE);
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = Url.Action(nameof(ConfirmEmail), "Account", new { area = "Identity", token, user.Id }, Request.Scheme);
            await _emailSender.SendEmailAsync(
                registerRequest.Email,
                "Ecommerce 525 Demo",
                $"<h1> please click here to confirm your mail <a href={link}>here</a></h1>"
                );
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true  , 
                Message = "the User created Seccessfully"
            });
            //return RedirectToAction(nameof(Login));
        }
        [HttpGet("ConfirmEmail")]
        public async Task<IActionResult> ConfirmEmail(string token, string Id)
        {
            var user = await _userManager.FindByIdAsync(Id);
            if (user is null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Invalid User"
                });
            }
            var result = await _userManager.ConfirmEmailAsync(user, token);
            if (!result.Succeeded)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "too many Attempts please try again later" ,
                    Errors = result.Errors.Select(e=>e.Description)
                });
            }
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Email Confirmed Successfully"
            });
            //return RedirectToAction(nameof(Login));
        }
        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginRequest loginRequest)
        {
            var user = await _userManager.FindByEmailAsync(loginRequest.UserNameOrEmail) ??
                        await _userManager.FindByNameAsync(loginRequest.UserNameOrEmail);

            if (user is null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false , 
                    Message = "Invalid UserName or Password" 
                });  
            }

            var result = await _signInManager.PasswordSignInAsync(user, loginRequest.Password, loginRequest.RememberMe, true);
            if (!result.Succeeded)
            {
                List<string> errors = new List<string>(); 
                if (result.IsLockedOut)
                {
                    errors.Add("you are Locked Now Try Again Later"); 
                }
                else if (result.IsNotAllowed)
                {
                    errors.Add("please confirm Your Email First");
                }
                else
                {
                    errors.Add("invalid UserName or Password");
                }
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Errors" , 
                    Errors = errors
                });
            }
            var token = await _jwtHandler.GenerateAccessTokenAsync(user); 
            return Ok(new AuthenticatedResponse()
            {
                AccessToken = token
            });
            //return RedirectToAction("Index", "Home", new { area = "Customer" });
        }
        [HttpPost("ResendEmailConfirmation")]
        public async Task<IActionResult> ResendEmailConfirmation(ResendEmailConfirmationRequest resendEmailConfirmationVM)
        {
           
            var user = await _userManager.FindByEmailAsync(resendEmailConfirmationVM.UserNameOrEmail) ??
                      await _userManager.FindByNameAsync(resendEmailConfirmationVM.UserNameOrEmail);

            if (user is null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Invalid user"
                });
            }
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var link = Url.Action(nameof(ConfirmEmail), "Account", new { area = "Identity", token, user.Id }, Request.Scheme);
            await _emailSender.SendEmailAsync(
                user.Email,
                "Ecommerce 525 Demo",
                $"<h1> please click here to confirm your mail <a href={link}>here</a></h1>"
                );
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Resend Email Confirmation successfully"
            });
            //return RedirectToAction(nameof(Login));
        }
        [HttpPost("ForgetPassword")]
        public async Task<IActionResult> ForgetPassword(ForgetPasswordRequest forgetPasswordVM)
        {
            var user = await _userManager.FindByEmailAsync(forgetPasswordVM.UserNameOrEmail) ??
                      await _userManager.FindByNameAsync(forgetPasswordVM.UserNameOrEmail);

            if (user is null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Invalid User"
                });
            }
            var applicationUserOTPs = await _applicationUserOTPRepository.GetAsync(e=>e.ApplicationUserId == user.Id);
            var count = applicationUserOTPs.Count(e => (DateTime.UtcNow - e.CreatedAt).TotalHours < 24);
            if (count >= 5)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "too many Attempts please try again later"
                });
            }
            var OTP = new Random().Next(1000, 9999);
            var applicationUserOTP = new ApplicationUserOTP(user.Id, OTP.ToString());
            await _applicationUserOTPRepository.CreateAsync(applicationUserOTP);
            await _applicationUserOTPRepository.CommitAsync();

            await _emailSender.SendEmailAsync(
                user.Email,
                "Foreget Password Ecommerce520",
                $"<h1>  use this OTP <span style=\"color:red;\">{OTP}</span> to Validate your Account, don't share with any anyone </h1>"
                );

            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "OTP Send Succssfully"
            });

            //return RedirectToAction(nameof(ValidateOTP), new { UserId = user.Id });
        }
        [HttpPost("ValidateOTP")]
        public async Task<IActionResult> ValidateOTP(ValidateOTPRequest validateOTP)
        {
            var OtpUsers = await _applicationUserOTPRepository.GetAsync(e =>
                e.OTP == validateOTP.OTP &&
                e.IsValid &&
                e.ValidTo > DateTime.UtcNow);
            var userOtp = OtpUsers.OrderBy(o => o.CreatedAt).LastOrDefault();
            if (userOtp is null)
            {
                return BadRequest(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Invalid OTP"
                });
            }
            userOtp.IsValid = false;
            await _applicationUserOTPRepository.CommitAsync();
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "validate OTP successfully"  , 
            });
            //return RedirectToAction("NewPassword", new { UserId = validateOTP.UserId });
        }
        [HttpPost("NewPassword")]
        public async Task<IActionResult> NewPassword(NewPasswordRequest validateOTP)
        {
            var user = await _userManager.FindByIdAsync(validateOTP.UserId);
            if (user is null)
            {
                return NotFound(new ApiResponse<object>()
                {
                    IsSuccess = false,
                    Message = "Invalid UserName"
                });
            }
            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            await _userManager.ResetPasswordAsync(user, token, validateOTP.Password);
            return Ok(new ApiResponse<object>()
            {
                IsSuccess = true,
                Message = "Change Password Successfully"
            });
            //return RedirectToAction(nameof(Login));
        }
    }
}
