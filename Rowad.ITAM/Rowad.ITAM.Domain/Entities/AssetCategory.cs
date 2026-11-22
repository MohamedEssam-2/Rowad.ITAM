using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Rowad.ITAM.Domain.Entities
{
    public class AssetCategory: BaseEntity<int>
    {
        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<Asset> Assets { get; set; }= new List<Asset>();

        public ICollection<AssetRequest> AssetRequests { get; set; } = new List<AssetRequest>();
    }
}
