using MediatR;
using Microsoft.AspNetCore.Identity;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.ConfirmEmailAsync
{
    public class ConfirmEmailHandler(UserManager<ApplicationUser> _userManager) : IRequestHandler<ConfirmEmailCommand, Result>
    {
        public async Task<Result> Handle(ConfirmEmailCommand request, CancellationToken cancellationToken)
        {
            if (string.IsNullOrEmpty(request.Token) || string.IsNullOrEmpty(request.UserId))
            {
                return Result.Failure("UserId and token are required", ErrorType.Failure);
            }
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
            {
                return Result.Failure($"Cant Find User With This Id {request.UserId}",ErrorType.NotFound);
            }
            if (user.EmailConfirmed)
            {
                return Result.Failure($"Email Already Confirmed", ErrorType.Failure);
            }
            var result = await _userManager.ConfirmEmailAsync(user, request.Token);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList();
                return Result.Failure($"Cant Comfirm Your Email Right Now .", ErrorType.Failure);
            }
            return Result.Success();
        }
    }
}
