using Microsoft.AspNetCore.Mvc;
using StoreManagementAppService;
using StoreManagementDataService;
using StoreManagementModels;
using StoreManagementAPI.Models;

namespace StoreManagementAPI.Controllers
{
    [ApiController]
    [Route("api/branches")]
    public class BranchesController : ControllerBase
    {
        private readonly BranchAppService _appService;

        public BranchesController()
        {
            _appService = new BranchAppService(new BranchDBData());
        }

        //GET: api/branches
        [HttpGet]
        public ActionResult<IEnumerable<Branch>> GetAllBranches()
        {
            var branches = _appService.GetBranches();
            return Ok(branches);
        }

        //GET: api/branches/:id
        [HttpGet("{id:guid}")]
        public ActionResult<Branch> GetBranchById(Guid id)
        {
            var branch = _appService.GetBranches()
                .FirstOrDefault(b => b.BranchId == id);

            if (branch == null)
                return NotFound();

            return Ok(branch);
        }

        //POST: api/branches
        [HttpPost]
        public IActionResult CreateBranch([FromBody] BranchViewModel branch)
        {
            if (branch == null)
                return BadRequest("Branch data is required.");

            var newBranch = new Branch
            {
                BranchId = Guid.NewGuid(),
                BranchName = branch.BranchName,
                BranchLocation = branch.BranchLocation
            };

            _appService.AddBranch(newBranch);

            return CreatedAtAction(
                nameof(GetBranchById),
                new { id = newBranch.BranchId },
                newBranch);
        }

        //PUT: api/branches/:id
        [HttpPut("{id:guid}")]
        public IActionResult UpdateBranch(Guid id, [FromBody] BranchViewModel branch)
        {
            if (branch == null)
                return BadRequest("Branch data is required.");

            var existing = _appService.GetBranches()
                .FirstOrDefault(b => b.BranchId == id);

            if (existing == null)
                return NotFound();

            var updatedBranch = new Branch
            {
                BranchId = id,
                BranchName = branch.BranchName,
                BranchLocation = branch.BranchLocation
            };

            _appService.UpdateBranch(updatedBranch);

            return NoContent();
        }

        //PATCH: api/branches/:id
        [HttpPatch("{id:guid}")]
        public IActionResult PartialUpdateBranch(Guid id, [FromBody] BranchViewModel branch)
        {
            if (branch == null)
                return BadRequest("Branch data is required.");

            var existing = _appService.GetBranches()
                .FirstOrDefault(b => b.BranchId == id);

            if (existing == null)
                return NotFound();

            if (!string.IsNullOrWhiteSpace(branch.BranchName))
                existing.BranchName = branch.BranchName;

            if (!string.IsNullOrWhiteSpace(branch.BranchLocation))
                existing.BranchLocation = branch.BranchLocation;

            _appService.UpdateBranch(existing);

            return NoContent();
        }

        //DELETE: api/branches/:id
        [HttpDelete("{id:guid}")]
        public IActionResult DeleteBranch(Guid id)
        {
            var existing = _appService.GetBranches()
                .FirstOrDefault(b => b.BranchId == id);

            if (existing == null)
                return NotFound();

            _appService.RemoveBranch(id);

            return NoContent();
        }
    }
}