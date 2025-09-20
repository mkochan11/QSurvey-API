using ApplicationCore.Services.Interfaces;
using Ardalis.Specification.EntityFrameworkCore;

namespace Infrastructure.Data
{
    public class Repository<T> : RepositoryBase<T>, IRepository<T> where T : class
    {
        private readonly AppDbContext dbContext;
        public Repository(AppDbContext dbContext) : base(dbContext)
        {
            this.dbContext = dbContext;
        }
    }
}
