using System.Threading;
using System.Threading.Tasks;

namespace NTierKatmanlar.Entities.Repositories
{
    public interface IUnıtOfWork
    {
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
    }
}