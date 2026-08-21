using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using ASP.NET_Core_MVC.Models;

namespace ASP.NET_Core_MVC.Controllers
{
    public class RentalsController : Controller
    {
        private readonly ComicSystemContext _context;

        public RentalsController(ComicSystemContext context)
        {
            _context = context;
        }

        public IActionResult Create()
        {
            ViewBag.Customers = new SelectList(_context.Customers, "CustomerID", "FullName");
            ViewBag.ComicBooks = _context.ComicBooks.ToList();
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(int customerId, DateTime returnDate, List<int> comicBookIds, List<int> quantities)
        {
            var rental = new Rentals
            {
                CustomerID = customerId,
                RentalDate = DateTime.Now,
                ReturnDate = returnDate,
                Status = "Đang thuê"
            };
            _context.Rentals.Add(rental);
            await _context.SaveChangesAsync();
            for (int i = 0; i < comicBookIds.Count; i++)
            {
                if (quantities[i] > 0)
                {
                    var comic = await _context.ComicBooks.FindAsync(comicBookIds[i]);
                    var detail = new RentalDetails
                    {
                        RentalID = rental.RentalID,
                        ComicBookID = comicBookIds[i],
                        Quantity = quantities[i],
                        PricePerDay = comic.PricePerDay
                    };
                    _context.RentalDetails.Add(detail);
                }
            }
            await _context.SaveChangesAsync();
            return RedirectToAction("Report");
        }

        [HttpGet]
        public async Task<IActionResult> Report(DateTime? startDate, DateTime? endDate)
        {
            var query = _context.RentalDetails
                .Include(rd => rd.Rental)
                    .ThenInclude(r => r.Customer)
                .Include(rd => rd.ComicBook)
                .AsQueryable();

            if (startDate.HasValue && endDate.HasValue)
            {
                query = query.Where(rd => rd.Rental.RentalDate >= startDate.Value
                                       && rd.Rental.RentalDate <= endDate.Value);
            }

            var result = await query.Select(rd => new ReportViewModel
            {
                BookName = rd.ComicBook.Title,
                RentalDate = rd.Rental.RentalDate,
                ReturnDate = rd.Rental.ReturnDate,
                CustomerName = rd.Rental.Customer.FullName,
                Quantity = rd.Quantity
            }).ToListAsync();

            return View(result);
        }
    }
}
