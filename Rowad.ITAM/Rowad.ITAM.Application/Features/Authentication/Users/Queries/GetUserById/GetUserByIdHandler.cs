using MediatR;
using Microsoft.AspNetCore.Identity;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Authentication.Users.Queries.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Users.Queries.GetUserById
{
    public class GetUserByIdHandler(UserManager<ApplicationUser> _userManager) : IRequestHandler<GetUserByIdQuery, ResultT<UserResponse>>
    {
        public async Task<ResultT<UserResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.Id);
            if (user == null)
            {
                return ResultT<UserResponse>.Failure("User Not Found", ErrorType.NotFound);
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
