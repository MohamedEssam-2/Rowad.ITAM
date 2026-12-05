using MediatR;
using Microsoft.AspNetCore.Identity;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Users.Commands.DeleteUser
{
    public class DeleteUserHandler(UserManager<ApplicationUser> _userManager) : IRequestHandler<DeleteUserCommand, ResultT<DeleteUserResponse>>
    {
        public async Task<ResultT<DeleteUserResponse>> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByIdAsync(request.UserId);
            if (user == null)
            {
                return ResultT<DeleteUserResponse>.Failure("User Not Found .",ErrorType.NotFound);
            }
            var result = await _userManager.DeleteAsync(user);
            if (!result.Succeeded)
            {
                var errors = result.Errors.Select(e => e.Description).ToList(); 
                return ResultT<DeleteUserResponse>.Failure("Cant Delete This User .", ErrorType.Failure);
            }

            return ResultT<DeleteUserResponse>.Success(new DeleteUserResponse(
                user.Id,
                "User deleted successfully."
            ));
        }
    }
}
