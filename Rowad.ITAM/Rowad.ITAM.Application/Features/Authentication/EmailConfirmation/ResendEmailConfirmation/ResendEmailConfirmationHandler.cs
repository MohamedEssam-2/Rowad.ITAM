using MediatR;
using Microsoft.AspNetCore.Identity;
using Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.SendEmailConfirmation;
using Rowad.ITAM.Application.Features.Authentication.Register;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.ResendEmailConfirmation
{
    public class ResendEmailConfirmationHandler (UserManager<ApplicationUser> _userManager , ISender _sender): IRequestHandler<ResendEmailConfirmationCommand, Result>
    {
        public async Task<Result> Handle(ResendEmailConfirmationCommand request, CancellationToken cancellationToken)
        {
            //var user = await _userManager.FindByEmailAsync(request.Email);
            //if (user == null)
            //{
            //    return Result.Failure("User not Found . ", ErrorType.NotFound);
            //}

            //if (user.EmailConfirmed)
            //{
            //    return Result.Failure("Email Is Already Confirmation .", ErrorType.Failure);
            //}

            var emailResult = await _sender.Send(new SendEmailConfirmationCommand(request.Email), cancellationToken);
            if (!emailResult.IsSuccess)
            {
                return ResultT<ResponseDTO>.Failure("Failed To Send Email Confirmation ", ErrorType.Failure);
            }

            return Result.Success();
        }
    }
}
