using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Rowad.ITAM.Application.Features.Employee.Commands.OffboardEmployee;
using Rowad.ITAM.Application.Features.Employee.Commands.RestoreEmployee;
using Rowad.ITAM.Application.Features.Employee.Commands.UpdateEmployee;
using Rowad.ITAM.Application.Features.Employee.Queris.GetAllEmplloyees;
using Rowad.ITAM.Application.Features.Employee.Queris.GetDeletedEmployees;
using Rowad.ITAM.Application.Features.Employee.Queris.GetEmployeeById;
using Rowad.ITAM.Application.Features.Employee.Queris.GetMyEmployee;

namespace Rowad.ITAM.API.Controllers
{
    [Route("api/[controller]")]
    [Produces("application/json")]
    public class EmployeeController(IMediator _mediator) : AppControllerBase
    {
        [HttpGet]
        [Authorize(Roles = "Admin,ITStaff,Manager")]
        public async Task<IActionResult> GetAllEmployees([FromQuery] GetAllEmployeesQuery query, CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query);
            return HandleResult(result);
        }

        [HttpGet("{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff,Manager")]
        public async Task<IActionResult> GetEmployeeById(int Id, CancellationToken cancellationToken)
        {
            var query = new GetEmployeeByIdQuery(Id);
            var result = await _mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }

        [HttpPatch("{Id:int}")]
        [Authorize(Roles = "Admin,ITstaff")]
        public async Task<IActionResult> UpdateEmplyeee(int Id, UpdateEmployeeRequest request, CancellationToken cancellationToken)
        {
            var command = new UpdateEmployeeCommand(Id, request.EmplyeeNumber, request.JobTitle, request.HireDate, request.DepartmentId, request.ManagerId);
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);

        }

        [HttpDelete("{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> OffbaordEmployee(int Id,  CancellationToken cancellationToken)
        {
            var command = new OffboardEmployeeCommand(Id);
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }

        [HttpPost("Restore/{Id:int}")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> RestoreEmployee(int Id, CancellationToken cancellationToken)
        {
            var command = new RestoreEmployeeCommand(Id);
            var result = await _mediator.Send(command, cancellationToken);
            return HandleResult(result);
        }


        [HttpGet("Deleted")]
        [Authorize(Roles = "Admin,ITStaff")]
        public async Task<IActionResult> GetDeletedEmployees([FromQuery] GetDeletedEmployeesQuery query,CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(query, cancellationToken);
            return HandleResult(result);
        }

        [HttpGet("Me")]
        [Authorize]
        public async Task<IActionResult> GetMyEmployee(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetMyEmployeeQuery(),cancellationToken);
            return HandleResult(result);
        }
    }
}
