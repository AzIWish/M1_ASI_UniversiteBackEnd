using System.Linq.Expressions;
using UniversityDomain.Entities;

namespace UniversityDomain.DataAdapters;

public interface IUeRepository : IRepository<Ue>
{
    public Task<Ue> CreateAsync(Ue entity);
    Task UpdateAsync(Ue entity);
    Task DeleteAsync(long id);
    Task DeleteAsync(Ue entity);
    Task<Ue?> FindAsync(long id);
    Task<Ue?> FindAsync(params object[] keyValues);
    public Task<List<Ue>> FindByConditionAsync(Expression<Func<Ue, bool>> condition);
    Task<List<Ue>> FindAllAsync();
    Task SaveChangesAsync();
}