using MediatR;
using Microsoft.AspNetCore.Identity;
using Rowad.ITAM.Application.Features.Authentication.Users.Queries.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Users.Commands.EditUser
{
    public class EditUserHandler (UserManager<ApplicationUser> _userManager) : IRequestHandler<EditUserCommand, ResultT<UserResponse>>
    {
        public async Task<ResultT<UserResponse>> Handle(EditUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.Id);
            if (user == null)
            {
                 return ResultT<UserResponse>.Failure("User Not Found .",ErrorType.NotFound);
            }

            if (!string.IsNullOrWhiteSpace(request.FullName))
            {
                user.FullName = request.FullName;
            }

            if (request.IsActive.HasValue)
            {
                user.IsActive = request.IsActive.Value;
            }

            var result = await _userManager.UpdateAsync(user);

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));

                return ResultT<UserResponse>.Failure(errors, ErrorType.Failure);
            }
            var roles = await _userManager.GetRolesAsync(user);

            var response = new UserResponse
            (
                user.Id,
                user.FullName,
                user.Email!,
                user.EmailConfirmed,
                user.IsActive,
                roles
            );

            return ResultT<UserResponse>.Success(response);
        }
    }
}
