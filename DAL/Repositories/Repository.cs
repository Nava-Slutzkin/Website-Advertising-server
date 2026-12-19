using DAL.data;
using Microsoft.EntityFrameworkCore;

namespace DAL.Repositories
{
    public class Repository<T> : IRepository<T> where T : class
    {
        protected readonly AdvertisingContext _context;
        protected readonly DbSet<T> _set;

        public Repository(AdvertisingContext context)
        {
            _context = context;
            _set = context.Set<T>();
        }

        public virtual async Task<T?> GetByIdAsync(int id)
        {
            return await _set.FindAsync(id);
        }

        public virtual async Task<List<T>> GetAllAsync()
        {
            return await _set.ToListAsync();
        }

        public virtual async Task<T> AddAsync(T item)
        {
            await _set.AddAsync(item);
            await _context.SaveChangesAsync();
            return item;
        }

        public virtual async Task<T?> UpdateAsync(T item)
        {
            var primaryKey = _context.Model.FindEntityType(typeof(T))?.FindPrimaryKey();
            if (primaryKey is null || primaryKey.Properties.Count != 1)
                return null;

            var keyValue = _context.Entry(item).Property(primaryKey.Properties[0].Name).CurrentValue;
            if (keyValue is null)
                return null;

            var existingItem = await _set.FindAsync(keyValue);
            if (existingItem is null)
                return null;

            _context.Entry(existingItem).CurrentValues.SetValues(item);
            await _context.SaveChangesAsync();
            return existingItem;
        }

        public virtual async Task<bool> DeleteAsync(int id)
        {
            var item = await _set.FindAsync(id);
            if (item == null) return false;
            _set.Remove(item);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}