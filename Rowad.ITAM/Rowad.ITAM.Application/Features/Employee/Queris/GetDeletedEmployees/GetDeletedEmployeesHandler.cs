using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Employee.Queris.GetDeletedEmployees
{
    public class GetDeletedEmployeesHandler(IApplicationDbContext _context): IRequestHandler<GetDeletedEmployeesQuery, ResultT<PaginatedList<EmployeeResponse>>>
    {
        public async Task<ResultT<PaginatedList<EmployeeResponse>>> Handle(GetDeletedEmployeesQuery request,CancellationToken cancellationToken)
        {
            var query = _context.EmployeeProfile
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(e => e.IsDeleted);

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                var search = request.Search.Trim().ToLower();

                query = query.Where(e => e.User.FullName.ToLower().Contains(search));
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var employees = await query
                .OrderBy(e => e.Id)
                .Skip((request.PageIndex - 1) * request.PageSize)
                .Take(request.PageSize)
                .Select(e => new
                {
                    e.User.FullName,
                    e.User.Email,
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
                .ToListAsync(cancellationToken);

            var departmentIds = employees
                .Select(e => e.DepartmentId)
                .Distinct()
                .ToList();

            var departments = await _context.Departments
                .IgnoreQueryFilters()
                .AsNoTracking()
                .Where(d => departmentIds.Contains(d.Id))
                .ToDictionaryAsync(
                    d => d.Id,
                    d => d.Name,
                    cancellationToken);

            var employeeResponses = employees.Select(e =>
                new EmployeeResponse(
                    e.FullName,
                    e.Email ?? "N/A",
                    e.EmailConfirmed,
                    e.Id,
                    e.PhoneNumber,
                    e.EmployeeNumber ?? "N/A",
                    e.JobTitle ?? "N/A",
                    e.DepartmentId,
                    departments.GetValueOrDefault(e.DepartmentId) ?? "N/A",
                    e.HireDate,
                    e.ManagerId,
                    e.IsDeleted,
                    e.IsActive,
                    e.CreatedBy ?? "N/A"
                )).ToList();

            var response = new PaginatedList<EmployeeResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = employeeResponses
            };

            return ResultT<PaginatedList<EmployeeResponse>>.Success(response);
        }
    }
}