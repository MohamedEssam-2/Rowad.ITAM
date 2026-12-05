using MediatR;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.UpdateDepartment
{
    public class UpdateDepartmentHandler( IApplicationDbContext _context, ICurrentUserService _currentUser) : IRequestHandler<UpdateDepartmentCommand, ResultT<DepartmentResponse>>
    {
        public async Task<ResultT<DepartmentResponse>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<DepartmentResponse>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }
            var dep = _context.Departments.FirstOrDefault(d => d.Id == request.Id);
            if(dep == null)
            {
                return ResultT<DepartmentResponse>.Failure($"Department With This Id Is Not Found {request.Id} .", ErrorType.NotFound);
            }
            if(request.Name != null)
            {
                dep.Name = request.Name;
            }
            if(request.Code != null)
            {
                dep.Code = request.Code;
            }
            if(request.Description != null)
            {
                dep.Description = request.Description;
            }
            if (request.IsActive.HasValue)
            {
                dep.IsActive = request.IsActive.Value;
            }
            dep.UpdatedBy = userId;
            dep.UpdatedAt = DateTime.UtcNow;
            _context.Departments.Update(dep);
            await _context.SaveChangesAsync(cancellationToken);
            return ResultT<DepartmentResponse>.Success(new DepartmentResponse
            {
                Id = dep.Id,
                Name = dep.Name,
                Code = dep.Code,
                Description = dep.Description ??"N/A",
                IsActive = dep.IsActive,
                IsDeleted=dep.IsDeleted,
            });
        }
    }
}
