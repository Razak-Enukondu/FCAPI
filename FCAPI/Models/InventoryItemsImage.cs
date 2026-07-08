using System;
using System.Collections.Generic;

namespace FCAPI.Models
{
    public partial class InventoryItemsImage
    {
        public string Id { get; set; } = null!;
        public string? ItemCountryId { get; set; }
        public string? ImgPath { get; set; }
        public DateTime? CreatedAtUtc { get; set; }
    }
}
