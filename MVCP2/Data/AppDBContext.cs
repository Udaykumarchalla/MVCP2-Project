using Microsoft.EntityFrameworkCore;
using MVCP2.Models.FuelPurchase;

namespace MVCP2.Data
{
    public class AppDBContext :DbContext
    {
        public AppDBContext(DbContextOptions<AppDBContext> options) : base(options)
        {                
        }

        public DbSet<FuelPurchaseDTO> FuelPurchase { get; set; }
    }
}
