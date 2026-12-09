using GymManagementSystemOnline.Entities;
using System.Linq.Expressions;

namespace GymManagementSystemOnline.Repsoitories.Contract
{
    public interface ISessionRepository
    {
        Task<bool> AnyAsync(Expression<Func<Session, bool>> predicate, CancellationToken ct = default);
    }
}
