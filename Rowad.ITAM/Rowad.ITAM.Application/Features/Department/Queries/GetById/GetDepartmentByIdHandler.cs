
using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Department.Queries.GetById
{
    public class GetDepartmentByIdHandler(IApplicationDbContext _context) : IRequestHandler<GetDepartmentByIdQuery, ResultT<DepartmentResponse>>
    {
        public async Task<ResultT<DepartmentResponse>> Handle(GetDepartmentByIdQuery request, CancellationToken cancellationToken)
        {
            var dep = await _context.Departments.AsNoTracking()
                       .Where(d => d.Id == request.Id )
                       .Select(d => new DepartmentResponse(
                                 d.Id,
                                 d.Name,
                                 d.Code,
                                 d.Description ?? "No Description",
                                 d.IsActive,
                                 d.IsDeleted
                                 ))
                       .FirstOrDefaultAsync(cancellationToken);

            if (dep == null)
            {
                return ResultT<DepartmentResponse>.Failure($"Department With This Id Is Not Found {request.Id} .", ErrorType.NotFound);
            }
   

            return ResultT<DepartmentResponse>.Success(dep);
        }
    }
}
