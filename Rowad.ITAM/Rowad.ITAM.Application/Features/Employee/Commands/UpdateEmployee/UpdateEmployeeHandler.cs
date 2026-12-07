
using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Employee.Commands.UpdateEmployee
{
    public class UpdateEmployeeHandler(IApplicationDbContext _context,ICurrentUserService _currentUser)
        : IRequestHandler<UpdateEmployeeCommand, ResultT<UpdateEmployeeResponse>>
    {
        public async Task<ResultT<UpdateEmployeeResponse>> Handle(UpdateEmployeeCommand request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<UpdateEmployeeResponse>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var emp = await _context.EmployeeProfile.FirstOrDefaultAsync(e => e.Id == request.Id, cancellationToken);

            if (emp is null)
            {
                return ResultT<UpdateEmployeeResponse>.Failure("Employee profile not found.", ErrorType.NotFound);
            }

            if (request.EmplyeeNumber is not null)
                emp.EmployeeNumber = request.EmplyeeNumber;

            if (request.JobTitle is not null)
                emp.JobTitle = request.JobTitle;

            if (request.HireDate is not null)
                emp.HireDate = request.HireDate.Value;

            if (request.DepartmentId is not null)
            {
                var departmentExists = await _context.Departments.AnyAsync(d => d.Id == request.DepartmentId.Value, cancellationToken);

                if (!departmentExists)
                {
                    return ResultT<UpdateEmployeeResponse>.Failure("Department not found or inactive.", ErrorType.NotFound);
                }

                emp.DepartmentId = request.DepartmentId.Value;
            }

            if (request.ManagerId is not null)
            {
                if (request.ManagerId == emp.Id)
                {
                    return ResultT<UpdateEmployeeResponse>.Failure(
                        "An employee cannot be their own manager.", ErrorType.Validation);
                }

                var managerExists = await _context.EmployeeProfile
                    .AnyAsync(e => e.Id == request.ManagerId.Value, cancellationToken);

                if (!managerExists)
                {
                    return ResultT<UpdateEmployeeResponse>.Failure(
                        "Manager not found.", ErrorType.NotFound);
                }

                emp.ManagerId = request.ManagerId.Value;
            }

            emp.UpdatedBy = userId;
            emp.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new UpdateEmployeeResponse(
                emp.Id,
                emp.EmployeeNumber,
                emp.JobTitle ?? "N/A",
                emp.HireDate,
                emp.DepartmentId,
                emp.IsDeleted,
                emp.ManagerId
            );

            return ResultT<UpdateEmployeeResponse>.Success(response);
        }
    }
}
