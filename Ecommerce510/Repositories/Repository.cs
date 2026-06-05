using Ecommerce510.Api.DataAccess;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.IdentityModel.Tokens;
using System.Linq.Expressions;

namespace Ecommerce510.Api.Repositories
{
    public class Repository<T> : IRepository<T> where T : class 
    {
        // CRUD
        protected ApplicationDbContext _context;  
        private DbSet<T> _dbSet; 
        public Repository(ApplicationDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }


        public async Task<EntityEntry<T>> CreateAsync(T entity)
        {
           return  await _dbSet.AddAsync(entity);
        }
        public async Task<IEnumerable<T>> GetAsync(
            Expression<Func<T, bool>>? filter = null,
            Expression<Func< T, object >>[]? includes= null , 
            bool tracked = true 
            )
        {
            var entities = _dbSet.AsQueryable();
            // filter 
            if(filter is not null )
                entities = entities.Where(filter);
            if (includes is not null)
                foreach (var item in includes)
                    entities = entities.Include(item); 
            if (!tracked)
                entities = entities.AsNoTracking(); 

            return await entities.ToListAsync(); 
        }
        public async Task<T?> GetOneAsync(
              Expression<Func<T, bool>>? filter = null,
              Expression<Func<T, object>>[]? includes = null,
              bool tracked = true
              )
        {
            return (await GetAsync(filter,includes,tracked)).FirstOrDefault(); 
        }
        public void Update(T entity)
        {
            _dbSet.Update(entity);
        }
        public void  Delete(T entity)
        {
             _dbSet.Remove(entity);
        }
        public async Task<int>  CommitAsync()
        {
            try
            {
                return await _context.SaveChangesAsync();
            }
            catch(Exception ex)
            {
                return 0;
            }
        }
    }
}
