using MediatR;
using Microsoft.AspNetCore.Identity;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.ChangePassword
{
    public class ChangePasswordHandler (UserManager<ApplicationUser> _userManager ,ICurrentUserService _currentUser): IRequestHandler<ChangePasswordCommand, ResultT<ChangePasswordResponse>>
    {
        public async Task<ResultT<ChangePasswordResponse>> Handle(ChangePasswordCommand request, CancellationToken cancellationToken)
        {
            var userId= _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<ChangePasswordResponse>.Failure("User is not authenticated.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ResultT<ChangePasswordResponse>.Failure("User not found.", ErrorType.NotFound);
            }
            var result = await _userManager.ChangePasswordAsync(user, request.CurrentPassword, request.NewPassword);
            if (!result.Succeeded)
            {
                return ResultT<ChangePasswordResponse>.Failure("Failed to change password.", ErrorType.Failure);
            }
            return ResultT<ChangePasswordResponse>.Success(new ChangePasswordResponse("Password changed successfully."));
        }
    }
}
