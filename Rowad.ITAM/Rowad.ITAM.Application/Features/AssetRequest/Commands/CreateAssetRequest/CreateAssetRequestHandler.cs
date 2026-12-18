using MediatR;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.Asset.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest
{
    public class CreateAssetRequestHandler (IApplicationDbContext _context , UserManager<ApplicationUser> _userManager, ICurrentUserService _currentUser): IRequestHandler<CreateAssetRequestCommand, ResultT<CreateAssetRequestResponse>>
    {
        public async Task<ResultT<CreateAssetRequestResponse>> Handle(CreateAssetRequestCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (userId == null)
            {
                return ResultT<CreateAssetRequestResponse>.Failure("User not authenticated.", ErrorType.Unauthorized);
            }

            var user = await _userManager.FindByIdAsync(userId);
            if(user == null)
            {
                return ResultT<CreateAssetRequestResponse>.Failure("User was not Found.", ErrorType.NotFound);
            }

            if (!user.IsActive)
            {
                return ResultT<CreateAssetRequestResponse>.Failure("User account is inactive", ErrorType.Conflict);
            }

            var emp = await _context.EmployeeProfile.FirstOrDefaultAsync(e =>e.UserId == userId ,cancellationToken);
            if (emp == null)
            {
                return ResultT<CreateAssetRequestResponse>.Failure("Employee profile was not found", ErrorType.NotFound);
            }
            var hasPendingRequest = await _context.AssetRequests.AnyAsync(r =>
                r.EmployeeId == emp.Id &&
                r.CategoryId == request.CategoryId &&
                r.Status == AssetRequestStatus.Pending , cancellationToken);

            if (hasPendingRequest)
            {
                return ResultT<CreateAssetRequestResponse>.Failure("There is Pending Request Already , Please wait for your request to be reviewed . ", ErrorType.Conflict);
            }

            var category = await _context.AssetCategories.FirstOrDefaultAsync(c => c.Id == request.CategoryId ,cancellationToken);
            if (category == null)
            {
                return ResultT<CreateAssetRequestResponse>.Failure("Asset Category was not Found.", ErrorType.NotFound);
            }

            if (!category.IsActive)
            {
                return ResultT<CreateAssetRequestResponse>.Failure("Asset category is inactive.", ErrorType.Conflict);
            }


            var assetRequest =  new global::Rowad.ITAM.Domain.Entities.AssetRequest
            {
                EmployeeId = emp.Id,
                CategoryId = request.CategoryId,
                Reason = request.Reason,
                Notes = request.Notes,
                Status = AssetRequestStatus.Pending,
                RequestDate = DateTime.UtcNow,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };


            _context.AssetRequests.Add(assetRequest);
            await _context.SaveChangesAsync(cancellationToken);

            var response = new CreateAssetRequestResponse
                (
                 "Your request was created successfully.",
                 assetRequest.Id,
                 assetRequest.CategoryId,
                 assetRequest.Reason,
                 assetRequest.Notes ??"N/A",
                 assetRequest.RequestDate,
                 assetRequest.Status
                );

            return ResultT<CreateAssetRequestResponse>.Success(response);



        }
    }
}
