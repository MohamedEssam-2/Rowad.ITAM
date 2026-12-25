using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetRequest.Queris.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Queris.GetAssetRequestById.cs
{
    public class GetAssetRequestByIdHandler (IApplicationDbContext _context , UserManager<ApplicationUser> _userManager , ICurrentUserService _currentUser) : IRequestHandler<GetAssetRequestByIdQuery, ResultT<AssetRequestsResponse>>
    {
        public async Task<ResultT<AssetRequestsResponse>> Handle(GetAssetRequestByIdQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<AssetRequestsResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ResultT<AssetRequestsResponse>.Failure("User was not Found.", ErrorType.NotFound);
            }

            if (!user.IsActive)
            {
                return ResultT<AssetRequestsResponse>.Failure("User account is inactive", ErrorType.Conflict);
            }



            var query = _context.AssetRequests.AsNoTracking();


            if (_currentUser.Role == "Manager")
            {
                var manager = await _context.EmployeeProfile
                    .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

                if (manager == null)
                {
                    return ResultT<AssetRequestsResponse>.Failure(
                        "Manager profile was not found.", ErrorType.NotFound);
                }

                query = query.Where(r => r.Employee.ManagerId == manager.Id);
            }
            else if (_currentUser.Role == "Employee")
            {
                var employee = await _context.EmployeeProfile
                    .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

                if (employee == null)
                {
                    return ResultT<AssetRequestsResponse>.Failure(
                        "Employee profile was not found.", ErrorType.NotFound);
                }

                query = query.Where(r => r.EmployeeId == employee.Id);
            }
            var assetRequest = await query
                .Where(ar => ar.Id == request.Id)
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
                                        )).FirstOrDefaultAsync(cancellationToken);
            if (assetRequest == null)
            {
                return ResultT<AssetRequestsResponse>.Failure("Asset request not found.", ErrorType.NotFound);
            }

            return ResultT<AssetRequestsResponse>.Success(assetRequest);
    }
    
    }
}

