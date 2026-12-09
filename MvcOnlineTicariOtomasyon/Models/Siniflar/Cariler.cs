using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace MvcOnlineTicariOtomasyon.Models.Siniflar
{
    public class Cariler
    {
        [Key]
        public int Cariid { get; set; }
        [Column(TypeName = "varchar")]
        [StringLength(30,ErrorMessage ="En fazla 30 karakter yazabilirsiniz")]
        public string CariAd { get; set; }
        [Column(TypeName = "varchar")]
        [StringLength(30)]
        [Required(ErrorMessage ="Boş geçilemez")]
        public string CariSoyad { get; set; }
        [Column(TypeName = "varchar")]
        [StringLength(15)]
        public string CariSehir { get; set; }
        [Column(TypeName = "varchar")]
        [StringLength(50)]
        public string CariMail { get; set; }
        [Column(TypeName = "varchar")]
        [StringLength(20)]
        public string CariSifre { get; set; }
        [Column(TypeName = "varchar")]
        [StringLength(250)]
        public string CariGorsel { get; set; }
        public bool Durum { get; set; }
        //ilişki
        public ICollection<SatisHareket> SatisHarekets { get; set; }
    }
}