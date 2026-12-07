using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.DeleteDepartment
{
    public class DeleteDepartmentHandler(IApplicationDbContext _context, ICurrentUserService _currentUser) : IRequestHandler<DeleteDepartmentCommand, ResultT<DepartmentResponse>>
    {
        public async Task<ResultT<DepartmentResponse>> Handle(DeleteDepartmentCommand request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<DepartmentResponse>.Failure("User is not authenticated.",ErrorType.Unauthorized);
            }

            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (department == null)
            {
                return ResultT<DepartmentResponse>.Failure("Department not found.",ErrorType.NotFound);
            }

            if (department.IsDeleted)
            {
                return ResultT<DepartmentResponse>.Failure("Department is already deleted.",ErrorType.Conflict);
            }

            var hasEmployees = await _context.EmployeeProfile.AnyAsync(e => e.DepartmentId == request.Id, cancellationToken);

            if (hasEmployees)
            {
                return ResultT<DepartmentResponse>.Failure("Cannot delete department because it has active employees.",ErrorType.Conflict);
            }

            var hasAssets = await _context.AssetAssignments.AnyAsync(a => a.DepartmentId == request.Id, cancellationToken);

            if (hasAssets)
            {
                return ResultT<DepartmentResponse>.Failure("Cannot delete department because it has assigned assets.",ErrorType.Conflict);
            }

            department.IsDeleted = true;
            department.DeletedAt = DateTime.UtcNow;
            department.DeletedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            return ResultT<DepartmentResponse>.Success(new DepartmentResponse
                {
                    Id = department.Id,
                    Name = department.Name,
                    Code = department.Code,
                    Description = department.Description ?? "N/A",
                    IsActive = department.IsActive,
                    IsDeleted = department.IsDeleted
                });
        }


    }
}
