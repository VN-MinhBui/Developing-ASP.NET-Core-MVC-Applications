using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.NET_Core_MVC.Models
{
    public class ComicBook
    {
        [Key]
        public int ComicBookID { get; set; }

        [StringLength(255)]
        public string Title { get; set; }

        [StringLength(255)]
        public string Author { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal PricePerDay { get; set; }
        public ICollection<RentalDetails> RentalDetails { get; set; }
    }
}
