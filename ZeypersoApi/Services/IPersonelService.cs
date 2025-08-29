using ZeypersoApi.Models;

namespace ZeypersoApi.Services
{
    public interface IPersonelService
    {
        Task<List<Personel>> GetAllAsync();
        Task<Personel?> GetByIdAsync(int id);
        Task<List<Personel>> GetByUnvanAsync(string unvan);
        Task<List<Personel>> GetKalanIzinBitenlerAsync();
        Task<List<Personel>> GetAllOrderBySalaryDescAsync();
        Task<Personel> AddAsync(Personel personel);
        Task UpdateAsync(Personel personel);
        Task DeleteAsync(Personel personel);
    }
}

