using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Authentication.Users.Queries.Shared;
using Rowad.ITAM.Application.Features.Department.Queries.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Authentication.Users.Queries.GetAllUsers
{
    public class GetAllUsersHandler (UserManager<ApplicationUser> _userManager): IRequestHandler<GetAllUserQuery, ResultT<PaginatedList<UserResponse>>>
    {
        public async Task<ResultT<PaginatedList<UserResponse>>> Handle(GetAllUserQuery request, CancellationToken cancellationToken)
        {

            var query = _userManager.Users .AsNoTracking();

            if (!string.IsNullOrWhiteSpace(request.Search))
            {
                 query = query.Where(u => u.FullName.Contains(request.Search.Trim()));
            }

            if (request.IsActive.HasValue)
            {
                query = query.Where(x => x.IsActive == request.IsActive.Value);
            }

            var users = await  query
                .Skip((request.PageIndex-1)*request.PageSize)
                .Take(request.PageSize)
                .ToListAsync(cancellationToken);

            if (users.Count == 0)
            {
                return ResultT<PaginatedList<UserResponse>>.Failure("No users found.",ErrorType.NotFound);
            }

            var totalCount = await query.CountAsync(cancellationToken);

            var result = new List<UserResponse>();
            foreach (var user in users)
            {
                var roles = await _userManager.GetRolesAsync(user);
                result.Add(new UserResponse
                    (
                        user.Id,
                        user.FullName,
                        user.Email!,
                        user.EmailConfirmed,
                        user.IsActive,
                        roles
                    ));
            }

            var response = new PaginatedList<UserResponse>
            {
                TotalCount = totalCount,
                PageIndex = request.PageIndex,
                PageSize = request.PageSize,
                Data = result,
            };

            return ResultT<PaginatedList<UserResponse>>.Success(response);

        }
    }
}
