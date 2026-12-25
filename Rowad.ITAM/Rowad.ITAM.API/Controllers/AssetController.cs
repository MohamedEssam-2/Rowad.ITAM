using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rowad.ITAM.Application.Features.Asset.Commands.CreateAsset;
using Rowad.ITAM.Application.Features.Asset.Commands.DeleteAsset;
using Rowad.ITAM.Application.Features.Asset.Commands.RestoreAsset;
using Rowad.ITAM.Application.Features.Asset.Commands.UpdateAsset;
using Rowad.ITAM.Application.Features.Asset.Queries.GetAllAssets;
using Rowad.ITAM.Application.Features.Asset.Queries.GetAllDeletedAssets;
using Rowad.ITAM.Application.Features.Asset.Queries.GetAssetById;
using Rowad.ITAM.Application.Features.Asset.Queries.GetAssetHistory;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.UpdateAssetCategory;
using Rowad.ITAM.Application.Features.AssetCategory.Queries.GetAllAssetCategory;

namespace Rowad.ITAM.API.Controllers
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AssetController(IMediator _mediator) : AppControllerBase
    {
        [HttpPost]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> CreateAsset([FromBody] CreateAssetCommand command)
        {
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetAllAssets([FromQuery] GetAllAssetsQuery query)
        {
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpGet("Deleted")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetAllDeleted([FromQuery] GetAllDeletedAssetsQuery query)
        {
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpGet("{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetAssetById(int Id)
        {
            var command = new GetAssetByIdQuery(Id);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpPatch("{Id:int}")]
        [Authorize(Roles = "Admin , ITStaff")]
        public async Task<IActionResult> UpdateAsset(int Id, [FromBody] UpdateAssetRequest request)
        {
            var command = new UpdateAssetCommand(Id, request.AssetTag, request.Name, request.SerialNumber, request.Model, request.Brand, request.CategoryId, request.PurchaseDate, request.PurchasePrice, request.WarrantyExpiryDate, request.Condition, request.Status, request.Description);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpDelete("{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> DeleteAsset(int Id)
        {
            var command = new DeleteAssetCommand(Id);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpPost("Restore/{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> RestoreAsset(int Id)
        {
            var command = new RestoreAssetCommand(Id);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpGet("{Id:int}/History")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetAssetHistory(int Id,[FromQuery] int PageIndex = 1,[FromQuery] int PageSize = 10)
        {
            var query = new GetAssetHistoryQuery(Id, PageIndex, PageSize);
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }
    }
}
