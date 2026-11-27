using backend.Models;
using backend.Services;
using Microsoft.AspNetCore.Mvc;

namespace backend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CaptchaController : ControllerBase
    {
        private readonly ICaptchaChallengeService _captchaService;
        private readonly ICaptchaProjectStore _projectStore;

        public CaptchaController(
            ICaptchaChallengeService captchaService,
            ICaptchaProjectStore projectStore)
        {
            _captchaService = captchaService;
            _projectStore = projectStore;
        }

        [HttpGet("challenge")]
        public ActionResult<ChallengeResponse> GetChallenge([FromQuery] string? siteKey)
        {
            var key = string.IsNullOrWhiteSpace(siteKey) ? "pk_demo_123" : siteKey.Trim();
            var project = _projectStore.GetBySiteKey(key);

            if (project is null)
            {
                return NotFound(new { message = "SiteKey non trovata." });
            }

            var challenge = _captchaService.CreateTextChallenge(project);
            return Ok(challenge);
        }

        [HttpPost("verify")]
        public IActionResult Verify([FromBody] VerifyChallengeRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ChallengeId) || string.IsNullOrWhiteSpace(request.Answer))
            {
                return BadRequest(new { success = false, message = "ChallengeId e Answer sono obbligatori." });
            }

            var isValid = _captchaService.VerifyChallenge(request.ChallengeId, request.Answer);
            return Ok(new { success = isValid });
        }

        
    }
}