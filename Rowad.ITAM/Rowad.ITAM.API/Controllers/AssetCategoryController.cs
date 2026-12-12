using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.CreateAssestCategory;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.DeleteAssetCategory;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.RestoreAssetCategory;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.UpdateAssetCategory;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.GetAllAssetCategory;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.GetAssetCategoryById;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.GetDeletedAssetCategory;
using Rowad.ITAM.Application.Features.Department.Commands.RestoreDepartment;
using Rowad.ITAM.Application.Features.Department.Queries.GetById;

namespace Rowad.ITAM.API.Controllers
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AssetCategoryController(IMediator _mediator) : AppControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> CreateAssetCategory([FromBody] CreateAssetCategoryCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,ITStaff,Manager")]
        public async Task<IActionResult> GetAllAssetCategory([FromQuery] GetAllAssetCategoryQuery query, CancellationToken cancellationToken)
        {

            var result = await _mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("Deleted")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetDeleted([FromQuery] GetDeletedAssetCategoryQuery query)
        {
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }


        [HttpGet("{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff,Manager")]
        public async Task<IActionResult> GetAssetCategoryById(int Id, CancellationToken cancellationToken)
        {
            var category = new GetAssetCategoryByIdQuery(Id);
            var result = await _mediator.Send(category, cancellationToken);
            return HandleResult(result);
        }

        [HttpPatch("{Id:int}")]
        [Authorize (Roles ="Admin")]
        public async Task<IActionResult> UpdateAssetCategory(int Id,[FromBody] UpdateAssetCategoryRequest request ,CancellationToken cancellationToken)
        {
            var category = new UpdateAssetCategoryCommand(Id,request.Name ,request.Description,request.IsActive);
            var result = await _mediator.Send(category, cancellationToken);
            return HandleResult(result);
        }

        [HttpDelete("{Id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteAssetCategory(int Id, CancellationToken cancellationToken)
        {
            var category = new DeleteAssetCategoryCommand(Id);
            var result = await _mediator.Send(category, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("Restore/{Id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> RestoreCategory(int Id, CancellationToken cancellationToken)
        {
            var category = new RestoreAssetCategoryCommand(Id);
            var result = await _mediator.Send(category, cancellationToken);
            return HandleResult(result);
        }
    }
    
}
