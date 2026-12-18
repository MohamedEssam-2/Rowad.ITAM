using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.ApproveAssetRequest
{
    public class ApproveAssetRequestHandler(IApplicationDbContext _context, UserManager<ApplicationUser> _userManager, ICurrentUserService _currentUser) : IRequestHandler<ApproveAssetRequestCommand, ResultT<ApproveAssetRequestResponse>>
    {
        public async Task<ResultT<ApproveAssetRequestResponse>> Handle(ApproveAssetRequestCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<ApproveAssetRequestResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);
            if (user == null)
            {
                return ResultT<ApproveAssetRequestResponse>.Failure("User was not Found.", ErrorType.NotFound);
            }

            if (!user.IsActive)
            {
                return ResultT<ApproveAssetRequestResponse>.Failure("User account is inactive", ErrorType.Conflict);
            }

            var Assetrequest = await _context.AssetRequests.Include(r => r.Employee).FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);
            if (Assetrequest == null)
            {
                return ResultT<ApproveAssetRequestResponse>.Failure("Asset request was not found.", ErrorType.NotFound);
            }


            if (_currentUser.Role == "Manager")
            {
                var manager = await _context.EmployeeProfile
                    .FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);

                if (manager == null)
                {
                    return ResultT<ApproveAssetRequestResponse>.Failure(
                        "Manager profile was not found.",
                        ErrorType.NotFound);
                }

                if (Assetrequest.Employee.ManagerId != manager.Id)
                {
                    return ResultT<ApproveAssetRequestResponse>.Failure(
                        "You are not authorized to review this employee's request.",
                        ErrorType.Unauthorized);
                }
            }


            if (Assetrequest.Status != Domain.Enum.AssetRequestStatus.Pending)
            {
                return ResultT<ApproveAssetRequestResponse>.Failure("Asset request is not in a pending state.", ErrorType.Conflict);
            }


            Assetrequest.Status = Domain.Enum.AssetRequestStatus.Approved;
            Assetrequest.ReviewComment = request.ReviewComment;
            Assetrequest.ReviewedById = userId;
            Assetrequest.ReviewedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new ApproveAssetRequestResponse
                (
                 "Asset request approved successfully.",
                 Assetrequest.Id,
                 Assetrequest.Status,
                 Assetrequest.ReviewComment ?? "N/A",
                 user.FullName,
                 Assetrequest.ReviewedAt
                );

            return ResultT<ApproveAssetRequestResponse>.Success(response);



        }
    }
}
