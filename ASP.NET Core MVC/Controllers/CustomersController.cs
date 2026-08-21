
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ASP.NET_Core_MVC.Models;

public class CustomersController : Controller
{
    private readonly ComicSystemContext _context;

    public CustomersController(ComicSystemContext context)
    {
        _context = context;
    }

    // GET: CUSTOMERSS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.Customers.ToListAsync());
    }

    // GET: CUSTOMERSS/Details/5
    public async Task<IActionResult> Details(int? customerid)
    {
        if (customerid == null)
        {
            return NotFound();
        }

        var customers = await _context.Customers
            .FirstOrDefaultAsync(m => m.CustomerID == customerid);
        if (customers == null)
        {
            return NotFound();
        }

        return View(customers);
    }

    // GET: CUSTOMERSS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: CUSTOMERSS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("CustomerID,FullName,PhoneNumber")] Customers customers)
    {
        if (ModelState.IsValid)
        {
            customers.RegistrationDate = DateTime.Now;
            _context.Add(customers);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(customers);
    }

    // GET: CUSTOMERSS/Edit/5
    public async Task<IActionResult> Edit(int? customerid)
    {
        if (customerid == null)
        {
            return NotFound();
        }

        var customers = await _context.Customers.FindAsync(customerid);
        if (customers == null)
        {
            return NotFound();
        }
        return View(customers);
    }

    // POST: CUSTOMERSS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? customerid, [Bind("CustomerID,FullName,PhoneNumber,RegistrationDate,Rentals")] Customers customers)
    {
        if (customerid != customers.CustomerID)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(customers);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!CustomersExists(customers.CustomerID))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(customers);
    }

    // GET: CUSTOMERSS/Delete/5
    public async Task<IActionResult> Delete(int? customerid)
    {
        if (customerid == null)
        {
            return NotFound();
        }

        var customers = await _context.Customers
            .FirstOrDefaultAsync(m => m.CustomerID == customerid);
        if (customers == null)
        {
            return NotFound();
        }

        return View(customers);
    }

    // POST: CUSTOMERSS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? customerid)
    {
        var customers = await _context.Customers.FindAsync(customerid);
        if (customers != null)
        {
            _context.Customers.Remove(customers);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool CustomersExists(int? customerid)
    {
        return _context.Customers.Any(e => e.CustomerID == customerid);
    }
}
