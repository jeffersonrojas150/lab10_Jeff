using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using lab11_A.Models;
using Microsoft.AspNetCore.Mvc.Rendering;

public class InvoicesController : Controller
{
    private readonly AppDbContext _context;

    public InvoicesController(AppDbContext context)
    {
        _context = context;
    }

    // GET: INVOICES
    public async Task<IActionResult> Index()
    {
        return View(await _context.Invoices
            .Include(i => i.Customer)
            .Where(i => i.IsActive == true)
            .ToListAsync());
    }

    // GET: INVOICES/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null) return NotFound();

        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .FirstOrDefaultAsync(m => m.InvoiceId == id);
        if (invoice == null) return NotFound();

        return View(invoice);
    }

    // GET: INVOICES/Create
    public IActionResult Create()
    {
        ViewBag.CustomerId = new SelectList(_context.Customers.Where(c => c.IsActive == true), "CustomerId", "FirstName");
        return View();
    }

    // POST: INVOICES/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("InvoiceId,CustomerId,Date,InvoiceNumber,Total")] Invoice invoice)
    {
        if (ModelState.IsValid)
        {
            invoice.IsActive = true;
            _context.Add(invoice);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        ViewBag.CustomerId = new SelectList(_context.Customers.Where(c => c.IsActive == true), "CustomerId", "FirstName");
        return View(invoice);
    }

    // GET: INVOICES/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null) return NotFound();

        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice == null) return NotFound();

        ViewBag.CustomerId = new SelectList(_context.Customers.Where(c => c.IsActive == true), "CustomerId", "FirstName", invoice.CustomerId);
        return View(invoice);
    }

    // POST: INVOICES/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("InvoiceId,CustomerId,Date,InvoiceNumber,Total")] Invoice invoice)
    {
        if (id != invoice.InvoiceId) return NotFound();

        if (ModelState.IsValid)
        {
            try
            {
                invoice.IsActive = true;
                _context.Update(invoice);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!InvoiceExists(invoice.InvoiceId)) return NotFound();
                else throw;
            }
            return RedirectToAction(nameof(Index));
        }
        ViewBag.CustomerId = new SelectList(_context.Customers.Where(c => c.IsActive == true), "CustomerId", "FirstName", invoice.CustomerId);
        return View(invoice);
    }

    // GET: INVOICES/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null) return NotFound();

        var invoice = await _context.Invoices
            .Include(i => i.Customer)
            .FirstOrDefaultAsync(m => m.InvoiceId == id);
        if (invoice == null) return NotFound();

        return View(invoice);
    }

    // POST: INVOICES/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var invoice = await _context.Invoices.FindAsync(id);
        if (invoice != null)
        {
            invoice.IsActive = false;
            _context.Update(invoice);
            await _context.SaveChangesAsync();
        }
        return RedirectToAction(nameof(Index));
    }

    private bool InvoiceExists(int? id)
    {
        return _context.Invoices.Any(e => e.InvoiceId == id);
    }
}