namespace UnitTest.Common.EF.ArubaRegistry
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class ArubaRegistry_DbContext : DbContext
    {
        public ArubaRegistry_DbContext()
            : base("name=ArubaRegistry")
        {
        }

        public virtual DbSet<Company> Companies { get; set; }
        public virtual DbSet<CompanyStatu> CompanyStatus { get; set; }
        public virtual DbSet<PasswordResetRequest> PasswordResetRequests { get; set; }
        public virtual DbSet<Role> Roles { get; set; }
        public virtual DbSet<UserRole> UserRoles { get; set; }
        public virtual DbSet<User> Users { get; set; }
        public virtual DbSet<UserStatu> UserStatus { get; set; }
        public virtual DbSet<UsernameRemindRequest> UsernameRemindRequests { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Company>()
                .HasMany(e => e.Users)
                .WithRequired(e => e.Company)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CompanyStatu>()
                .HasMany(e => e.Companies)
                .WithRequired(e => e.CompanyStatu)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PasswordResetRequest>()
                .Property(e => e.RequestToken)
                .IsUnicode(false);

            modelBuilder.Entity<PasswordResetRequest>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<PasswordResetRequest>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<Role>()
                .Property(e => e.Description)
                .IsUnicode(false);

            modelBuilder.Entity<Role>()
                .HasMany(e => e.UserRoles)
                .WithRequired(e => e.Role)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UserRole>()
                .Property(e => e.Username)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<User>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<UserStatu>()
                .HasMany(e => e.Users)
                .WithRequired(e => e.UserStatu)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<UsernameRemindRequest>()
                .Property(e => e.SearchType)
                .IsFixedLength();

            modelBuilder.Entity<UsernameRemindRequest>()
                .Property(e => e.SearchValue)
                .IsFixedLength();

            modelBuilder.Entity<UsernameRemindRequest>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<UsernameRemindRequest>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);
        }
    }
}
