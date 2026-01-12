namespace UnitTest.Common.EF.ArubaNotification
{
    using System;
    using System.Data.Entity;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Linq;

    public partial class ArubaNotification_DbContext : DbContext
    {
        public ArubaNotification_DbContext()
            : base("name=ArubaNotification")
        {
        }

        public virtual DbSet<DeliverData> DeliverData { get; set; }
        public virtual DbSet<DeliveryChannels> DeliveryChannels { get; set; }
        public virtual DbSet<DeliveryStatus> DeliveryStatus { get; set; }
        public virtual DbSet<Languages> Languages { get; set; }
        public virtual DbSet<Notification> Notification { get; set; }
        public virtual DbSet<NotificationEvent> NotificationEvent { get; set; }
        public virtual DbSet<NotificationEventParameters> NotificationEventParameters { get; set; }
        public virtual DbSet<NotificationTemplate> NotificationTemplate { get; set; }
        public virtual DbSet<NotificationTypes> NotificationTypes { get; set; }
        public virtual DbSet<Parameters> Parameters { get; set; }
        public virtual DbSet<ParameterTypes> ParameterTypes { get; set; }
        public virtual DbSet<ServiceTypes> ServiceTypes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DeliverData>()
                .Property(e => e.Recipient)
                .IsUnicode(false);

            modelBuilder.Entity<DeliveryChannels>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<DeliveryChannels>()
                .HasMany(e => e.DeliverData)
                .WithRequired(e => e.DeliveryChannels)
                .HasForeignKey(e => e.ChannelID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<DeliveryStatus>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<DeliveryStatus>()
                .HasMany(e => e.DeliverData)
                .WithRequired(e => e.DeliveryStatus)
                .HasForeignKey(e => e.StatusID)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Languages>()
                .Property(e => e.IsoCode)
                .IsUnicode(false);

            modelBuilder.Entity<Languages>()
                .Property(e => e.Name)
                .IsUnicode(false);

            modelBuilder.Entity<Notification>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<Notification>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<Notification>()
                .HasMany(e => e.NotificationEvent)
                .WithRequired(e => e.Notification)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Notification>()
                .HasMany(e => e.NotificationTemplate)
                .WithRequired(e => e.Notification)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Notification>()
                .HasMany(e => e.Parameters)
                .WithRequired(e => e.Notification)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<NotificationEvent>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<NotificationEvent>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<NotificationEvent>()
                .HasMany(e => e.DeliverData)
                .WithRequired(e => e.NotificationEvent)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<NotificationEvent>()
                .HasMany(e => e.NotificationEventParameters)
                .WithRequired(e => e.NotificationEvent)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<NotificationEventParameters>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<NotificationEventParameters>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<NotificationTemplate>()
                .Property(e => e.TemplateContent)
                .IsUnicode(false);

            modelBuilder.Entity<NotificationTemplate>()
                .Property(e => e.TemplateTitle)
                .IsUnicode(false);

            modelBuilder.Entity<NotificationTypes>()
                .HasMany(e => e.Notification)
                .WithRequired(e => e.NotificationTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<Parameters>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<Parameters>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<Parameters>()
                .HasMany(e => e.NotificationEventParameters)
                .WithRequired(e => e.Parameters)
                .HasForeignKey(e => new { e.NotificationID, e.ParameterName })
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ParameterTypes>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterTypes>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);

            modelBuilder.Entity<ParameterTypes>()
                .HasMany(e => e.Parameters)
                .WithRequired(e => e.ParameterTypes)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<ServiceTypes>()
                .Property(e => e.CreatedBy)
                .IsUnicode(false);

            modelBuilder.Entity<ServiceTypes>()
                .Property(e => e.ModifiedBy)
                .IsUnicode(false);
        }
    }
}
