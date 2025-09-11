using System.ComponentModel.DataAnnotations;

namespace ServiceCatalogue.DataAccess.Models
{
    public class EmailSettings
    {
        public int Id { get; set; }
        public int Emp_No { get; set; }

        [StringLength(256)]
        public string? Emp_Name { get; set; }

        [StringLength(256)]
        public string? EmailName { get; set; } // Unique

        public bool Status { get; set; } // Active/Inactive

        // Audit Fields
        [StringLength(256)]
        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        [StringLength(256)]
        public string? ModifiedBy { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public int? DeletedBy { get; set; }
        public DateTime? DeletedDate { get; set; }
        [StringLength(256)]
        public string? DeletedReason { get; set; }

        // Many-to-Many relationship via EmailConfiguration
        public virtual ICollection<EmailConfiguration> EmailConfigurations { get; set; } = new List<EmailConfiguration>();
    }
}