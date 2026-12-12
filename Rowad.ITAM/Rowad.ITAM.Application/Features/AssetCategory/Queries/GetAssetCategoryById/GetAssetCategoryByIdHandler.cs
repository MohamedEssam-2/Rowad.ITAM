using MediatR;
using Microsoft.EntityFrameworkCore;
using Rowad.ITAM.Application.Comman.Interface;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.Shared;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetCategory.Queries.GetAssetCategoryById
{
    public class GetAssetCategoryByIdHandler(IApplicationDbContext _context , ICurrentUserService _currentUser) : IRequestHandler<GetAssetCategoryByIdQuery, ResultT<AssetCategoryResponse>>
    {
        public async Task<ResultT<AssetCategoryResponse>> Handle(GetAssetCategoryByIdQuery request, CancellationToken cancellationToken)
        {
            var userId = _currentUser.UserId;
            if (string.IsNullOrWhiteSpace(userId))
            {
                return ResultT<AssetCategoryResponse>.Failure("User is not authorized.", ErrorType.Unauthorized);
            }
            var query = _context.AssetCategories.AsNoTracking().Where(a => a.IsActive);
            var assestCategory = await query.Where(a => a.Id == request.Id)
                                 .Select(x => new AssetCategoryResponse(
                                     x.Id,
                                     x.Name,
                                     x.Description,
                                     x.IsActive,
                                     x.IsDeleted
                                     )).FirstOrDefaultAsync(cancellationToken);
                
            if (assestCategory == null)
            {
                return ResultT<AssetCategoryResponse>.Failure("Category is not Found.", ErrorType.NotFound);
            }

            if (!assestCategory.IsActive)
            {
                return ResultT<AssetCategoryResponse>.Failure("Category is not Active .", ErrorType.Failure);
            }

            return ResultT<AssetCategoryResponse>.Success(assestCategory);
        }
    }
}
