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

namespace Rowad.ITAM.Application.Features.Authentication.Login
{
    public class LoginHandler(UserManager<ApplicationUser> _userManager , ITokenServices _token) : IRequestHandler<LoginCommand, ResultT<LoginResponse>>
    {
        public async Task<ResultT<LoginResponse>> Handle(LoginCommand request, CancellationToken cancellationToken)
        {
            var user = await _userManager.FindByEmailAsync(request.Email);
            if (user == null)
            {
                return ResultT<LoginResponse>.Failure($"Cant Find User With This Email Address {request.Email}", ErrorType.NotFound);
            }

            var PassCheck = await _userManager.CheckPasswordAsync(user, request.Password);
            if (!PassCheck)
            {
                return ResultT<LoginResponse>.Failure("Email or Password Is Not Correct Please Try Agian Later .",ErrorType.Failure);
            }

            if(!user.EmailConfirmed)
            {
                return ResultT<LoginResponse>.Failure("Email Is Not Confirmed Please Try Agian Later .", ErrorType.Failure);
            }

            if (!user.IsActive)
            {
                return ResultT<LoginResponse>.Failure("This Account Is Not Active Please Try Agian Later .", ErrorType.Failure);
            }


            var accessToken = await _token.GenerateAccessToken(user);


            var response = new LoginResponse
                (
                     user.Id,
                     user.Email ?? request.Email,
                     user.FullName,
                     accessToken
                );

            return ResultT<LoginResponse>.Success(response);
        }

        
    }
}
