using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ASP.NET_Core_MVC.Models
{
    public class Rentals
    {
        [Key]
        public int RentalID { get; set; }

        public int CustomerID { get; set; }
        [ForeignKey("CustomerID")]
        public Customers Customer { get; set; }

        public DateTime RentalDate { get; set; }

        public DateTime ReturnDate { get; set; }

        [StringLength(50)]
        public string Status { get; set; }

        public ICollection<RentalDetails> RentalDetails { get; set; }
    }
}
