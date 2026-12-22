using Microsoft.EntityFrameworkCore;
using MVCP2.Data;
using MVCP2.Models.Interfaces;

namespace MVCP2.Models.FuelPurchase
{
    public class FuelPurchaseRepository : ICrud<FuelPurchaseDTO>
    {
        private AppDBContext _dbContext;

        public FuelPurchaseRepository(AppDBContext context)
        {
            _dbContext = context;
        }

        public async Task Create(FuelPurchaseDTO entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            await _dbContext.AddAsync(entity);
             await _dbContext.SaveChangesAsync();
        }

        public async Task Delete(int id)
        {

            var existing = await _dbContext.FuelPurchase.FindAsync(id);
            if (existing != null)
            {
                _dbContext.FuelPurchase.Remove(existing);
                await _dbContext.SaveChangesAsync();
            }
        }

        public async Task<FuelPurchaseDTO?> Get(int id)
        {
            return await _dbContext.FuelPurchase.FindAsync(id);
        }
        

        public async Task<List<FuelPurchaseDTO>> GetAll()
        {
            return await _dbContext.FuelPurchase.AsNoTracking().ToListAsync();
        }

        public async Task Update(FuelPurchaseDTO entity)
        {
            ArgumentNullException.ThrowIfNull(entity);
            if(entity == null)
            {
                throw new ArgumentException("Entity must have a valid Id for update.",nameof(entity));
            }
            var existing = await _dbContext.FuelPurchase.FindAsync(entity.Id);
            if (existing is null)
            {
                throw new KeyNotFoundException($"FuelPurchase with Id {entity.Id} was not found.");
            }

            _dbContext.Entry(existing).CurrentValues.SetValues(entity);
            await _dbContext.SaveChangesAsync();
        }
    }
}
