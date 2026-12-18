using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetRequest.Commands.ApproveAssetRequest;
using Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.CancelAssetRequest
{
    public class CancelAssetRequestHandler(IApplicationDbContext _context, UserManager<ApplicationUser> _userManager, ICurrentUserService _currentUser) : IRequestHandler<CancelAssetRequestCommand, ResultT<CancelAssetRequestResponse>>
    {
        public async Task<ResultT<CancelAssetRequestResponse>> Handle(CancelAssetRequestCommand request, CancellationToken cancellationToken)
        {
            {
                var userId = _currentUser.UserId;
                if (userId == null)
                {
                    return ResultT<CancelAssetRequestResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
                }

                var user = await _userManager.FindByIdAsync(userId);
                if (user == null)
                {
                    return ResultT<CancelAssetRequestResponse>.Failure("User was not Found.", ErrorType.NotFound);
                }

                if (!user.IsActive)
                {
                    return ResultT<CancelAssetRequestResponse>.Failure("User account is inactive", ErrorType.Conflict);
                }

                var emp = await _context.EmployeeProfile.FirstOrDefaultAsync(e => e.UserId == userId, cancellationToken);
                if (emp == null)
                {
                    return ResultT<CancelAssetRequestResponse>.Failure("Employee profile was not found", ErrorType.NotFound);

                }
                var Assetrequest = await _context.AssetRequests.Include(r => r.Employee).FirstOrDefaultAsync(r => r.Id == request.Id, cancellationToken);

                if (Assetrequest == null)
                {
                    return ResultT<CancelAssetRequestResponse>.Failure("Asset request was not found.", ErrorType.NotFound);
                }

                if (Assetrequest.EmployeeId != emp.Id)
                {
                    return ResultT<CancelAssetRequestResponse>.Failure("You are not authorized to cancel this request.",ErrorType.Unauthorized);
                }

                if (Assetrequest.Status != Domain.Enum.AssetRequestStatus.Pending)
                {
                    return ResultT<CancelAssetRequestResponse>.Failure("Asset request is not in a pending state.", ErrorType.Conflict);
                }

                Assetrequest.Status = Domain.Enum.AssetRequestStatus.Cancelled;
                Assetrequest.UpdatedBy = userId;
                Assetrequest.UpdatedAt= DateTime.UtcNow;

                await _context.SaveChangesAsync(cancellationToken);

                var response = new CancelAssetRequestResponse
                (
                 "Asset request Cancled successfully.",
                 Assetrequest.Id,
                 Assetrequest.Status,
                 user.FullName,
                 DateTime.UtcNow
                );

                return ResultT<CancelAssetRequestResponse>.Success(response);


            }
        }
    }
}
