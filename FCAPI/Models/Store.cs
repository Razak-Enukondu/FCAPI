using System;
using System.Collections.Generic;

namespace FCAPI.Models
{
    public partial class Store
    {
        public Store()
        {
            InventoryItems = new HashSet<InventoryItem>();
            ShopCampaignsItems = new HashSet<ShopCampaignsItem>();
        }

        public string StoreCountryId { get; set; } = null!;
        public int? StoreNum { get; set; }
        public string? CountryCode { get; set; }
        public string? StoreName { get; set; }
        public DateTime? CreatedAtUtc { get; set; }

        public virtual ICollection<InventoryItem> InventoryItems { get; set; }
        public virtual ICollection<ShopCampaignsItem> ShopCampaignsItems { get; set; }
    }
}
