using PurchaseVendorAppService;
using PurchaseVendorModels;
using PurchaseVendorAPI.Models;
using Microsoft.AspNetCore.Mvc;

namespace PurchaseVendorAPI 
{
    [ApiController]
    [Route("api/purchases")]
    public class PurchasesController : ControllerBase
    {
        private readonly PurVenAppService _purchaseService;

        public PurchasesController()
        {
            _purchaseService = new PurVenAppService();
        }

        // get all purchases
        [HttpGet]
        public ActionResult<IEnumerable<PurchaseVendorModels.Purchase>> GetAllPurchases()
        {
            var purchases = _purchaseService.GetAllPurchases();
            return Ok(purchases);
        }

        // get all purchases by vendor name
        [HttpGet("{vendorName}")]
        public ActionResult<IEnumerable<PurchaseVendorModels.Purchase>> GetByVendorName(string vendorName)
        {
            var purchases = _purchaseService.PurchaseFromVendor(vendorName);
            return Ok(purchases);
        }

        // by id
        [HttpGet("{id:guid}")]
        public ActionResult<PurchaseVendorModels.Purchase> GetById(Guid id)
        {
            var purchase = _purchaseService.PurGetById(id);

            if (purchase == null)
            {
                return NotFound();
            }

            return Ok(purchase);
        }

        // by name
        [HttpGet("{purchaseName}")]
        public ActionResult<PurchaseVendorModels.Purchase> GetByPurName(string purchaseName)
        {
            var purchase = _purchaseService.PurGetByPurchaseName(purchaseName);

            if (purchase == null)
            {
                return NotFound();
            }

            return Ok(purchase);
        }

        // add new purchase
        [HttpPost]
        public IActionResult AddPurchase([FromBody] Models.PurchaseModel purchase)
        {
            if (purchase == null)
            {
                return BadRequest("Please fill out the following fields.");
            }

            var newPurchase = new PurchaseVendorModels.Purchase
            {
                ProductID = Guid.NewGuid(),
                PurchaseVndr = purchase.PurchaseVndr,
                PurchaseName = purchase.PurchaseName,
                PurchaseQty = purchase.PurchaseQty,
                PurchaseDate = purchase.PurchaseDate
            };

            var added = _purchaseService.AddPurchase(newPurchase);

            if (!added)
            {
                return Conflict("Purchase could not be added.");
            }

            return CreatedAtAction(nameof(GetById),
                new { id = newPurchase.ProductID },
                newPurchase);
        }

        //update by guid
        [HttpPatch("{id:guid}")]
        public IActionResult UpdatePurchase(Guid id, [FromBody] Models.PurchaseModel purchase)
        {
            if(purchase == null)
            {
                return BadRequest("Please fill out the following fields.");
            }

            var existingPurchase = _purchaseService.PurGetById(id);

            if(existingPurchase == null)
            {
                return NotFound();
            }

            var updatedPurchase = new PurchaseVendorModels.Purchase
            {
                PurchaseVndr = purchase.PurchaseVndr,
                PurchaseName = purchase.PurchaseName,
                PurchaseQty = purchase.PurchaseQty,
                PurchaseDate = purchase.PurchaseDate
            };

            var isSuccess = _purchaseService.ChangePur(updatedPurchase);

            if (!isSuccess)
            {
                return Conflict("Purchase failed to update.");
            }

            return Ok("Successfully Updated Purchase Info");
        }

        //update by name
        [HttpPatch("{purchaseName}")]
        public IActionResult UpdatePurchaseByName(string purchaseName, [FromBody] Models.PurchaseModel purchase)
        {
            if (purchase == null)
            {
                return BadRequest("Please fill out the following fields.");
            }

            var existingPurchase = _purchaseService.PurGetByPurchaseName(purchaseName);

            if (existingPurchase == null)
            {
                return NotFound();
            }

            var updatedPurchase = new PurchaseVendorModels.Purchase
            {
                PurchaseVndr = purchase.PurchaseVndr,
                PurchaseName = purchase.PurchaseName,
                PurchaseQty = purchase.PurchaseQty,
                PurchaseDate = purchase.PurchaseDate
            };

            var isSuccess = _purchaseService.ChangePur(updatedPurchase);

            if (!isSuccess)
            {
                return Conflict("Purchase failed to update.");
            }

            return Ok("Successfully Updated Purchase Info");
        }

        // deleting by guid
        [HttpDelete("{id:guid}")]
        public IActionResult DeletePurchase(Guid id)
        {
            var existingPurchase = _purchaseService.PurGetById(id);

            if (existingPurchase == null)
            {
                return NotFound();
            }

            var removed = _purchaseService.RemovePurchase(existingPurchase);

            if (!removed)
            {
                return Conflict("Purchase could not be removed.");
            }

            return Ok("Successfully Removed Purchase");
        }

        // deleting by name
        [HttpDelete("{purchaseName}")]
        public IActionResult DeletePurchaseByName(string purchaseName)
        {
            var existingPurchase = _purchaseService.PurGetByPurchaseName(purchaseName);

            if (existingPurchase == null)
            {
                return NotFound();
            }

            var removed = _purchaseService.RemovePurchase(existingPurchase);

            if (!removed)
            {
                return Conflict("Purchase could not be removed.");
            }

            return Ok("Successfully Removed Purchase");
        }
    }
}
