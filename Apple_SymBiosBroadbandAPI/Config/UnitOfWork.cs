
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using SymBiosBroadbandAPI2.DBContextConfig;
using SymBiosBroadbandAPI2.Models.MULTModel.APPLE_MULTILOCATIONS;

namespace SymBiosBroadbandAPI2.Config
{
    public class UnitOfWork : IUnitOfWork
    {

        protected  ApplicationDBContext _applicationDBContext;

        protected readonly APPLE_MULTILOCATIONSContext _aPPLE_MULTILOCATIONSContext;

        private DbContext _context;

        protected IDbContextTransaction _transaction;


        public UnitOfWork(ApplicationDBContext applicationDBContext, APPLE_MULTILOCATIONSContext aPPLE_MULTILOCATIONSContext)
        {
            _applicationDBContext = applicationDBContext;
            _aPPLE_MULTILOCATIONSContext = aPPLE_MULTILOCATIONSContext;
            _context = applicationDBContext;
        }

        public void SetContextToMultiLocations()
        {
            _context = _aPPLE_MULTILOCATIONSContext;
        }
        public async Task BeginTransactionAsync()
        {
          _transaction = await _context.Database.BeginTransactionAsync();   
        }

        public async Task CommitTransactionAsync()
        {
            try
            {
                if (_transaction != null)
                {
                    await _context.SaveChangesAsync();
                    await _transaction.CommitAsync();
                }
            }
            catch
            {
                await RollBackAsync();
                throw;
            }
            finally
            {
                _transaction.Dispose();
            }
        }

        public void Dispose()
        {
            _context.Dispose();
            _transaction?.Dispose();
        }

        public async Task RollBackAsync()
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
                _transaction.Dispose();
            }
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
   

    }
}
