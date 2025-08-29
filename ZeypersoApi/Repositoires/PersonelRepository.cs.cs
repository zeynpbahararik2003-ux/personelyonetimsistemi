using Microsoft.EntityFrameworkCore;
using ZeypersoApi.Data;
using ZeypersoApi.Models;

namespace ZeypersoApi.Repositories
{
    public class PersonelRepository : EfRepository<Personel>, IPersonelRepository
    {
        public PersonelRepository(ApplicationDbContext db) : base(db) { }

       
        public Task<List<Personel>> GetByUnvanAsync(string unvan)
            => _set.AsNoTracking()
                   .Where(p => p.Unvan == unvan)
                   .ToListAsync();

        
        public Task<List<Personel>> GetKalanIzinBitenlerAsync()
            => _set.AsNoTracking()
                   .Where(p => p.KalanIzin == 0)
                   .ToListAsync();

        
        public Task<List<Personel>> GetAllOrderBySalaryDescAsync()
            => _set.AsNoTracking()
                   .OrderByDescending(p => p.Maas ?? 0m)  
                   .ThenBy(p => p.AdSoyad)                
                   .ToListAsync();
    }
}
