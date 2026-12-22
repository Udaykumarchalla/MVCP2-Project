using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MVCP2.Models.FuelPurchase
{
    [Table("FuelPurchase")]
    public class FuelPurchaseDTO
    {
        [Key]
        public Int32 Id { get; set; }
        public int? VehicleId { get; set; }
        public int? GRNNo { get; set; }
        public DateTime? FuelDate { get; set; }
        public Decimal? Liter { get; set; }
        public Decimal? PerLiter { get; set; }
        public int? PumpName { get; set; }
        public int? FuelIncharge { get; set; }
        public Decimal? TotalPrice { get; set; }
        [Column("VahicleName")]
        public String? VehicleName { get; set; }
        public int? LedgerId { get; set; }
        public int? VoucherId { get; set; }
        public int? VendorId { get; set; }
        public decimal? BalanceGRNQty { get; set; }
        public int? VehicledId1 { get; set; }
        public int? VehicledId2 { get; set; }
        public int? VehicledId3 { get; set; }
        public int? VehicledId4 { get; set; }
        public decimal? Quantity1 { get; set; }
        public decimal? Quantity2 { get; set; }
        public decimal? Quantity3 { get; set; }
        public decimal? Quantity4 { get; set; }
        public decimal? TotalQuantity { get; set; }
        public int? SiteId { get; set; }
        public int? InvoiceId { get; set; }
        public DateTime? InvoiceDate { get; set; } 
        public decimal? InvQty { get; set; }
        public decimal? InvAmt { get; set; }
        public decimal? SortageQty { get; set; }
        public decimal? CreditAmount { get; set; }
        public string? InvoiceNo { get; set; }
        public decimal? ShortageAmount { get; set; }
        public decimal? EffectiveDate { get; set; }
        public decimal? DiscountRate { get; set; }
        public decimal? TransportationRate { get; set; }
        public decimal? NetRatePerKL { get; set; }
        public decimal? GrossAmount { get; set; }
        public decimal? NetPassingAmount { get; set; }
        public decimal? DensityOnInvoice { get; set; }
        public decimal? DensityOnSite { get; set; }
        public decimal? RatePerKL { get; set; }
        public int? InsertUserId { get; set; }
        public int? UpdateUserId { get; set; }
        public DateTime? InsertDate { get; set; }
        public DateTime? UpdateDate { get; set; }
        public int? VendorTransId { get; set; }
        public int? WorkSiteId { get; set; }
        public decimal? ShortageAmtTrans { get; set; }
    }
}
