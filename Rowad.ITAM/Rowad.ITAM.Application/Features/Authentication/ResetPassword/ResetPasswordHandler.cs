using MediatR;
using Microsoft.AspNetCore.Identity;
using Rowad.ITAM.Application.Features.Authentication.Login;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.ResetPassword
{
    public class ResetPasswordHandler (UserManager<ApplicationUser> _userManager) : IRequestHandler<ResetPasswordCommand, ResultT<ResetPasswordResponse>>
    {
        public async Task<ResultT<ResetPasswordResponse>> Handle(ResetPasswordCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            
            if (user == null)
            {
                return ResultT<ResetPasswordResponse>.Failure("Cant Find User With This Id .", ErrorType.NotFound);
            }

            //var decodedToken = Uri.UnescapeDataString(request.Token);

            var result = await _userManager.ResetPasswordAsync(user, request.Token, request.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));

                return ResultT<ResetPasswordResponse>.Failure(errors,ErrorType.Failure);
            }

            var response = new ResetPasswordResponse("Password has been reset successfully.");

            return ResultT<ResetPasswordResponse>.Success(response);

        }
    }
}
