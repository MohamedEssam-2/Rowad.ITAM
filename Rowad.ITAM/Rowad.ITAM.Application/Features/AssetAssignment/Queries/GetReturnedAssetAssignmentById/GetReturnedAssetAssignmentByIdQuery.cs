using MediatR;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetReturnedAssetAssignmentById
{
    public record GetReturnedAssetAssignmentByIdQuery(int Id) : IRequest<ResultT<AssetAssignmentResponse>>;
}
