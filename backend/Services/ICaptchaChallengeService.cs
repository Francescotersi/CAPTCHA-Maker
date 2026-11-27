using backend.Models;

namespace backend.Services
{
    public interface ICaptchaChallengeService
    {
        ChallengeResponse CreateTextChallenge(int length = 5, int noiseLines = 6);
        bool VerifyChallenge(string challengeId, string answer);
    }
}