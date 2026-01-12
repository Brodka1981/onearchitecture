namespace UnitTest.Common.EF.ArubaNotification
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NotificationTemplate")]
    public partial class NotificationTemplate
    {
        [Key]
        [Column(Order = 0)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int NotificationID { get; set; }

        [Key]
        [Column(Order = 1)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int LanguageID { get; set; }

        [Key]
        [Column(Order = 2)]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int ChannelID { get; set; }

        [Required]
        [StringLength(4000)]
        public string TemplateContent { get; set; }

        [Required]
        [StringLength(1000)]
        public string TemplateTitle { get; set; }

        [Required]
        [StringLength(16)]
        public string MailFormat { get; set; }

        public virtual Notification Notification { get; set; }
    }
}
