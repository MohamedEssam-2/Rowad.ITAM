using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.Shared;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.UpdateAssetCategory
{
    public class UpdateAssetCategoryHandler(IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<UpdateAssetCategoryCommand, ResultT<AssetCategoryCommandResponse>>
    {
        public async Task<ResultT<AssetCategoryCommandResponse>> Handle(UpdateAssetCategoryCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<AssetCategoryCommandResponse>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var category = await _context.AssetCategories.FirstOrDefaultAsync(x => x.Id == request.Id, cancellationToken);

            if (category == null)
            {
                return ResultT<AssetCategoryCommandResponse>.Failure("Asset Category is Not Found .", ErrorType.NotFound);
            }

            if (category.IsDeleted)
            {
                return ResultT<AssetCategoryCommandResponse>.Failure("Asset Category already Deleted.", ErrorType.Conflict);
            }

            if (request.Name is not null)
            {
                var name = request.Name.Trim();
                var nameExists = await _context.AssetCategories.AnyAsync(a => a.Name == request.Name , cancellationToken);
                if (nameExists)
                {
                    return ResultT<AssetCategoryCommandResponse>.Failure("Name Is already Exists .", ErrorType.Conflict);
                }
                category.Name = name;
            }

            if (request.Description is not null)
            {
                category.Description = request.Description;
            }

            if (request.IsActive.HasValue)
            {
                category.IsActive = request.IsActive.Value;
            }

            category.UpdatedBy = userId;
            category.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync(cancellationToken);

            var response = new AssetCategoryCommandResponse
               (
               "Asset Category Updated Successfully",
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
