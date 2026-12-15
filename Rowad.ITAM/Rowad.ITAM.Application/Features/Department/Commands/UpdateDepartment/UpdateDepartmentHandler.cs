using MediatR;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Commands.UpdateDepartment
{
    public class UpdateDepartmentHandler( IApplicationDbContext _context, ICurrentUserService _currentUser) : IRequestHandler<UpdateDepartmentCommand, ResultT<DepatmentResponse>>
    {
        public async Task<ResultT<DepatmentResponse>> Handle(UpdateDepartmentCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<DepatmentResponse>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var dep = _context.Departments.FirstOrDefault(d => d.Id == request.Id);
            if(dep == null)
            {
                return ResultT<DepatmentResponse>.Failure($"Department With This Id Is Not Found {request.Id} .", ErrorType.NotFound);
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


            await _context.SaveChangesAsync(cancellationToken);

            var response = new DepatmentResponse
                (
                   dep.Id,
                   dep.Name,
                   dep.Code,
                   dep.Description ??"N/A",
                   dep.IsActive,
                   dep.IsDeleted
                );

            return ResultT<DepatmentResponse>.Success(response);

        }
    }
}
