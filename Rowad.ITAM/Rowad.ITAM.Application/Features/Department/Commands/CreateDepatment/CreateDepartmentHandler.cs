using MediatR;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


using Rowad.ITAM.Application.Comman.Interface;
namespace Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment
{
    public class CreateDepartmentHandler(IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<CreateDepartmentCommand, ResultT<DepartmentResponse>>
    {
        public async Task<ResultT<DepartmentResponse>> Handle(CreateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<DepartmentResponse>.Failure("User is not authorized.",ErrorType.Unauthorized);
            }
            
            var dep = new Rowad.ITAM.Domain.Entities.Department 
            {
                Name=request.Name,
                Code=request.Code,
                Description=request.Description,
                IsActive=request.IsActive,
                CreatedBy=userId,
            };
           await _context.Departments.AddAsync(dep,cancellationToken);
           await _context.SaveChangesAsync(cancellationToken);

            return ResultT<DepartmentResponse>.Success(new DepartmentResponse
            {
                Id = dep.Id,
                Name = dep.Name,
                Code = dep.Code,
                Description = dep.Description,
                IsActive = dep.IsActive,
                IsDeleted=dep.IsDeleted,
            });

        }
    }
}
