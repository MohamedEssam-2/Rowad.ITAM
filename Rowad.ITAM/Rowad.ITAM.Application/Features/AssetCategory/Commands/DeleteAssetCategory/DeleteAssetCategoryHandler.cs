using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.DeleteAssetCategory
{
    public class DeleteAssetCategoryHandler (IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<DeleteAssetCategoryCommand, ResultT<AssetCategoryCommandResponse>>
    {
        public async Task<ResultT<AssetCategoryCommandResponse>> Handle(DeleteAssetCategoryCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<AssetCategoryCommandResponse>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var category = await _context.AssetCategories.FirstOrDefaultAsync(c => c.Id == request.Id);
            if (category == null)
            {
                return ResultT<AssetCategoryCommandResponse>.Failure("category is not Found.", ErrorType.NotFound);
            }

            var hasAssest = await _context.Assets.AnyAsync(a => a.CategoryId == request.Id);
            if (hasAssest)
            {
                return ResultT<AssetCategoryCommandResponse>.Failure("Cant Delete This Category Becuase Non-Deleted Asset Use It .", ErrorType.Conflict);
            }

            var hasRequests = await _context.AssetRequests.AnyAsync(r => r.CategoryId == request.Id);
            if (hasRequests)
            {
               return ResultT<AssetCategoryCommandResponse>.Failure("Cant Delete This Category Becuase Non-Deleted Asset Request Use It .", ErrorType.Conflict);
            }

            category.IsDeleted = true;
            category.DeletedBy = userId;
            category.DeletedAt = DateTime.UtcNow;

            
            await _context.SaveChangesAsync(cancellationToken);

            var response = new AssetCategoryCommandResponse
                (
                 "Asset Category Deleted Successfully . ",
                  category.Id,
                  category.Name,
                  category.Description,
                  category.IsActive,
                  category.IsDeleted
                );

            return ResultT<AssetCategoryCommandResponse>.Success(response);




        }
    }
}
