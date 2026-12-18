using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest;
using Rowad.ITAM.Application.Features.AssetRequest.Queris.Shared;
using Rowad.ITAM.Application.Features.Department.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Queris.GetAllAssetRequests
{
    public class GetAllAssetRequestsHandler(IApplicationDbContext _context, ICurrentUserService _currentUser, UserManager<ApplicationUser> _userManager) : IRequestHandler<GetAllAssetRequestsQuery, ResultT<PaginatedList<AssetRequestsResponse>>>
    {
        public async Task<ResultT<PaginatedList<AssetRequestsResponse>>> Handle(GetAllAssetRequestsQuery request, CancellationToken cancellationToken)
        {
            {
                var userId = _currentUser.UserId;
                if (userId == null)
                {
                    return ResultT<PaginatedList<AssetRequestsResponse>>.Failure("User not authenticated.", ErrorType.Unauthorized);
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return ResultT<PaginatedList<AssetRequestsResponse>>.Failure("User was not Found.", ErrorType.NotFound);
                }

                if (!user.IsActive)
                {
                    return ResultT<PaginatedList<AssetRequestsResponse>>.Failure("User account is inactive", ErrorType.Conflict);
                }



                var query = _context.AssetRequests.AsNoTracking();


                if (_currentUser.Role == "Manager")
                {
                    var manager = await _context.EmployeeProfile
                        .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

                    if (manager == null)
                    {
                        return ResultT<PaginatedList<AssetRequestsResponse>>.Failure(
                            "Manager profile was not found.", ErrorType.NotFound);
                    }

                    query = query.Where(r => r.Employee.ManagerId == manager.Id);
                }


                if (request.Status.HasValue)
                {
                    query = query.Where(a =>a.Status == request.Status.Value);
                }

                var totalCount = await query.CountAsync(cancellationToken);

                var assetRequests = await query.OrderBy(r => r.Id)
                                    .Skip((request.PageIndex - 1) * request.PageSize)
                                    .Take(request.PageSize)
                                    .Select(r => new AssetRequestsResponse(
                                        r.Id,
                                        r.EmployeeId,
                                        r.Employee.User.FullName,
                                        r.CategoryId,
                                        r.Reason,
                                        r.Notes,
                                        r.Status,
                                        r.ReviewComment ?? "N/A",
                                        r.RequestDate,
                                        r.ReviewedBy!.FullName ?? "N/A",
                                        r.ReviewedAt
                                        )).ToListAsync(cancellationToken);

                var response = new PaginatedList<AssetRequestsResponse>
                {
                    TotalCount = totalCount,
                    PageIndex = request.PageIndex,
                    PageSize = request.PageSize,
                    Data = assetRequests
                };

                return ResultT<PaginatedList<AssetRequestsResponse>>.Success(response);


            }
        }
    }

}