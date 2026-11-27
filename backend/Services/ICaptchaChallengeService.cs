using backend.Models;

namespace backend.Services
{
    public interface ICaptchaChallengeService
    {
        ChallengeResponse CreateTextChallenge(int length = 5, int noiseLines = 6, string? captchaProject = null);
        ChallengeResponse CreateTextChallenge(CaptchaProject project);
        bool VerifyChallenge(string challengeId, string answer);
        SiteVerifyResponse VerifySiteToken(string secretKey, string verificationToken);
    }
}