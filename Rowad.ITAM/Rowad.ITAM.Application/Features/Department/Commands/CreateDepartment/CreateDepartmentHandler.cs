using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

            var DepExists = await _context.Departments.AnyAsync(x => x.Name == request.Name || x.Code == request.Code, cancellationToken);

            if (DepExists)
            {
                return ResultT<DepartmentResponse>.Failure("Department Name already exists.", ErrorType.Conflict);
            }
            var dep = new Rowad.ITAM.Domain.Entities.Department 
            {
                Name=request.Name,
                Code=request.Code,
                Description=request.Description,
                IsActive=request.IsActive,
                CreatedBy=userId,
            };
            _context.Departments.Add(dep);
           await _context.SaveChangesAsync(cancellationToken);

            var response = new DepartmentResponse
                (
                   dep.Id , 
                   dep.Name,
                   dep.Code,
                   dep.Description,
                   dep.IsActive,
                   dep.IsDeleted
                );

            return ResultT<DepartmentResponse>.Success(response);

        }
    }
}
