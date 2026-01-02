using SymBiosBroadbandAPI2.DBContextConfig;

namespace SymBiosBroadbandAPI2.Config
{
    public interface IUnitOfWork : IDisposable
    {
        Task BeginTransactionAsync();

        Task CommitTransactionAsync();

        Task RollBackAsync();

        Task<int> SaveChangesAsync();

        void SetContextToMultiLocations();
    }
}
