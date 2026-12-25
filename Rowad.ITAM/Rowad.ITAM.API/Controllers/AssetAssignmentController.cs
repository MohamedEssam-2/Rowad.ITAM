using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToDepartment;
using Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToEmployee;
using Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToNewEmployee;
using Rowad.ITAM.Application.Features.AssetAssignment.Commands.ReturnAssetByEmployee;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllReturnedAssetAssignments;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAssetAssignmentById;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetReturnedAssetAssignmentById;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.MyAssignments;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.MyTeamAssignments;
using Rowad.ITAM.Application.Features.AssetCategory.Commands.CreateAssestCategory;

namespace Rowad.ITAM.API.Controllers
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class AssetAssignmentController(IMediator _mediator ) : AppControllerBase
    {
        [HttpPost("Employee")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> AssignAssetToEmployee([FromBody] AssignAssetToEmployeeCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("NewEmployee")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> AssignAssetToNewEmployee([FromBody] AssignAssetToNewEmployeeCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost ("Department")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> AssignAssetToDepartment([FromBody] AssignAssetToDepartmentCommand command, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetAllAssetAssignments([FromQuery] GetAllAssetAssignmentsQuery query,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);

            return HandleResult(result);
        }

        [HttpGet("{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetAssetAssignmentById(int Id , CancellationToken cancellationToken)
        {
            var query = new GetAssetAssignmentByIdQuery(Id);
            var result = await _mediator.Send(query, cancellationToken);

            return HandleResult(result);
        }

        [HttpPost("Return")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> ReturnAsset(ReturnAssetCommand command ,  CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("Returned")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetAllReturnedAssetAssignments([FromQuery] GetAllReturnedAssetAssignmentsQuery query)
        {
            return HandleResult(await _mediator.Send(query));
        }


        [HttpGet("Returned/{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetReturnedAssetAssignmentById(int Id)
        {
            return HandleResult(await _mediator.Send(new GetReturnedAssetAssignmentByIdQuery(Id)));
        }

        [HttpGet("MyAssignments")]
        [Authorize(Roles = "Employee,Manager")]
        public async Task<IActionResult> GetMyAssignments([FromQuery] GetMyAssignmentsQuery query,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("MyTeamAssignments")]
        [Authorize(Roles = "Manager")]
        public async Task<IActionResult> GetMyTeamAssignments([FromQuery] GetMyTeamAssignmentsQuery query,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }
    }
}
