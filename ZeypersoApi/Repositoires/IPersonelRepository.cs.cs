using ZeypersoApi.Models;

namespace ZeypersoApi.Repositories
{
    public interface IPersonelRepository : IRepository<Personel>
    {
        Task<List<Personel>> GetByUnvanAsync(string unvan);
        Task<List<Personel>> GetKalanIzinBitenlerAsync();
        Task<List<Personel>> GetAllOrderBySalaryDescAsync();
    }
}



