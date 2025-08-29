
using System.ComponentModel.DataAnnotations.Schema;

namespace ZeypersoApi.Models
{
    [Table("Personeller", Schema = "dbo")]
    public class Personel
    {
        public int Id { get; set; }

        [Column("AdSoyad")]
        public string AdSoyad { get; set; } = string.Empty;   

        [Column("KullanilanIzin")]
        public int KullanilanIzin { get; set; }

        [Column("KalanIzin")]
        public int KalanIzin { get; set; }

        [Column("Maas")]
        public decimal? Maas { get; set; }    

        [Column("Unvan")]
        public string Unvan { get; set; } = string.Empty;    
        
    }
}
