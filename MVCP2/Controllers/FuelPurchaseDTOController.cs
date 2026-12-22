
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVCP2.Models.FuelPurchase;
using MVCP2.Data;
using MVCP2.Models.Interfaces;

public class FuelPurchaseDTOController : Controller
{
    private readonly AppDBContext _context;
    private readonly ICrud<FuelPurchaseDTO> _repository;

    public FuelPurchaseDTOController(AppDBContext context, ICrud<FuelPurchaseDTO> repository)
    {
        _context = context;
        _repository = repository;
    }

    // GET: FUELPURCHASEDTOS
    public async Task<IActionResult> Index()
    {
        return View("~/Models/FuelPurchase/FuelPurchase.cshtml",await _context.FuelPurchase.ToListAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Get(int id)
    {
        var fuelPurchase = await _repository.Get(id);
        return fuelPurchase is null ? NotFound() : Ok(fuelPurchase);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(FuelPurchaseDTO fuelPurchase)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        fuelPurchase.Id = 0;
        fuelPurchase.InsertDate ??= DateTime.UtcNow;
        await _repository.Create(fuelPurchase);

        return Ok(new { id = fuelPurchase.Id });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Update(FuelPurchaseDTO fuelPurchase)
    {
        if (!ModelState.IsValid || fuelPurchase.Id <= 0)
        {
            return BadRequest(ModelState);
        }

        fuelPurchase.UpdateDate = DateTime.UtcNow;
        await _repository.Update(fuelPurchase);

        return Ok();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _repository.Delete(id);
        return Ok();
    }

    //// GET: FUELPURCHASEDTOS/Details/5
    //public async Task<IActionResult> Details(int? id)
    //{
    //    if (id == null)
    //    {
    //        return NotFound();
    //    }

    //    var fuelpurchasedto = await _context.FuelPurchase
    //        .FirstOrDefaultAsync(m => m.Id == id);
    //    if (fuelpurchasedto == null)
    //    {
    //        return NotFound();
    //    }

    //    return View(fuelpurchasedto);
    //}

    //// GET: FUELPURCHASEDTOS/Create
    //public IActionResult Create()
    //{
    //    return View();
    //}

    //// POST: FUELPURCHASEDTOS/Create
    //// To protect from overposting attacks, enable the specific properties you want to bind to.
    //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Create([Bind("Id,VehicleId,GRNNo,FuelDate,Liter,PerLiter,PumpName,FuelIncharge,TotalPrice,VehicleName,LedgerId,VoucherId,VendorId,BalanceGRNQty,VehicledId1,VehicledId2,VehicledId3,VehicledId4,Quantity1,Quantity2,Quantity3,Quantity4,TotalQuantity,SiteId,InvoiceId,InvoiceDate,InvQty,InvAmt,SortageQty,CreditAmount,InvoiceNo,ShortageAmount,EffectiveDate,DiscountRate,TransportationRate,NetRatePerKL,GrossAmount,NetPassingAmount,DensityOnInvoice,DensityOnSite,RatePerKL,InsertUserId,UpdateUserId,InsertDate,UpdateDate,VendorTransId,WorkSiteId,ShortageAmtTrans")] FuelPurchaseDTO fuelpurchasedto)
    //{
    //    if (ModelState.IsValid)
    //    {
    //        _context.Add(fuelpurchasedto);
    //        await _context.SaveChangesAsync();
    //        return RedirectToAction(nameof(Index));
    //    }
    //    return View(fuelpurchasedto);
    //}

    //// GET: FUELPURCHASEDTOS/Edit/5
    //public async Task<IActionResult> Edit(int? id)
    //{
    //    if (id == null)
    //    {
    //        return NotFound();
    //    }

    //    var fuelpurchasedto = await _context.FuelPurchase.FindAsync(id);
    //    if (fuelpurchasedto == null)
    //    {
    //        return NotFound();
    //    }
    //    return View(fuelpurchasedto);
    //}

    //// POST: FUELPURCHASEDTOS/Edit/5
    //// To protect from overposting attacks, enable the specific properties you want to bind to.
    //// For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    //[HttpPost]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> Edit(int? id, [Bind("Id,VehicleId,GRNNo,FuelDate,Liter,PerLiter,PumpName,FuelIncharge,TotalPrice,VehicleName,LedgerId,VoucherId,VendorId,BalanceGRNQty,VehicledId1,VehicledId2,VehicledId3,VehicledId4,Quantity1,Quantity2,Quantity3,Quantity4,TotalQuantity,SiteId,InvoiceId,InvoiceDate,InvQty,InvAmt,SortageQty,CreditAmount,InvoiceNo,ShortageAmount,EffectiveDate,DiscountRate,TransportationRate,NetRatePerKL,GrossAmount,NetPassingAmount,DensityOnInvoice,DensityOnSite,RatePerKL,InsertUserId,UpdateUserId,InsertDate,UpdateDate,VendorTransId,WorkSiteId,ShortageAmtTrans")] FuelPurchaseDTO fuelpurchasedto)
    //{
    //    if (id != fuelpurchasedto.Id)
    //    {
    //        return NotFound();
    //    }

    //    if (ModelState.IsValid)
    //    {
    //        try
    //        {
    //            _context.Update(fuelpurchasedto);
    //            await _context.SaveChangesAsync();
    //        }
    //        catch (DbUpdateConcurrencyException)
    //        {
    //            if (!FuelPurchaseDTOExists(fuelpurchasedto.Id))
    //            {
    //                return NotFound();
    //            }
    //            else
    //            {
    //                throw;
    //            }
    //        }
    //        return RedirectToAction(nameof(Index));
    //    }
    //    return View(fuelpurchasedto);
    //}

    //// GET: FUELPURCHASEDTOS/Delete/5
    //public async Task<IActionResult> Delete(int? id)
    //{
    //    if (id == null)
    //    {
    //        return NotFound();
    //    }

    //    var fuelpurchasedto = await _context.FuelPurchase
    //        .FirstOrDefaultAsync(m => m.Id == id);
    //    if (fuelpurchasedto == null)
    //    {
    //        return NotFound();
    //    }

    //    return View(fuelpurchasedto);
    //}

    //// POST: FUELPURCHASEDTOS/Delete/5
    //[HttpPost, ActionName("Delete")]
    //[ValidateAntiForgeryToken]
    //public async Task<IActionResult> DeleteConfirmed(int? id)
    //{
    //    var fuelpurchasedto = await _context.FuelPurchase.FindAsync(id);
    //    if (fuelpurchasedto != null)
    //    {
    //        _context.FuelPurchase.Remove(fuelpurchasedto);
    //    }

    //    await _context.SaveChangesAsync();
    //    return RedirectToAction(nameof(Index));
    //}

    //private bool FuelPurchaseDTOExists(int? id)
    //{
    //    return _context.FuelPurchase.Any(e => e.Id == id);
    //}
}
