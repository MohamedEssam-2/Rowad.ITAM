using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.CreateAssestCategory;
using Rowad.ITAM.Application.Features.AssetCategory.Shared;
using Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment;
using Rowad.ITAM.Domain.Entities;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Commands.CreateAssetCategory
{
    public class CreateAssetCategoryHandler (IApplicationDbContext _context , ICurrentUserService _currentUser): IRequestHandler<CreateAssetCategoryCommand, ResultT<AssetCategoryResponse>>
    {
        public async Task<ResultT<AssetCategoryResponse>> Handle(CreateAssetCategoryCommand request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<AssetCategoryResponse>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }

            var categoryExists = await _context.AssetCategories.AnyAsync(x => x.Name == request.Name, cancellationToken);

            if (categoryExists)
            {
                return ResultT<AssetCategoryResponse>.Failure("Asset Category already exists.",ErrorType.Conflict);
            }
            var assestCategory = new Rowad.ITAM.Domain.Entities.AssetCategory
            {
                Name = request.Name,
                Description = request.Description,
                IsActive = request.IsActive,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId
            };

            _context.AssetCategories.Add(assestCategory);
            await _context.SaveChangesAsync(cancellationToken);

            var response = new AssetCategoryResponse
                (
                assestCategory.Id,
                assestCategory.Name,
                assestCategory.Description,
                assestCategory.IsActive,
                assestCategory.IsDeleted
                );

            return ResultT<AssetCategoryResponse>.Success(response);



        }
    }
}
