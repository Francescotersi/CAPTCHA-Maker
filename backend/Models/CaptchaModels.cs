

using System.Runtime.CompilerServices;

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
        public string? SiteKey { get; set; }
    }

    public class CaptchaProject
    {
        public int Id { get; set; }
        public string? name { get; set; }
        public string? SiteKey { get; set; }
        public string? SecretKey { get; set; }
        public int Length { get; set; }
        public int NoiseLines { get; set; }
        public string? BackGroundColor { get; set; }
        public string? TextColor { get; set; }
        public string? NoiseColor { get; set; }
    }

    public class VerifyChallengeResponse
    {
        public bool Success { get; set; }
        public string? VerificationToken { get; set; }
        public int ExpiresInSeconds { get; set; }
    }

    public class SiteVerifyRequest
    {
        public string? SecretKey { get; set; }
        public string? VerificationToken { get; set; }
    }

    public class SiteVerifyResponse 
    {
        public bool success { get; set; }
        public string? ProjectName { get; set; }
        public string? Error { get; set; }
    }
}