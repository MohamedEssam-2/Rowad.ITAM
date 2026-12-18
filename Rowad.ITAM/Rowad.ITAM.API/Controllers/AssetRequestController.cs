using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rowad.ITAM.Application.Features.AssetRequest.Commands.ApproveAssetRequest;
using Rowad.ITAM.Application.Features.AssetRequest.Commands.CancelAssetRequest;
using Rowad.ITAM.Application.Features.AssetRequest.Commands.CreateAssetRequest;
using Rowad.ITAM.Application.Features.AssetRequest.Commands.RejectAssetRequest;
using Rowad.ITAM.Application.Features.AssetRequest.Queris.GetAllAssetRequests;
using Rowad.ITAM.Application.Features.AssetRequest.Queris.GetAssetRequestById.cs;
using Rowad.ITAM.Application.Features.AssetRequest.Queris.GetMyRequests;
using System.Threading.Tasks;

namespace Rowad.ITAM.API.Controllers
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AssetRequestController (IMediator _mediator) : AppControllerBase
    {
        [HttpPost]
        [Authorize (Roles ="Employee")]
        public async Task<IActionResult> CreateAssetRequest(CreateAssetRequestCommand command , CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,Manager,ITStaff")]
        public async Task<IActionResult> GetAllAssetRequests([FromQuery] GetAllAssetRequestsQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("{Id:int}")]
        [Authorize(Roles = "Admin,Manager,ITStaff,Employee")]
        public async Task<IActionResult> GetAssetRequestById(int Id, CancellationToken cancellationToken)
        {
            var query = new GetAssetRequestByIdQuery(Id);
            var result = await _mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("Approve")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> ApproveAssetRequest(ApproveAssetRequestCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("Reject")]
        [Authorize(Roles = "Admin,Manager")]
        public async Task<IActionResult> RejectAssetRequest(RejectAssetRequestCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("Cancel")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> CancelAssetRequest(CancelAssetRequestCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("MyRequests")]
        [Authorize(Roles = "Employee")]
        public async Task<IActionResult> GetMyRequests([FromQuery] GetMyRequestsQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }
    }
}
