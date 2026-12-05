using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Rowad.ITAM.Application.Comman.EmailTemplates;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.ForgetPassword
{
    public class ForgetPasswordHandler (UserManager<ApplicationUser> _userManager , IConfiguration _configuration , IEmailService _emailService) : IRequestHandler<ForgetPasswordCommand, ResultT<MessageResponse>>
    {
        public async Task<ResultT<MessageResponse>> Handle(ForgetPasswordCommand request, CancellationToken cancellationToken)
        {
           var user = await _userManager.FindByEmailAsync(request.Email);

            if (user == null)
            {
                return ResultT<MessageResponse>.Failure($"User With This Email {request.Email} Is Not Found",ErrorType.NotFound);
            }

            var Token = await _userManager.GeneratePasswordResetTokenAsync(user);

            var BaseUrl = _configuration["ServerSettings:BaseUrl"];

            var ResetLink = $"{BaseUrl!.TrimEnd('/')}/api/Authentication/password/reset" +
                            $"?userId={user.Id}" +
                            $"&token={Uri.EscapeDataString(Token)}";

            //var htmlMessage =
            //         $"<h1>Reset your password</h1>" +
            //         $"<p>Click the link below to reset your password:</p>" +
            //         $"<a href='{HtmlEncoder.Default.Encode(ResetLink)}'>Reset Password</a>";

            var htmlMessage = PasswordResetEmailTemplate.Generate(ResetLink);

            await _emailService.SendEmail(request.Email, "Reset Your Password ", htmlMessage);

            var response = new MessageResponse("Reset password link has been sent to your email.");

            return ResultT<MessageResponse>.Success(response);

        }
    }
}
