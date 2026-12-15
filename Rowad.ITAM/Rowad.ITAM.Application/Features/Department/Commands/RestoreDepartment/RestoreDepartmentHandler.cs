using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Department.Commands.RestoreDepartment
{
    public class RestoreDepartmentHandler(IApplicationDbContext _context , ICurrentUserService _currentUserService): IRequestHandler<RestoreDepartmentCommand, ResultT<DepatmentResponse>>
    {
        public async Task<ResultT<DepatmentResponse>> Handle(RestoreDepartmentCommand request,CancellationToken cancellationToken)
        {
            var userId = _currentUserService.UserId;

            if (string.IsNullOrEmpty(userId))
            {
                return ResultT<DepatmentResponse>.Failure("Unauthorized.", ErrorType.Unauthorized);
            }

            var department = await _context.Departments
                .IgnoreQueryFilters()
                .FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (department == null)
            {
                return ResultT<DepatmentResponse>.Failure("Department not found.", ErrorType.NotFound);
            }

            if (!department.IsDeleted)
            {
                return ResultT<DepatmentResponse>.Failure("Department is not deleted.", ErrorType.Conflict);
            }


            var nameExists = await _context.Departments.AnyAsync(d =>d.Name == department.Name &&d.Id != department.Id,cancellationToken);

            if (nameExists)
            {
                return ResultT<DepatmentResponse>.Failure("Another department already has this name.",ErrorType.Conflict);
            }
            
            var codeExists = await _context.Departments
                .AnyAsync(d => d.Code == department.Code && d.Id != department.Id,cancellationToken);

            if (codeExists)
            {
                return ResultT<DepatmentResponse>.Failure("Another department already has this code.", ErrorType.Conflict);
            }

            department.IsDeleted = false;
            department.DeletedAt = null;
            department.DeletedBy = null;

            department.UpdatedAt = DateTime.UtcNow;
            department.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new DepatmentResponse(
                department.Id,
                department.Name,
                department.Code,
                department.Description ?? "No Description",
                department.IsActive,
                department.IsDeleted
            );

            return ResultT<DepatmentResponse>.Success(response);
        }
    }
}