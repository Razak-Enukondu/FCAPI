using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FCAPI.Models
{
    public partial class FCMobileDbContext : DbContext
    {
        public FCMobileDbContext()
        {
        }

        public FCMobileDbContext(DbContextOptions<FCMobileDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<InventoryItem> InventoryItems { get; set; } = null!;
        public virtual DbSet<InventoryItemsImage> InventoryItemsImages { get; set; } = null!;
        public virtual DbSet<ShopCampaign> ShopCampaigns { get; set; } = null!;
        public virtual DbSet<ShopCampaignsItem> ShopCampaignsItems { get; set; } = null!;
        public virtual DbSet<Store> Stores { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                optionsBuilder.UseSqlServer("Data Source=SUNILSSD;Initial Catalog=FCAngular;Integrated Security=True;TrustServerCertificate=True;Encrypt=True;");
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<InventoryItem>(entity =>
            {
                entity.HasKey(e => e.ItemCountryId);

                entity.ToTable("inventory_items");

                entity.Property(e => e.ItemCountryId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("item_country_id");

                entity.Property(e => e.AuthenticityGuarantee).HasColumnName("authenticity_guarantee");

                entity.Property(e => e.CategoryId).HasColumnName("category_id");

                entity.Property(e => e.CountryCode)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("country_code");

                entity.Property(e => e.CreatedAtUtc)
                    .HasColumnType("datetime")
                    .HasColumnName("created_at_utc");

                entity.Property(e => e.DescriptionEn)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasColumnName("description_en");

                entity.Property(e => e.DescriptionEs)
                    .HasMaxLength(1000)
                    .IsUnicode(false)
                    .HasColumnName("description_es");

                entity.Property(e => e.InvDate)
                    .HasColumnType("datetime")
                    .HasColumnName("inv_date");

                entity.Property(e => e.IsDisabled).HasColumnName("is_disabled");

                entity.Property(e => e.IsPriced).HasColumnName("is_priced");

                entity.Property(e => e.ItemId).HasColumnName("item_id");

                entity.Property(e => e.ItemLocation)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("item_location");

                entity.Property(e => e.ItemNumber)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("item_number");

                entity.Property(e => e.ItemType)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("item_type")
                    .IsFixedLength();

                entity.Property(e => e.LastUpdatedAtUtc)
                    .HasColumnType("datetime")
                    .HasColumnName("last_updated_at_utc");

                entity.Property(e => e.MakeId).HasColumnName("make_id");

                entity.Property(e => e.Manufacturer)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("manufacturer");

                entity.Property(e => e.Model)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("model");

                entity.Property(e => e.RetailPrice)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("retail_price");

                entity.Property(e => e.RetailPrice2)
                    .HasColumnType("decimal(18, 2)")
                    .HasColumnName("retail_price_2");

                entity.Property(e => e.SerialNumber)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("serial_number");

                entity.Property(e => e.Source)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("source");

                entity.Property(e => e.StoreCountryId)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("store_country_id");

                entity.Property(e => e.StoreNum).HasColumnName("store_num");

                entity.Property(e => e.Tag)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("tag");

                entity.Property(e => e.TypeId).HasColumnName("type_id");

                entity.HasOne(d => d.StoreCountry)
                    .WithMany(p => p.InventoryItems)
                    .HasForeignKey(d => d.StoreCountryId)
                    .HasConstraintName("FK_inventory_items_stores");
            });

            modelBuilder.Entity<InventoryItemsImage>(entity =>
            {
                entity.ToTable("inventory_items_images");

                entity.Property(e => e.Id)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("id");

                entity.Property(e => e.CreatedAtUtc)
                    .HasColumnType("datetime")
                    .HasColumnName("created_at_utc");

                entity.Property(e => e.ImgPath)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("img_path");

                entity.Property(e => e.ItemCountryId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("item_country_id");
            });

            modelBuilder.Entity<ShopCampaign>(entity =>
            {
                entity.ToTable("shop_campaigns");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.ActiveFromUtc)
                    .HasColumnType("datetime")
                    .HasColumnName("active_from_utc");

                entity.Property(e => e.ActiveToUtc)
                    .HasColumnType("datetime")
                    .HasColumnName("active_to_utc");

                entity.Property(e => e.ButtonTextEn)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("button_text_en");

                entity.Property(e => e.ButtonTextEs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("button_text_es");

                entity.Property(e => e.CountryCode)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("country_code");

                entity.Property(e => e.CreatedAtUtc)
                    .HasColumnType("datetime")
                    .HasColumnName("created_at_utc");

                entity.Property(e => e.CreatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("created_by");

                entity.Property(e => e.ImgPath)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("img_path");

                entity.Property(e => e.IsDisabled).HasColumnName("is_disabled");

                entity.Property(e => e.ItemMaxCount).HasColumnName("item_max_count");

                entity.Property(e => e.LastUpdatedAtUtc)
                    .HasColumnType("datetime")
                    .HasColumnName("last_updated_at_utc");

                entity.Property(e => e.LastUpdatedBy)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("last_updated_by");

                entity.Property(e => e.Name)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("name");

                entity.Property(e => e.ShortDescriptionEn)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("short_description_en");

                entity.Property(e => e.ShortDescriptionEs)
                    .HasMaxLength(250)
                    .IsUnicode(false)
                    .HasColumnName("short_description_es");

                entity.Property(e => e.TitleEn)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("title_en");

                entity.Property(e => e.TitleEs)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("title_es");
            });

            modelBuilder.Entity<ShopCampaignsItem>(entity =>
            {
                entity.ToTable("shop_campaigns_items");

                entity.Property(e => e.Id).HasColumnName("id");

                entity.Property(e => e.CampaignId).HasColumnName("campaign_id");

                entity.Property(e => e.ItemCountryId)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("item_country_id");

                entity.Property(e => e.StoreCountryId)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("store_country_id");

                entity.HasOne(d => d.Campaign)
                    .WithMany(p => p.ShopCampaignsItems)
                    .HasForeignKey(d => d.CampaignId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_shop_campaigns_items_campaign");

                entity.HasOne(d => d.ItemCountry)
                    .WithMany(p => p.ShopCampaignsItems)
                    .HasForeignKey(d => d.ItemCountryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_shop_campaigns_items_inventory");

                entity.HasOne(d => d.StoreCountry)
                    .WithMany(p => p.ShopCampaignsItems)
                    .HasForeignKey(d => d.StoreCountryId)
                    .OnDelete(DeleteBehavior.ClientSetNull)
                    .HasConstraintName("FK_shop_campaigns_items_store");
            });

            modelBuilder.Entity<Store>(entity =>
            {
                entity.HasKey(e => e.StoreCountryId);

                entity.ToTable("stores");

                entity.Property(e => e.StoreCountryId)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("store_country_id");

                entity.Property(e => e.CountryCode)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("country_code");

                entity.Property(e => e.CreatedAtUtc)
                    .HasColumnType("datetime")
                    .HasColumnName("created_at_utc");

                entity.Property(e => e.StoreName)
                    .HasMaxLength(100)
                    .IsUnicode(false)
                    .HasColumnName("store_name");

                entity.Property(e => e.StoreNum).HasColumnName("store_num");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
