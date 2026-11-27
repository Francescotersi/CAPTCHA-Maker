using System.Security.Cryptography;
using System.Text;
using backend.Models;
using Microsoft.Extensions.Caching.Memory;

namespace backend.Services
{
    public class CaptchaChallengeService : ICaptchaChallengeService
    {
        private readonly IMemoryCache _cache;
        private const string Alphabet = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        private const int ExpirationSeconds = 120;

        public CaptchaChallengeService(IMemoryCache cache)
        {
            _cache = cache;
        }

        public ChallengeResponse CreateTextChallenge(CaptchaProject project)
        {
            int length = project.Length > 0 ? project.Length : 5;
            int noiseLines = project.NoiseLines >= 0 ? project.NoiseLines : 6;
            string bgColor = string.IsNullOrWhiteSpace(project.BackGroundColor) ? "#f4f6f8" : project.BackGroundColor;
            string textColor = string.IsNullOrWhiteSpace(project.TextColor) ? "#1f2933" : project.TextColor;
            string noiseColor = string.IsNullOrWhiteSpace(project.NoiseColor) ? "#9aa5b1" : project.NoiseColor;

            return CreateTextChallengeInternal(length, noiseLines, bgColor, textColor, noiseColor);
        }

        public ChallengeResponse CreateTextChallenge(int length = 5, int noiseLines = 6, string? CaptchaProject = null)
        {
            return CreateTextChallengeInternal(length, noiseLines, "#f4f6f8", "#1f2933", "#9aa5b1");
        }

        private ChallengeResponse CreateTextChallengeInternal(int length, int noiseLines, string bgColor, string textColor, string noiseColor)
        {
            var chars = new char[length];
            for (int i = 0; i < length; i++)
            {
                chars[i] = Alphabet[RandomNumberGenerator.GetInt32(Alphabet.Length)];
            }
            var code = new string(chars);
            var challengeId = Guid.NewGuid().ToString("N");
            var cacheKey = GetCacheKey(challengeId);
            _cache.Set(
                cacheKey,
                new ChallengeCacheEntry { ExpectedAnswer = code },
                TimeSpan.FromSeconds(ExpirationSeconds)
            );

            var svg = BuildSvg(code, noiseLines, bgColor, textColor, noiseColor);
            var svgBase64 = Convert.ToBase64String(Encoding.UTF8.GetBytes(svg));

            return new ChallengeResponse
            {
                ChallengeId = challengeId,
                SvgBase64 = svgBase64,
                ExpiresInSeconds = ExpirationSeconds
            };
        }

        public bool VerifyChallenge(string challengeId, string answer)
        {
            if (string.IsNullOrWhiteSpace(challengeId) || string.IsNullOrWhiteSpace(answer))
                return false;
            
            var cacheKey = GetCacheKey(challengeId);
            if (!_cache.TryGetValue(cacheKey, out ChallengeCacheEntry? entry) || entry is null)
            {
                return false;
            }

            _cache.Remove(cacheKey);

            var verificationToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));

            _cache.Set(
                cacheKey,
                new ChallengeCacheEntry { ExpectedAnswer = verificationToken },
                TimeSpan.FromMinutes(5)
            );

            return string.Equals(
                entry.ExpectedAnswer,
                answer.Trim(),
                StringComparison.OrdinalIgnoreCase
            );
        }

        private static string GetCacheKey(string challengId) => $"captcha_challenge_{challengId}";

        private string BuildSvg(string code, int noiseLines, string bgColor, string textColor, string noiseColor)
        {
            const int width = 220;
            const int height = 70;
            var sb = new StringBuilder();
            sb.Append($"""<svg xmlns="http://www.w3.org/2000/svg" width="{width}" height="{height}" viewBox="0 0 {width} {height}">""");
            sb.Append($"""<rect width="100%" height="100%" fill="{bgColor}" rx="6" />""");

            for (int i = 0; i < noiseLines; i++)
            {
                int x1 = RandomNumberGenerator.GetInt32(0, width);
                int y1 = RandomNumberGenerator.GetInt32(0, height);
                int x2 = RandomNumberGenerator.GetInt32(0, width);
                int y2 = RandomNumberGenerator.GetInt32(0, height);
                sb.Append($"""<line x1="{x1}" y1="{y1}" x2="{x2}" y2="{y2}" stroke="{noiseColor}" stroke-width="1.5" opacity="0.6" />""");
            }
            int step = (width - 30) / code.Length;
            for (int i = 0; i < code.Length; i++)
            {
                int x = 20 + i * step + RandomNumberGenerator.GetInt32(-4, 5);
                int y = 44 + RandomNumberGenerator.GetInt32(-6, 7);
                int angle = RandomNumberGenerator.GetInt32(-22, 23);

                sb.Append($"""<text x="{x}" y="{y}" font-family="monospace" font-size="30" font-weight="bold" fill="{textColor}" transform="rotate({angle} {x} {y})">{code[i]}</text>""");
            }
            sb.Append("</svg>");
            return sb.ToString();
        }

        public SiteVerifyResponse VerifySiteToken(string secretKey, string verificationToken) {
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                return new SiteVerifyResponse { success = false, Error = "Invalid secret key" };
            }
            var token = _cache.Get(verificationToken);
            if (token == null)
            {
                return new SiteVerifyResponse { success = false, Error = "Project does not exists" };
            }
            _cache.Remove(verificationToken);
            if (token == _cache.Get(secretKey))
            {
                return new SiteVerifyResponse { success = false, Error = "SiteKeys doesn't match" };
            }
            return new SiteVerifyResponse
            {
                success = true,
                ProjectName = token.ToString()
            };
        }
    }
}
