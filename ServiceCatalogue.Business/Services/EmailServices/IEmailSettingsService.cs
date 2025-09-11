using ServiceCatalogue.Business.Dtos.EmailDtos;
using ServiceCatalogue.Shared.Search;

namespace ServiceCatalogue.Business.Services
{
    public interface IEmailSettingsService
    {
        Task<EmailSettingsReadDto?> AddAsync(EmailSettingsCreateDto dto, string userName);

        Task<EmailSettingsReadDto?> UpdateAsync(int id, EmailSettingsUpdateDto dto, string userName); // Takes EmailSetting ID
        Task<bool> DeleteAsync(int id);
        Task<EmailSettingsReadDto?> GetByIdAsync(int id);
        Task<IEnumerable<EmailSettingsReadDto>> GetAllAsync();
        Task<int> GetEmailsCountAsync(); // Active count
        Task<int> GetEmailsCountsAsync(); // Total countdsa
        Task<bool> EmailNameExistsAsync(string name, int exceptId = 0);
        Task<EmailSettingsDetailsDto?> GetDetailsByIdAsync(int id);
        Task<IEnumerable<EmailSettingsReadDto>> SearchAsync(EmailSettingsSearchCriteriaDto criteria);
    }
}