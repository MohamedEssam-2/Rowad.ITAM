using Rowad.ITAM.Domain.Enum;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Entities
{
    public class Asset : BaseEntity<int>
    {
        public string AssetTag { get; set; } = string.Empty;

        public string Name { get; set; } = string.Empty;

        public string? SerialNumber { get; set; }

        public string? Model { get; set; }

        public string? Brand { get; set; }

        public int CategoryId { get; set; }

        public DateTime? PurchaseDate { get; set; }

        public decimal? PurchasePrice { get; set; }

        public DateTime? WarrantyExpiryDate { get; set; }

        public AssetCondition Condition { get; set; } = AssetCondition.Good;

        public AssetStatus Status { get; set; } = AssetStatus.Available;

        public string? Description { get; set; }

        // Navigation Properties

        public AssetCategory Category { get; set; } = null!;

        public ICollection<AssetAssignment> Assignments { get; set; }= new List<AssetAssignment>();

        public ICollection<MaintenanceRecord> MaintenanceRecords { get; set; }= new List<MaintenanceRecord>();
    }
}
