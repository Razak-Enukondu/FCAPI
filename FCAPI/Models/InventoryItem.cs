using System;
using System.Collections.Generic;

namespace FCAPI.Models
{
    public partial class InventoryItem
    {
        public InventoryItem()
        {
            ShopCampaignsItems = new HashSet<ShopCampaignsItem>();
        }

        public string ItemCountryId { get; set; } = null!;
        public long ItemId { get; set; }
        public string? CountryCode { get; set; }
        public string? StoreCountryId { get; set; }
        public int? StoreNum { get; set; }
        public int? CategoryId { get; set; }
        public string? ItemType { get; set; }
        public int? TypeId { get; set; }
        public int? MakeId { get; set; }
        public string? ItemNumber { get; set; }
        public string? DescriptionEn { get; set; }
        public string? DescriptionEs { get; set; }
        public decimal? RetailPrice { get; set; }
        public decimal? RetailPrice2 { get; set; }
        public string? Manufacturer { get; set; }
        public string? Model { get; set; }
        public string? SerialNumber { get; set; }
        public string? ItemLocation { get; set; }
        public string? Source { get; set; }
        public string? Tag { get; set; }
        public bool? IsDisabled { get; set; }
        public DateTime? InvDate { get; set; }
        public DateTime? CreatedAtUtc { get; set; }
        public DateTime? LastUpdatedAtUtc { get; set; }
        public bool? IsPriced { get; set; }
        public bool? AuthenticityGuarantee { get; set; }

        public virtual Store? StoreCountry { get; set; }
        public virtual ICollection<ShopCampaignsItem> ShopCampaignsItems { get; set; }
    }
}
