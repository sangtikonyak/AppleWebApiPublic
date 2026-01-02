using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SymBiosBroadbandAPI2.TEST_PAYMENTDB
{
    public partial class TestTransactionContext : DbContext
    {
        public TestTransactionContext()
        {
        }

        public TestTransactionContext(DbContextOptions<TestTransactionContext> options)
            : base(options)
        {
        }

        public virtual DbSet<PaymentTransaction> PaymentTransactions { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {

            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
