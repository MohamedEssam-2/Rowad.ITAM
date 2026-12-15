using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Intrinsics.Arm;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.DeleteDepartment
{
    public class DeleteDepartmentHandler(IApplicationDbContext _context, ICurrentUserService _currentUser) : IRequestHandler<DeleteDepartmentCommand, ResultT<DepatmentResponse>>
    {
        public async Task<ResultT<DepatmentResponse>> Handle(DeleteDepartmentCommand request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<DepatmentResponse>.Failure("User is not authenticated.",ErrorType.Unauthorized);
            }

            var department = await _context.Departments.FirstOrDefaultAsync(d => d.Id == request.Id, cancellationToken);

            if (department == null)
            {
                return ResultT<DepatmentResponse>.Failure("Department not found.",ErrorType.NotFound);
            }

            if (department.IsDeleted)
            {
                return ResultT<DepatmentResponse>.Failure("Department is already deleted.",ErrorType.Conflict);
            }

            var hasEmployees = await _context.EmployeeProfile.AnyAsync(e => e.DepartmentId == request.Id, cancellationToken);

            if (hasEmployees)
            {
                return ResultT<DepatmentResponse>.Failure("Cannot delete department because it has active employees.",ErrorType.Conflict);
            }

            var hasAssets = await _context.AssetAssignments.AnyAsync(a => a.DepartmentId == request.Id, cancellationToken);

            if (hasAssets)
            {
                return ResultT<DepatmentResponse>.Failure("Cannot delete department because it has assigned assets.",ErrorType.Conflict);
            }

            department.IsDeleted = true;
            department.DeletedAt = DateTime.UtcNow;
            department.DeletedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new DepatmentResponse
                (
                   department.Id,
                   department.Name,
                   department.Code,
                   department.Description ??"N/A",
                   department.IsActive,
                   department.IsDeleted
                );

            return ResultT<DepatmentResponse>.Success(response);
        }


    }
}
