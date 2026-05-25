using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;

namespace CreditCard.Infrastructure2.Persistence
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Proposal> Proposals { get; set; }

        public DbSet<Benefit> Benefits { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Proposal>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.CustomerName).IsRequired().HasMaxLength(200);

                entity.Property(x => x.CPF).IsRequired().HasMaxLength(11);

                entity.Property(x => x.Income).HasPrecision(18, 2);

                entity.Property(x => x.Investments).HasPrecision(18, 2);

                // RELACIONAMENTO 1:N
                entity.HasMany(x => x.Benefits).WithOne().OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<Benefit>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Type).IsRequired();
            });
        }
    }
}
