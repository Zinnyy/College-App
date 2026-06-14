
using College_App.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace College_App.Data.Repository
{
    public class CollegeRepository<T> : ICollegeRepository<T> where T : class
    {
        private readonly StudentDbContext _dbContext;
        private DbSet<T> _dbSet;
        public CollegeRepository(StudentDbContext dbContext)
        {
            _dbContext = dbContext;
            _dbSet = _dbContext.Set<T>();
        }

    

        public async Task<T> CreateAsync(T dbRecord)
        {
            _dbSet.Add(dbRecord);
            await _dbContext.SaveChangesAsync();
            return dbRecord;
        }

        public async Task<bool> DeleteAsync(T dbRecord)
        {
            _dbSet.Remove(dbRecord);
            await _dbContext.SaveChangesAsync();
            return true;
        }

        public async Task<List<T>> GetAllAsync()
        {
            return await _dbSet.ToListAsync();
        }

        public async Task<T> GetAsync(Expression<Func<T, bool>> filter, bool useNoTracking = false, string? IncludeProperties = null)
        {
            IQueryable<T> query = _dbSet;
            if (useNoTracking)
                query = query.AsNoTracking();

            if (!string.IsNullOrEmpty(IncludeProperties))
            {
                // split by comma, include each navigation property
                foreach (var includeProp in IncludeProperties.Split(',', StringSplitOptions.RemoveEmptyEntries))
                {
                    query = query.Include(includeProp.Trim());
                }
            }

            return await query.FirstOrDefaultAsync(filter);
           //method 1 without the includeproperty
            //if (useNoTracking)
            //    return await _dbSet.AsNoTracking().Where(filter).FirstOrDefaultAsync();

            //else
            //    return await _dbSet.Where(filter).FirstOrDefaultAsync();

        }

        public async Task<List<T>> GetAllByFilterAsync(Expression<Func<T, bool>> filter, bool useNoTracking = false)
        {
            if (useNoTracking)
                return await _dbSet.AsNoTracking().Where(filter).ToListAsync();

            else
                return await _dbSet.Where(filter).ToListAsync();

        }

        //public async Task<T> GetByNameAsync(Expression<Func<T, bool>> filter)
        //{
        //    return await _dbSet.Where(filter).FirstOrDefaultAsync();

        //}


        public async Task<T> UpdateAsync(T dbRecord)
        {
            //var studentUpdate = await _dbSet.Where(s => s.Id == student.Id).FirstOrDefaultAsync();
            //if (studentUpdate == null)

            //    throw new ArgumentNullException($"No student founf with id {student.Id}");


            //studentUpdate.Name = student.Name;
            //studentUpdate.Email = student.Email;
            //studentUpdate.Address = student.Address;

           _dbSet.Update(dbRecord);
            await _dbContext.SaveChangesAsync();
            return dbRecord;
        }
    }
}
