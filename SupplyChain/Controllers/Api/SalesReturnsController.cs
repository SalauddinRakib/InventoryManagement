using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SupplyChain.Data; 
using SupplyChain.Models.Entities;

namespace SupplyChain.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SalesReturnsController : ControllerBase
    {
        private readonly ApplicationDbContext _context; 

        public SalesReturnsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: api/SalesReturns
        [HttpGet]
        public async Task<ActionResult<IEnumerable<SalesReturn>>> GetSalesReturns()
        {
            return await _context.SalesReturns
                .Include(r => r.SalesDetail) 
                    .ThenInclude(sd => sd.SalesMaster) 
                .Include(r => r.SalesDetail)
                    .ThenInclude(sd => sd.Product) 
                .OrderByDescending(r => r.ReturnDate)
                .ToListAsync();
        }

        // POST: api/SalesReturns
        [HttpPost]
        public async Task<ActionResult<SalesReturn>> PostSalesReturn(SalesReturn salesReturn)
        {
         
            var existingSalesDetail = await _context.SalesDetails
                .Include(sd => sd.Stock) 
                .FirstOrDefaultAsync(sd => sd.Id == salesReturn.SalesDetailId);

            if (existingSalesDetail == null)
            {
                return NotFound("Sales Detail not found. Cannot process return.");
            }

       
            if (salesReturn.ReturnQty > existingSalesDetail.Quantity)
            {
                return BadRequest($"Cannot return {salesReturn.ReturnQty}. Only {existingSalesDetail.Quantity} was sold.");
            }

           
            if (existingSalesDetail.Stock != null)
            {
                
                
                existingSalesDetail.Stock.SalesReturnQty += salesReturn.ReturnQty; 
                existingSalesDetail.Stock.SoldQty -= salesReturn.ReturnQty;        

                // Recalculate AvailableQty robustly using Net Sales logic
                // Since SoldQty is now 'Net Sold', we DO NOT add SalesReturnQty to the Available calculation
                // otherwise we would double-count the return.
                
                decimal totalOut = existingSalesDetail.Stock.SoldQty + 
                                   existingSalesDetail.Stock.PurchaseReturnQty + 
                                   existingSalesDetail.Stock.DamagedQty + 
                                   existingSalesDetail.Stock.WastageQty;
                                   
                decimal totalIn = existingSalesDetail.Stock.InitialQty; 
                //  We intentionally exclude SalesReturnQty from 'totalIn' because 
                // the return is already reflected by decreasing 'totalOut' (SoldQty).

                existingSalesDetail.Stock.AvailableQty = totalIn - totalOut;

                // Mark the Stock entity as Modified so the database knows to update it
                _context.Entry(existingSalesDetail.Stock).State = EntityState.Modified;
            }
            else
            {
                return BadRequest("Linked Stock record not found. Inventory cannot be updated.");
            }

            // 4. Save the Return Entry
            salesReturn.ReturnDate = DateTime.Now;
            _context.SalesReturns.Add(salesReturn);

            // 5. Commit all changes (Save Return + Update Stock)
            await _context.SaveChangesAsync();

            // Return success response
            return Ok(salesReturn);
        }
    }
}