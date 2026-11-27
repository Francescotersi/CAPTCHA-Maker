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

        public CaptchaController(ICaptchaChallengeService captchaService)
        {
            _captchaService = captchaService;
        }

        [HttpGet("challenge")]
        public ActionResult<ChallengeResponse> GetChallenge()
        {
            var challenge = _captchaService.CreateTextChallenge();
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