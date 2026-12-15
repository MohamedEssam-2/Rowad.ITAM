using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetCategory.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.RestoreAssetCategory
{
    public class RestoreAssetCategoryHandler (IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<RestoreAssetCategoryCommand, ResultT<AssetCategoryResponse>>
    {
        public async Task<ResultT<AssetCategoryResponse>> Handle(RestoreAssetCategoryCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<AssetCategoryResponse>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var category = await _context.AssetCategories.IgnoreQueryFilters().FirstOrDefaultAsync(c => c.Id == request.Id , cancellationToken);
            if (category == null)
            {
                return ResultT<AssetCategoryResponse>.Failure("category is not Found.", ErrorType.NotFound);
            }

            if (!category.IsDeleted)
            {
                return ResultT<AssetCategoryResponse>.Failure("category is Already Exists .", ErrorType.Conflict);
            }

            var nameExists = await _context.AssetCategories.IgnoreQueryFilters()
               .AnyAsync(c => c.Name == category.Name&& c.Id != category.Id&& !c.IsDeleted,cancellationToken);

            if (nameExists)
            {
                return ResultT<AssetCategoryResponse>.Failure(
                    "Cannot restore this category because another active category already uses the same name.",
                    ErrorType.Conflict);
            }

            category.IsDeleted = false;
            category.DeletedAt = null;
            category.DeletedBy = null;

            category.UpdatedAt = DateTime.UtcNow;
            category.UpdatedBy = userId;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new AssetCategoryResponse(
              category.Id,
              category.Name,
              category.Description,
              category.IsActive,
              category.IsDeleted
          );

            return ResultT<AssetCategoryResponse>.Success(response);
        }
    }
}
