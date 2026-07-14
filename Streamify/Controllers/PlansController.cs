using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Streamfy.Application.Features.Plans.Commands.CreatePlan;
using Streamfy.Application.Features.Plans.Commands.DeletePlan;
using Streamfy.Application.Features.Plans.Commands.UpdatePlan;
using Streamfy.Application.Features.Plans.Queries.GetPlansList;

namespace Streamfy.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PlansController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PlansController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = "Admin")] 
        public async Task<IActionResult> CreatePlan([FromBody] CreatePlanCommand command)
        {
            var planId = await _mediator.Send(command);
            return Ok(new { Message = "Plan created successfully!", PlanId = planId });
        }

        [HttpGet]
        public async Task<IActionResult> GetAllPlans(CancellationToken cancellationToken)
        {
            var plans=await _mediator.Send(new GetPlansListQuery(), cancellationToken);
            return Ok(plans);
        }

        [HttpPut("{id:int}")] 
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdatePlan(int id, [FromBody] UpdatePlanCommand command, CancellationToken cancellationToken)
        {
            if (id != command.Id)
                return BadRequest(new { Message = "ID mismatch." });

            var isUpdated = await _mediator.Send(command, cancellationToken);

            if (!isUpdated)
                return NotFound(new { Message = $"Plan with ID {id} not found." });

            return Ok(new { Message = "Plan updated successfully!" });
        }

        [HttpDelete("{id:int}")] 
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeletePlan(int id, CancellationToken cancellationToken)
        {
            var isDeleted = await _mediator.Send(new DeletePlanCommand(id), cancellationToken);

            if (!isDeleted)
                return NotFound(new { Message = $"Plan with ID {id} not found." });

            return Ok(new { Message = "Plan deleted successfully!" });
        }
    }
}
