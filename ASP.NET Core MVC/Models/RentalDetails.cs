using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.NET_Core_MVC.Models
{
    public class RentalDetails
    {
        [Key]
        public int RentalDetailID { get; set; }

        public int RentalID { get; set; }
        [ForeignKey("RentalID")]
        public Rentals Rental { get; set; }

        public int ComicBookID { get; set; }
        [ForeignKey("ComicBookID")]
        public ComicBook ComicBook { get; set; }

        public int Quantity { get; set; }

        [Column(TypeName = "decimal(10, 2)")]
        public decimal PricePerDay { get; set; }
    }
}
