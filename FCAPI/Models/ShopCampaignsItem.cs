using System;
using System.Collections.Generic;

namespace FCAPI.Models
{
    public partial class ShopCampaignsItem
    {
        public long Id { get; set; }
        public long CampaignId { get; set; }
        public string StoreCountryId { get; set; } = null!;
        public string ItemCountryId { get; set; } = null!;

        public virtual ShopCampaign Campaign { get; set; } = null!;
        public virtual InventoryItem ItemCountry { get; set; } = null!;
        public virtual Store StoreCountry { get; set; } = null!;
    }
}
