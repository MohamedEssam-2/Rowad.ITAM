using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Application.Features.Asset.Shared
{
    public record AssetResponse(
     int Id ,
     string AssetTag,
     string Name,
     string? SerialNumber,
     string? Model,
     string? Brand,
     int CategoryId,
     DateTime? PurchaseDate,
     decimal? PurchasePrice,
     DateTime? WarrantyExpiryDate,
     AssetCondition Condition,
     AssetStatus Status,
     string? Description,
     bool IsDeleted);
}
