using MediatR;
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
        public async Task<ResultT<DepartmentResponse>> Handle(DeleteDepartmentCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<DepartmentResponse>.Failure("User is not authenticated.", ErrorType.Unauthorized);
            }

            var department = _context.Departments.FirstOrDefault(d => d.Id == request.Id);
            if (department == null)
            {
                return ResultT<DepartmentResponse>.Failure("Department not found.", ErrorType.NotFound);
            }
            department.IsDeleted = true;
            department.DeletedAt = DateTime.UtcNow;
            department.DeletedBy = userId;

            _context.Departments.Update(department);
            await _context.SaveChangesAsync(cancellationToken);
            return ResultT<DepartmentResponse>.Success(new DepartmentResponse
            {
                Id = department.Id,
                Name = department.Name,
                Code = department.Code,
                Description = department.Description??"N/A",
                IsActive = department.IsActive,
                IsDeleted=department.IsDeleted
            });
        }
    }
}
