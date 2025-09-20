using Ardalis.Specification;

namespace ApplicationCore.Services.Interfaces
{
    public interface IRepository<T> : IRepositoryBase<T> where T : class
    {
    }
}