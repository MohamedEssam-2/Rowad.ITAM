using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.SendEmailConfirmation
{
    public class SendEmailConfirmationHandler(UserManager<ApplicationUser> _userManager , IConfiguration _configuration , IEmailService _emailService) : IRequestHandler<SendEmailConfirmationCommand, Result>
    {
        public async Task<Result> Handle(SendEmailConfirmationCommand request, CancellationToken cancellationToken )
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return Result.Failure("Email Not Found .", ErrorType.NotFound);
            }
            if (user.EmailConfirmed)
            {
                return Result.Failure("Email is Already Confirmed .", ErrorType.Failure);
            }

            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            var BaseUrl = _configuration["ServerSettings:BaseUrl"];

            var confirmationLink =
                 $"{BaseUrl!.TrimEnd('/')}/api/Authentication/EmailConfirmation" +
                 $"?userId={Uri.EscapeDataString(user.Id)}" +
                 $"&token={Uri.EscapeDataString(token)}";

            var htmlMessage =
                $"<h1>Confirm your email</h1>" +
                $"<p>Please confirm your email by clicking the link below:</p>" +
                $"<a href='{HtmlEncoder.Default.Encode(confirmationLink)}'>" +
                $"Confirm Email</a>";

          await _emailService.SendEmail(request.Email, "Confirm Your Email", htmlMessage);

            return Result.Success();
        }
    }
}
