using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using PurchaseVendorAppService;

namespace PurchaseVendorAPI.Controllers
{
    [Route("api/vendors")]
    [ApiController]
    public class VendorsController : ControllerBase
    {
        private readonly PurVenAppService _vendorService;

        public VendorsController()
        {
            _vendorService = new PurVenAppService();
        }

        // get all bendors
        [HttpGet]
        public ActionResult<IEnumerable<PurchaseVendorModels.Vendor>> GetAllPurchases()
        {
            var purchases = _vendorService.GetVendors();
            return Ok(purchases);
        }

        // get vendor by id
        [HttpGet("{id:guid}")]
        public ActionResult<PurchaseVendorModels.Vendor> GetVendor(Guid id)
        {
            var vendor = _vendorService.GetVendor(id);

            if (vendor == null)
            {
                return NotFound();
            }

            return Ok(vendor);
        }

        // get vendor by name
        [HttpGet("{vendorName}")]
        public ActionResult<PurchaseVendorModels.Vendor> GetVendorByName(string vendorName)
        {
            var vendor = _vendorService.GetVendorByName(vendorName);

            if (vendor == null)
            {
                return NotFound();
            }

            return Ok(vendor);
        }

        // add new vendor
        [HttpPost]
        public IActionResult AddVendor([FromBody] Models.VendorModel vendor)
        {
            if (vendor == null)
            {
                return BadRequest("Please fill out the following fields.");
            }

            var newVendor = new PurchaseVendorModels.Vendor
            {
                VendorID = Guid.NewGuid(),
                VendorName = vendor.VendorName,
                VendorDescription = vendor.VendorDescription,
                ContactPhone = vendor.ContactPhone,
                ContactEmail = vendor.ContactEmail
            };

            var added = _vendorService.AddVendor(newVendor);

            if (!added)
            {
                return Conflict("Vendor could not be added.");
            }

            return CreatedAtAction(nameof(GetVendor),
                new { id = newVendor.VendorID },
                newVendor);
        }

        //update by guid
        [HttpPatch("{id:guid}")]
        public IActionResult UpdateVendor(Guid id, [FromBody] Models.VendorModel vendor)
        {
            if (vendor == null)
            {
                return BadRequest("Please fill out the following fields.");
            }

            var existingVendor = _vendorService.GetVendor(id);

            if (existingVendor == null)
            {
                return NotFound();
            }

            var updatedVendor = new PurchaseVendorModels.Vendor
            {
                VendorName = vendor.VendorName,
                VendorDescription = vendor.VendorDescription,
                ContactPhone = vendor.ContactPhone,
                ContactEmail = vendor.ContactEmail
            };

            var isSuccess = _vendorService.ChangeInfo(updatedVendor);

            if (!isSuccess)
            {
                return Conflict("Failed Updating Vendor Info");
            }

            return Ok("Successfully Vendor Purchase Info");
        }

        //update by vendorname
        [HttpPatch("{vendorName}")]
        public IActionResult UpdateVendorByName(string vendorName, [FromBody] Models.VendorModel vendor)
        {
            if (vendor == null)
            {
                return BadRequest("Please fill out the following fields.");
            }

            var existingVendor = _vendorService.GetVendorByName(vendorName);

            if (existingVendor == null)
            {
                return NotFound();
            }

            var updatedVendor = new PurchaseVendorModels.Vendor
            {
                VendorName = vendor.VendorName,
                VendorDescription = vendor.VendorDescription,
                ContactPhone = vendor.ContactPhone,
                ContactEmail = vendor.ContactEmail
            };

            var isSuccess = _vendorService.ChangeInfo(updatedVendor);

            if (!isSuccess)
            {
                return Conflict("Failed Updating Vendor Info");
            }

            return Ok("Successfully Updated Vendor Info");
        }

        //delete by guid

        [HttpDelete("{id:guid}")]
        public IActionResult DeleteVendor(Guid id)
        {
            var existingVendor = _vendorService.GetVendor(id);

            if (existingVendor == null)
            {
                return NotFound();
            }

            var removed = _vendorService.RemoveVendor(existingVendor);

            if (!removed)
            {
                return Conflict("Vendor could not be removed.");
            }

            return Ok("Successfully Removed Vendor");
        }

        //delete by name

        [HttpDelete("{vendorName}")]
        public IActionResult DeleteVendorByName(string vendorName)
        {
            var existingVendor = _vendorService.GetVendorByName(vendorName);

            if (existingVendor == null)
            {
                return NotFound();
            }

            var removed = _vendorService.RemoveVendor(existingVendor);

            if (!removed)
            {
                return Conflict("Vendor could not be removed.");
            }

            return Ok("Successfully Removed Vendor");
        }

    }
}
