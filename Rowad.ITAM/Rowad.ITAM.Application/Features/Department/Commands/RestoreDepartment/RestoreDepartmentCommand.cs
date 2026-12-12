using MediatR;
using Rowad.ITAM.Application.Features.Department.Queries.Shared;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Department.Commands.RestoreDepartment
{
    public record RestoreDepartmentCommand(int Id) : IRequest<ResultT<DepatmentQueryResponse>>;
}