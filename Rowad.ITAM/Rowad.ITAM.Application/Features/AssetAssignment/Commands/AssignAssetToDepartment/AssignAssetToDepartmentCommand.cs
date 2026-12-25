using MediatR;
using Rowad.ITAM.Domain.Enum;
using Rowad.ITAM.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.AssetAssignment.Commands.AssignAssetToDepartment
{
    public record AssignAssetToDepartmentCommand (
        int DepartmentId , 
        int AssetId ,
        string? AssignmentNotes , 
        AssetCondition ConditionAtAssignment) : IRequest<ResultT<AssignAssetToDepartmentResponse>>;
    
}
