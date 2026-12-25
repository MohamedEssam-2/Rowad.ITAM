using MediatR;
using Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAllAssetAssignments;

using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Queries.GetAssetAssignmentById
{
    public record GetAssetAssignmentByIdQuery (int Id ) : IRequest<ResultT<AssetAssignmentResponse>>; 
    
}
