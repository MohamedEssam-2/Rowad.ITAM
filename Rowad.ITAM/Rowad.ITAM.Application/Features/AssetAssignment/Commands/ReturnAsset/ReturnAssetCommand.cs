using MediatR;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.ReturnAssetByEmployee
{
    public record ReturnAssetCommand 
    (
        int AssignmentId,
        string? ReturnNotes,
        AssetCondition ConditionAtReturn
    ) : IRequest<ResultT<ReturnAssetResponse>>;


}
