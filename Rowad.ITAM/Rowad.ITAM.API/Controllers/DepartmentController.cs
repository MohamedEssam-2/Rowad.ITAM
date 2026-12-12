using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rowad.ITAM.Application.Features.Department.Commands.CreateDepatment;
using Rowad.ITAM.Application.Features.Department.Commands.DeleteDepartment;
using Rowad.ITAM.Application.Features.Department.Commands.RestoreDepartment;
using Rowad.ITAM.Application.Features.Department.Commands.UpdateDepartment;
using Rowad.ITAM.Application.Features.Department.Queries.GetAllDepartment;
using Rowad.ITAM.Application.Features.Department.Queries.GetAllEmployeesByDepId;
using Rowad.ITAM.Application.Features.Department.Queries.GetById;
using Rowad.ITAM.Application.Features.Department.Queries.GetDeletedDepartment;

namespace Rowad.ITAM.API.Controllers
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class DepartmentController (IMediator _mediator) : AppControllerBase
    {
        [HttpPost]
        [Authorize (Roles ="Admin")]
        public async Task<IActionResult> CreateDepartment(CreateDepartmentCommand command , CancellationToken cancellationToken)
        {
          var result = await _mediator.Send(command , cancellationToken); 
          return HandleResult(result);  
        }

        [HttpGet]
        [Authorize(Roles = "Admin,ITStaff,Manager")]
        public async Task<IActionResult> GetAllDepartments([FromQuery] GetAllDepartmentQuery query,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("Deleted")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetDeleted([FromQuery] GetDeletedDepartmentQuery query)
        {
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpGet("{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetDepartmentById( int Id ,CancellationToken cancellationToken)
        {
            var dep = new GetDepartmentByIdQuery(Id) ;
            var result = await _mediator.Send(dep, cancellationToken);
            return HandleResult(result);
        }

        [HttpPatch("{Id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateDepartment(int Id, UpdateDepartmentRequest request, CancellationToken cancellationToken)
        {
            var updateCommand = new UpdateDepartmentCommand(Id, request.Name, request.Code, request.Description, request.IsActive);
            var result = await _mediator.Send(updateCommand, cancellationToken);
            return HandleResult(result);
        }

        [HttpDelete("{Id:int}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteDepartment(int Id, CancellationToken cancellationToken)
        {
            var command = new DeleteDepartmentCommand(Id);
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("{id:int}/Restore")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Restore(int id)
        {
            var command = new RestoreDepartmentCommand(id);
            var result = await _mediator.Send(command);
            return HandleResult(result);
        }

        [HttpGet("Id/Employees")]
        [Authorize(Roles = "Admin,ITStaff,Manager")]
        public async Task<IActionResult> GetAllEmplooyesByDepId([FromQuery] GetAllEmployeesByDepIdQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }
    }
}
