using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Queris.GetMyEmployee
{
    public class GetMyEmployeeHandler(IApplicationDbContext _context,ICurrentUserService _currentUser): IRequestHandler<GetMyEmployeeQuery, ResultT<EmployeeResponse>>
    {
        public async Task<ResultT<EmployeeResponse>> Handle(GetMyEmployeeQuery request,CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;

            if (string.IsNullOrWhiteSpace(userId))
                return ResultT<EmployeeResponse>.Failure("User is not authorized.",ErrorType.Unauthorized);

            var employee = await _context.EmployeeProfile
                .AsNoTracking()
                .Where(e => e.UserId == userId)
                .Select(e => new
                {
                    e.User.FullName,
                    Email = e.User.Email,
                    e.User.EmailConfirmed,
                    e.Id,
                    e.User.PhoneNumber,
                    e.EmployeeNumber,
                    e.JobTitle,
                    e.DepartmentId,
                    e.HireDate,
                    e.ManagerId,
                    e.IsDeleted,
                    e.User.IsActive,
                    e.CreatedBy
                })
                .FirstOrDefaultAsync(cancellationToken);

            if (employee == null)
                return ResultT<EmployeeResponse>.Failure("Employee profile not found.",ErrorType.NotFound);

            var departmentName = await _context.Departments
                .IgnoreQueryFilters()
                .Where(d => d.Id == employee.DepartmentId)
                .Select(d => d.Name)
                .FirstOrDefaultAsync(cancellationToken);

            var response = new EmployeeResponse(
                employee.FullName,
                employee.Email ?? "N/A",
                employee.EmailConfirmed,
                employee.Id,
                employee.PhoneNumber,
                employee.EmployeeNumber ?? "N/A",
                employee.JobTitle ?? "N/A",
                employee.DepartmentId,
                departmentName ?? "N/A",
                employee.HireDate,
                employee.ManagerId,
                employee.IsDeleted,
                employee.IsActive,
                employee.CreatedBy ?? "N/A"
            );

            return ResultT<EmployeeResponse>.Success(response);
        }
    }
}
