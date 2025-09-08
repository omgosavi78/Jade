using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using InfoSphere.DTOs;
using InfoSphere.Services;

namespace InfoSphere.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FaqsController : ControllerBase
    {
        private readonly IFaqService _faqService;

        public FaqsController(IFaqService faqService)
        {
            _faqService = faqService;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<FaqDto>>> GetFaqs()
        {
            var faqs = await _faqService.GetFaqsAsync();
            return Ok(faqs);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<FaqDto>> GetFaq(long id)
        {
            var faq = await _faqService.GetFaqByIdAsync(id);
            if (faq == null)
            {
                return NotFound();
            }

            return Ok(faq);
        }

        [HttpPost]
        [Authorize(Roles = "super_admin,content_admin")]
        public async Task<ActionResult<FaqDto>> CreateFaq([FromBody] CreateFaqRequest request)
        {
            var adminId = GetCurrentAdminId();
            var faq = await _faqService.CreateFaqAsync(request, adminId);
            return CreatedAtAction(nameof(GetFaq), new { id = faq.FaqId }, faq);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "super_admin,content_admin")]
        public async Task<ActionResult<FaqDto>> UpdateFaq(long id, [FromBody] UpdateFaqRequest request)
        {
            var adminId = GetCurrentAdminId();
            var faq = await _faqService.UpdateFaqAsync(id, request, adminId);
            if (faq == null)
            {
                return NotFound();
            }

            return Ok(faq);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "super_admin")]
        public async Task<ActionResult> DeleteFaq(long id)
        {
            var result = await _faqService.DeleteFaqAsync(id);
            if (!result)
            {
                return NotFound();
            }

            return NoContent();
        }

        private long GetCurrentAdminId()
        {
            var userIdClaim = User.FindFirst("sub")?.Value;
            return long.Parse(userIdClaim ?? "0");
        }
    }
}

