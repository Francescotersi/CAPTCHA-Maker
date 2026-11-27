

namespace backend.Models
{
    public class ChallengeCacheEntry
    {
        public string? ExpectedAnswer { get; set; }
    }

    public class ChallengeResponse
    {
        public string? ChallengeId { get; set; }
        public string? SvgBase64 { get; set; }
        public int ExpiresInSeconds { get; set; }
    }

    public class VerifyChallengeRequest
    {
        public string? ChallengeId { get; set; }
        public string? Answer { get; set; }
    }
}