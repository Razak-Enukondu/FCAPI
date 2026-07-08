using System;
using System.Collections.Generic;

namespace FCAPI.Models
{
    public partial class ShopCampaign
    {
        public ShopCampaign()
        {
            ShopCampaignsItems = new HashSet<ShopCampaignsItem>();
        }

        public long Id { get; set; }
        public string? CountryCode { get; set; }
        public string? Name { get; set; }
        public string? TitleEn { get; set; }
        public string? TitleEs { get; set; }
        public string? ShortDescriptionEn { get; set; }
        public string? ShortDescriptionEs { get; set; }
        public string? ButtonTextEn { get; set; }
        public string? ButtonTextEs { get; set; }
        public int? ItemMaxCount { get; set; }
        public DateTime? CreatedAtUtc { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? LastUpdatedAtUtc { get; set; }
        public string? LastUpdatedBy { get; set; }
        public DateTime? ActiveFromUtc { get; set; }
        public DateTime? ActiveToUtc { get; set; }
        public bool? IsDisabled { get; set; }
        public string? ImgPath { get; set; }

        public virtual ICollection<ShopCampaignsItem> ShopCampaignsItems { get; set; }
    }
}
