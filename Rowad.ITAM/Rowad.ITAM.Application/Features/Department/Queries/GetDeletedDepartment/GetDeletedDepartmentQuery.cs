
using MediatR;
using Rowad.ITAM.Application.Comman.Pagination;
using Rowad.ITAM.Application.Features.Department.Queries.Shared;
using Rowad.ITAM.Domain.Shared;

namespace Rowad.ITAM.Application.Features.Department.Queries.GetDeletedDepartment
{
    public record GetDeletedDepartmentQuery(
        int PageSize = 5,
        int PageIndex = 1,
        string? Search = null
    ) : IRequest<ResultT<PaginatedList<DepatmentQueryResponse>>>;
}
