using COMPANY_MANAGEMENT_API.Model;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace COMPANY_MANAGEMENT_API.Data
{

    public class Companydbcontext : IdentityDbContext<Iuser>
    {
        public Companydbcontext(DbContextOptions<Companydbcontext> options) : base(options)
        {

        }

        public DbSet<Employee> Employees { get; set; }
        public DbSet<Department> Departments { get; set; }

        public DbSet<Iuser> Iusers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasIndex(e => e.Email).IsUnique();

                entity.ToTable( table =>
                {
                    table.HasCheckConstraint(
                        "my_salary_constrain",
                        "[Salary] > 0");
                });

                entity.HasOne(e=> e.Department).WithMany(d=>d.Employees).HasForeignKey(e => e.DepartmentId);
            });


           /* modelBuilder.Entity<Employee>()
                  .HasIndex(e => e.Email)
                 .IsUnique();

            modelBuilder.Entity<Employee>()
                .ToTable(t => t.HasCheckConstraint(
                    "my_salary_constrain",
                    "[Salary] > 0"));
           */
        }

    }

    }