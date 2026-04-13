using SupplyChain.Data.Repositories;
using SupplyChain.Models.Entities;
using SupplyChain.Services.Interfaces;

namespace SupplyChain.Services.Implementations
{
    public class PurchaseMasterService : IPurchaseMasterService
    {
        private readonly IPurchaseMasterRepository _repository;
      
        private readonly IStockRepository _stockRepository;
        private readonly ILotRepository _lotRepository;

       
        private readonly IPaymentTransactionRepository _paymentRepository;

        private readonly IPurchaseReturnRepository _returnRepository;

        public PurchaseMasterService(
            IPurchaseMasterRepository repository,
            IStockRepository stockRepository,
            ILotRepository lotRepository,
            IPaymentTransactionRepository paymentRepository,
            IPurchaseReturnRepository returnRepository)
        {
            _repository = repository;
            _stockRepository = stockRepository;
            _lotRepository = lotRepository;
            _paymentRepository = paymentRepository;
            _returnRepository = returnRepository;
        }

        public async Task<IEnumerable<PurchaseMaster>> GetAllPurchasesAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<PurchaseMaster?> GetPurchaseByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<PurchaseMaster?> GetPurchaseByInvoiceNoAsync(string invoiceNo)
        {
            return await _repository.GetByInvoiceNoAsync(invoiceNo);
        }

        public async Task<IEnumerable<PurchaseMaster>> GetPurchasesBySupplierAsync(int supplierId)
        {
            return await _repository.GetBySupplierIdAsync(supplierId);
        }

        public async Task<IEnumerable<PurchaseMaster>> GetPurchasesByDateAsync(DateTime start, DateTime end)
        {
            return await _repository.GetByDateRangeAsync(start, end);
        }

        public async Task CreatePurchaseAsync(PurchaseMaster purchaseMaster)
        {
            
            purchaseMaster.DueAmount = purchaseMaster.TotalAmount - purchaseMaster.PaidAmount;

            if (string.IsNullOrEmpty(purchaseMaster.InvoiceNo))
            {
                purchaseMaster.InvoiceNo = $"INV-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}";
            }


            await _repository.AddAsync(purchaseMaster);

            // 4. LOOP: Create LOT -> then Create STOCK
            if (purchaseMaster.PurchaseDetails != null)
            {
                foreach (var detail in purchaseMaster.PurchaseDetails)
                {
                    await CreateLotAndStock(detail);
                }
            }
        }

        private async Task CreateLotAndStock(PurchaseDetail detail)
        {
            
            var newLot = new Lot
            {
                ProductId = detail.ProductId,
                PurchaseDetailId = detail.Id, 

               
                LotNumber = $"LOT-{DateTime.Now:yyyyMMdd}-{Guid.NewGuid().ToString().Substring(0, 4).ToUpper()}",

                CostPrice = detail.UnitCost, 
                MRP = detail.MRP,            

                ManufacturingDate = DateTime.Now, 
                ExpiryDate = DateTime.Now.AddYears(1), 

                QRCodeData = Guid.NewGuid().ToString() 
            };

          
            await _lotRepository.AddAsync(newLot);


           
            var newStock = new Stock
            {
                ProductId = detail.ProductId,
                LotId = newLot.Id, 

               
                InitialQty = detail.Quantity,

               
                AvailableQty = detail.Quantity,

                
                SoldQty = 0,
                SalesReturnQty = 0,
                PurchaseReturnQty = 0,
                DamagedQty = 0,
                WastageQty = 0,
                IsStockOut = false
            };

           
            await _stockRepository.AddAsync(newStock);
        }

        public async Task UpdatePurchaseAsync(PurchaseMaster purchaseMaster)
        {
            
            var existingPurchase = await _repository.GetByIdAsync(purchaseMaster.Id);
            if (existingPurchase == null) throw new Exception("Purchase not found");

            
            existingPurchase.SupplierId = purchaseMaster.SupplierId;
            existingPurchase.PurchaseDate = purchaseMaster.PurchaseDate;
            existingPurchase.InvoiceNo = purchaseMaster.InvoiceNo;
            existingPurchase.TotalAmount = purchaseMaster.TotalAmount;
            existingPurchase.PaidAmount = purchaseMaster.PaidAmount;
            existingPurchase.Status = purchaseMaster.Status;
            existingPurchase.DueAmount = purchaseMaster.TotalAmount - purchaseMaster.PaidAmount;

            var incomingDetails = purchaseMaster.PurchaseDetails ?? new List<PurchaseDetail>();
            var existingDetails = existingPurchase.PurchaseDetails.ToList();

            foreach (var existingDetail in existingDetails)
            {
                if (!incomingDetails.Any(d => d.Id == existingDetail.Id))
                {
                    
                    // Validate: Cannot remove if sold
                    if (existingDetail.Lot != null && existingDetail.Lot.Stock != null)
                    {
                        if (existingDetail.Lot.Stock.SoldQty > 0)
                            throw new InvalidOperationException($"Cannot remove product '{existingDetail.Product?.Name ?? existingDetail.ProductId.ToString()}' as it has been sold.");

                        // Delete specific Returns for this detail first
                        var returns = await _returnRepository.GetByPurchaseDetailIdAsync(existingDetail.Id);
                        foreach (var ret in returns)
                        {
                            await _returnRepository.DeleteAsync(ret.Id);
                        }

                        await _stockRepository.DeleteAsync(existingDetail.Lot.Stock.Id);
                        await _lotRepository.DeleteAsync(existingDetail.Lot.Id);
                    }
                    existingPurchase.PurchaseDetails.Remove(existingDetail);
                }
            }

            // B. Update or Add Details
            foreach (var incomingDetail in incomingDetails)
            {
                var existingDetail = existingDetails.FirstOrDefault(d => d.Id == incomingDetail.Id && d.Id != 0);

                if (existingDetail != null)
                {
                    // Update existing detail
                    existingDetail.ProductId = incomingDetail.ProductId;
                    
                    // If quantity, cost, or MRP changed, update Lot and Stock
                    bool changed = existingDetail.Quantity != incomingDetail.Quantity || 
                                   existingDetail.UnitCost != incomingDetail.UnitCost ||
                                   existingDetail.MRP != incomingDetail.MRP;
                                   
                    existingDetail.Quantity = incomingDetail.Quantity;
                    existingDetail.UnitCost = incomingDetail.UnitCost;
                    existingDetail.MRP = incomingDetail.MRP;

                    if (changed && existingDetail.Lot != null)
                    {
                        existingDetail.Lot.ProductId = incomingDetail.ProductId;
                        existingDetail.Lot.CostPrice = incomingDetail.UnitCost;
                        existingDetail.Lot.MRP = incomingDetail.MRP;
                        await _lotRepository.UpdateAsync(existingDetail.Lot);

                        if (existingDetail.Lot.Stock != null)
                        {
                            existingDetail.Lot.Stock.ProductId = incomingDetail.ProductId;
                            // Validate Qty Reduction
                            if (incomingDetail.Quantity < existingDetail.Lot.Stock.SoldQty)
                            {
                                throw new InvalidOperationException($"Cannot reduce quantity below Sold Quantity ({existingDetail.Lot.Stock.SoldQty}) for product '{existingDetail.Product?.Name ?? existingDetail.ProductId.ToString()}'.");
                            }

                            // Calculate new AvailableQty correctly based on sales/returns history
                            // Available = Initial - Sold - Damaged - Wastage + SalesReturn (+ PurchaseReturn handled elsewhere? PurchaseReturn reduces stock? If we reduce initial, we implicitly reduce available)
                            // If PurchaseReturn exists, it should have reduced AvailableQty.
                            // Logic: AvailableQty = InitialQty (new) - Sold + SalesReturn - Damage - Wastage - PurchaseReturn
                            
                            existingDetail.Lot.Stock.InitialQty = incomingDetail.Quantity;
                            existingDetail.Lot.Stock.AvailableQty = (incomingDetail.Quantity + existingDetail.Lot.Stock.SalesReturnQty) - 
                                                                    (existingDetail.Lot.Stock.SoldQty + existingDetail.Lot.Stock.PurchaseReturnQty + 
                                                                     existingDetail.Lot.Stock.DamagedQty + existingDetail.Lot.Stock.WastageQty);
                            
                            await _stockRepository.UpdateAsync(existingDetail.Lot.Stock);
                        }
                    }
                }
                else
                {
                    // Add new detail
                    var newDetail = new PurchaseDetail
                    {
                        PurchaseMasterId = existingPurchase.Id,
                        ProductId = incomingDetail.ProductId,
                        Quantity = incomingDetail.Quantity,
                        UnitCost = incomingDetail.UnitCost,
                        MRP = incomingDetail.MRP
                    };
                    existingPurchase.PurchaseDetails.Add(newDetail);
                    
                    
                }
            }

            await _repository.UpdateAsync(existingPurchase);

            //  After update, check for any NEW details (Id was 0) and create their Lots/Stocks
            // Re-fetch to get IDs
            var updatedPurchase = await _repository.GetByIdAsync(existingPurchase.Id);
            foreach (var detail in updatedPurchase.PurchaseDetails)
            {
                if (detail.Lot == null)
                {
                    await CreateLotAndStock(detail);
                }
            }
        }

        public async Task DeletePurchaseAsync(int id)
        {
            // Get the purchase with all related data
            var purchase = await _repository.GetByIdAsync(id);
            if (purchase == null)
                throw new Exception("Purchase not found");

            // 1. Check for Sales usage first
            if (purchase.PurchaseDetails != null)
            {
                foreach (var detail in purchase.PurchaseDetails)
                {
                    if (detail.Lot?.Stock != null && detail.Lot.Stock.SoldQty > 0)
                    {
                         throw new InvalidOperationException($"Cannot delete purchase because product '{detail.Product?.Name ?? detail.ProductId.ToString()}' has been sold (Qty: {detail.Lot.Stock.SoldQty}). Please return items first.");
                    }
                }
            }

            // 2. Delete linked Payment Transactions
            var connectedPayments = await _paymentRepository.GetByPurchaseMasterIdAsync(id);
            foreach (var payment in connectedPayments)
            {
               await _paymentRepository.DeleteAsync(payment.Id);
            }

            // 3. Delete related entities in the correct order
            if (purchase.PurchaseDetails != null)
            {
                foreach (var detail in purchase.PurchaseDetails.ToList())
                {
                    // 3a. Delete Purchase Returns linked to this detail
                    var returns = await _returnRepository.GetByPurchaseDetailIdAsync(detail.Id);
                    foreach(var ret in returns)
                    {
                        await _returnRepository.DeleteAsync(ret.Id);
                    }

                    // Delete Stock first (if exists)
                    if (detail.Lot != null && detail.Lot.Stock != null)
                    {
                        await _stockRepository.DeleteAsync(detail.Lot.Stock.Id);
                    }

                    // Then delete Lot (if exists)
                    if (detail.Lot != null)
                    {
                        await _lotRepository.DeleteAsync(detail.Lot.Id);
                    }

                    // PurchaseDetail will be deleted automatically when PurchaseMaster is deleted
                    // due to cascade delete configuration in the database
                }
            }

            // Finally delete the PurchaseMaster
            await _repository.DeleteAsync(id);
        }
    }
}