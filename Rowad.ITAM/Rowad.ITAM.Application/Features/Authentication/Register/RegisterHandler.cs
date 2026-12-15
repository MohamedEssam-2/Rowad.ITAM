using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.SendEmailConfirmation;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Register
{
    public class RegisterHandler(UserManager<ApplicationUser> _userManager, IApplicationDbContext _context , ISender _sender) : IRequestHandler<RegisterCommand, ResultT<ResponseDTO>>
    {
        public async Task<ResultT<ResponseDTO>> Handle(RegisterCommand request, CancellationToken ct)
        {            
            var userResult = await _userManager.FindByEmailAsync(request.Email);
            if (userResult is not null)
            {
                return ResultT<ResponseDTO>.Failure($"A user with this email {request.Email} already exists.", ErrorType.Conflict);
            }

            var existingPhone = await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber, ct);
            if (existingPhone)
            {
                return ResultT<ResponseDTO>.Failure("Phone number already exists.",ErrorType.Conflict);
            }

            var dep = await _context.Departments.FirstOrDefaultAsync(d => d.Id == request.DepartmentId);
            if (dep == null)
            {
                return ResultT<ResponseDTO>.Failure($"Cant Find Department With this id : {request.DepartmentId}", ErrorType.NotFound);
            }
            if (!dep.IsActive)
            {
                return ResultT<ResponseDTO>.Failure("Cannot register employee under an inactive department.",ErrorType.Validation);
            }
            var user = new ApplicationUser
            {
                UserName = request.Email,
                Email = request.Email,  
                FullName = request.FullName,
                IsActive = true,
                PhoneNumber=request.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                return ResultT<ResponseDTO>.Failure(errors, ErrorType.Validation);
            }
            var roleResult = await _userManager.AddToRoleAsync(user, "Employee");
            if (!roleResult.Succeeded)
            {
                await _userManager.DeleteAsync(user);
                return ResultT<ResponseDTO>.Failure("Failed To Add This Role To This Acount ", ErrorType.Failure);
            }

            _context.EmployeeProfile.Add(new EmployeeProfile
            {
                UserId = user.Id,
                EmployeeNumber = request.EmployeeNumber!,
                DepartmentId = request.DepartmentId,
                ManagerId = request.ManagerId,
                HireDate = request.HireDate,
                JobTitle=request.JobTitle,
                CreatedBy = user.FullName
            });

            await _context.SaveChangesAsync(ct);

            var emailResult = await _sender.Send(new SendEmailConfirmationCommand(request.Email),ct);
            if (!emailResult.IsSuccess)
            {
                return ResultT<ResponseDTO>.Failure("Failed To Send Email Confirmation ", ErrorType.Failure);
            }

            return ResultT<ResponseDTO>.Success(new ResponseDTO
            {
                UserId=user.Id,
                Email = request.Email,
                Message= "User registered successfully. Please check your email to confirm your account."
            });
        }
    }
}
