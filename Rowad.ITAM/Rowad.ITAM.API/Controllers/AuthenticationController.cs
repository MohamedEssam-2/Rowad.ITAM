using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.API.Pages;
using Rowad.ITAM.Application.Features.Authentication.ChangePassword;
using Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.ConfirmEmailAsync;
using Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.ResendEmailConfirmation;
using Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.SendEmailConfirmation;
using Rowad.ITAM.Application.Features.Authentication.ForgetPassword;
using Rowad.ITAM.Application.Features.Authentication.Login;
using Rowad.ITAM.Application.Features.Authentication.Register;
using Rowad.ITAM.Application.Features.Authentication.ResetPassword;
using Rowad.ITAM.Application.Features.Authentication.Users.Commands.DeleteUser;
using Rowad.ITAM.Application.Features.Authentication.Users.Commands.EditUser;
using Rowad.ITAM.Application.Features.Authentication.Users.Queries.GetAllUsers;
using Rowad.ITAM.Application.Features.Authentication.Users.Queries.GetUserById;
using Rowad.ITAM.Domain.Entities;
using System.Security.Claims;

namespace Rowad.ITAM.API.Controllers
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AuthenticationController (IMediator _mediator ) :AppControllerBase
    {
        [HttpPost ("Register")]
        public async Task<IActionResult> Register( [FromBody] RegisterCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpPost("Login")]
        public async Task <IActionResult> Login([FromBody] LoginCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpGet("EmailConfirmation")]
        public async Task<IActionResult> GetEmailConfirmation([FromQuery] ConfirmEmailCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpPost("ResendEmailConfirmation")]
        public async Task<IActionResult> SendEmailCofirmation(ResendEmailConfirmationCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }


        [HttpPost("password/forgot")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgetPasswordCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }


        [HttpGet("password/reset")]
        [AllowAnonymous]
        public IActionResult ResetPasswordPage([FromQuery] string userId,[FromQuery] string token)
        {
            if (string.IsNullOrWhiteSpace(userId) ||
                string.IsNullOrWhiteSpace(token))
                return BadRequest("Invalid reset link.");

            return Content(PasswordResetPage.Generate(userId, token),"text/html");
        }

        [HttpPost("password/reset")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpPost("password/change")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }


        [HttpGet("Users")]
        public async Task<IActionResult> GetAllUsers([FromQuery] GetAllUserQuery query, CancellationToken cancellationToken)
        {
            var users = await _mediator.Send(query, cancellationToken);

            return HandleResult(users);
        }

        [HttpGet("Users/{Id}")]
        public async Task<IActionResult> GetUserById(string Id, CancellationToken cancellationToken)
        {
            var query = new GetUserByIdQuery(Id);
            var users = await _mediator.Send(query, cancellationToken);

            return HandleResult(users);
        }


        [HttpPatch("Users/{Id}")]
        public async Task<IActionResult> DeleteUser(string Id , EditUserRequest request , CancellationToken cancellationToken)
        {
            var command = new EditUserCommand(Id, request.FullName, request.IsActive);
            var result = await _mediator.Send(command , cancellationToken);
            return HandleResult(result);
        }

        //[HttpDelete("Users/{userId}")]
        //public async Task<IActionResult> DeleteUser(string userId)
        //{
        //    var command = new DeleteUserCommand(userId);

        //    var result = await _mediator.Send(command);

        //    return HandleResult(result);
        //}

        [Authorize]
        [HttpGet("Users/me")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status401Unauthorized)]
        public ActionResult GetCurrentUser()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var email = User.FindFirstValue(ClaimTypes.Email);
            var name = User.FindFirstValue(ClaimTypes.Name) ?? User.FindFirstValue("name");
            var roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList();

            return Ok(new
            {
                UserId = userId,
                Email = email,
                FullName = name,
                Roles = roles,
                IsAuthenticated = User.Identity?.IsAuthenticated ?? false
            });
        }
    }
}
