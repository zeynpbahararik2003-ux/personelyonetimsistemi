using ZeypersoApi.Models;
using ZeypersoApi.Repositories;

namespace ZeypersoApi.Services
{
    public class PersonelService : IPersonelService
    {
        private readonly IPersonelRepository _personelRepo;

        public PersonelService(IPersonelRepository personelRepo)
        {
            _personelRepo = personelRepo;
        }

        public async Task<List<Personel>> GetAllAsync() => await _personelRepo.GetAllAsync();
        public async Task<Personel?> GetByIdAsync(int id) => await _personelRepo.GetByIdAsync(id);
        public async Task<List<Personel>> GetByUnvanAsync(string unvan) => await _personelRepo.GetByUnvanAsync(unvan);
        public async Task<List<Personel>> GetKalanIzinBitenlerAsync() => await _personelRepo.GetKalanIzinBitenlerAsync();
        public async Task<List<Personel>> GetAllOrderBySalaryDescAsync() => await _personelRepo.GetAllOrderBySalaryDescAsync();
        public async Task<Personel> AddAsync(Personel personel) => await _personelRepo.AddAsync(personel);
        public async Task UpdateAsync(Personel personel) => await _personelRepo.UpdateAsync(personel);
        public async Task DeleteAsync(Personel personel) => await _personelRepo.DeleteAsync(personel);
    }
}

