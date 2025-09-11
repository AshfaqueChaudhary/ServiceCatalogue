
namespace ServiceCatalogue.Business.Dtos.AccountDtos
{
    public class AccountReadDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Password { get; set; }
        public string? Description { get; set; }
        public bool IsActive { get; set; }
        public int ServerId { get; set; }
        public string ServerName { get; set; } // لعرض اسم السيرفر
        public int? ApplicationId { get; set; }
        public string? ApplicationName { get; set; } // لعرض اسم التطبيق لو موجود
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }

        //public string? Message { get; set; }
    }
}