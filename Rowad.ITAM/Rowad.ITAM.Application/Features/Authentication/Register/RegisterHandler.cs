using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Authentication.EmailConfirmation.SendEmailConfirmation;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Authentication.Register
{
    public class RegisterHandler(UserManager<ApplicationUser> _userManager, IApplicationDbContext _context, ISender _sender, ILogger<RegisterHandler> _logger ,ICurrentUserService _currentUser)
        : IRequestHandler<RegisterCommand, ResultT<ResponseDTO>>
    {
        public async Task<ResultT<ResponseDTO>> Handle(RegisterCommand request, CancellationToken ct)
        {
            var userResult = await _userManager.FindByEmailAsync(request.Email);

            if (userResult is not null)
            {
                return ResultT<ResponseDTO>.Failure($"A user with this email {request.Email} already exists.",ErrorType.Conflict);
            }

            if (!string.IsNullOrWhiteSpace(request.PhoneNumber))
            {
                var existingPhone = await _userManager.Users.AnyAsync(u => u.PhoneNumber == request.PhoneNumber, ct);

                if (existingPhone)
                {
                    return ResultT<ResponseDTO>.Failure("Phone number already exists.",ErrorType.Conflict);
                }
            }

            var existingEmployeeNumber = await _context.EmployeeProfile.IgnoreQueryFilters()
                                        .AnyAsync(e => e.EmployeeNumber == request.EmployeeNumber, ct);

            if (existingEmployeeNumber)
            {
                return ResultT<ResponseDTO>.Failure("Employee number already exists.",ErrorType.Conflict);
            }

            var dep = await _context.Departments.FirstOrDefaultAsync(d => d.Id == request.DepartmentId, ct);

            if (dep is null)
            {
                return ResultT<ResponseDTO>.Failure( $"Cannot find department with id: {request.DepartmentId}",ErrorType.NotFound);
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
                PhoneNumber = request.PhoneNumber
            };

            await using (var transaction =await _context.BeginTransactionAsync(ct))
            {
                try
                {
                    var result = await _userManager.CreateAsync(user, request.Password);

                    if (!result.Succeeded)
                    {
                        await transaction.RollbackAsync(ct);

                        var errors = string.Join(", ", result.Errors.Select(e => e.Description));

                        return ResultT<ResponseDTO>.Failure(errors, ErrorType.Validation);
                    }

                    var roleResult = await _userManager.AddToRoleAsync(user, "Employee");

                    if (!roleResult.Succeeded)
                    {
                        await transaction.RollbackAsync(ct);

                        return ResultT<ResponseDTO>.Failure("Failed to add role to this account.",ErrorType.Failure);
                    }

                    _context.EmployeeProfile.Add(new EmployeeProfile
                    {
                        UserId = user.Id,
                        EmployeeNumber = request.EmployeeNumber!,
                        DepartmentId = request.DepartmentId,
                        ManagerId = request.ManagerId,
                        HireDate = request.HireDate,
                        JobTitle = request.JobTitle,
                        CreatedBy = _currentUser.UserId
                    });

                    await _context.SaveChangesAsync(ct);

                    await transaction.CommitAsync(ct);
                }
                catch
                {
                    await transaction.RollbackAsync( CancellationToken.None);

                    throw;
                }
            }

            var message ="User registered successfully. Please check your email to confirm your account.";

            try
            {
                var emailResult = await _sender.Send(new SendEmailConfirmationCommand(request.Email), ct);

                if (!emailResult.IsSuccess)
                {
                    message = "User registered successfully, but confirmation email could not be sent.";
                }
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                _logger.LogError(ex,"Failed to send confirmation email for user {UserId}",user.Id);
                message = "User registered successfully, but confirmation email could not be sent.";
            }

            return ResultT<ResponseDTO>.Success(new ResponseDTO
            {
                UserId = user.Id,
                Email = request.Email,
                Message = message
            });

        }
    }
}