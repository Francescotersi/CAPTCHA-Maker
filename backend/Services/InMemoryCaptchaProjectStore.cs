using System.Collections.Concurrent;
using System.Security.Cryptography;
using backend.Models;

namespace backend.Services
{
    public class InMemoryCaptchaProjectStore : ICaptchaProjectStore
    {
        private readonly ConcurrentDictionary<string, CaptchaProject> _projectsBySiteKey = new(StringComparer.Ordinal);
        private int _nextId = 1;

        public InMemoryCaptchaProjectStore()
        {
            var demoProject = new CaptchaProject
            {
                Id = _nextId++,
                name = "Demo Project",
                SiteKey = "pk_demo_123",
                SecretKey = "sk_demo_secret_123",
                Length = 5,
                NoiseLines = 6,
                BackGroundColor = "#f4f6f8",
                TextColor = "#1f2933",
                NoiseColor = "#9aa5b1"
            };

            _projectsBySiteKey[demoProject.SiteKey] = demoProject;
        }

        public IReadOnlyCollection<CaptchaProject> GetAll() => _projectsBySiteKey.Values.ToList();

        public CaptchaProject? GetBySiteKey(string siteKey)
        {
            if (string.IsNullOrWhiteSpace(siteKey))
                return null;

            return _projectsBySiteKey.TryGetValue(siteKey.Trim(), out var project) ? project : null;
        }

        public CaptchaProject? GetBySecretKey(string secretKey)
        {
            if (string.IsNullOrWhiteSpace(secretKey))
                return null;

            return _projectsBySiteKey.Values.FirstOrDefault(p =>
                string.Equals(p.SecretKey, secretKey.Trim(), StringComparison.Ordinal));
        }

        public CaptchaProject Create(CaptchaProject project)
        {
            project.Id = Interlocked.Increment(ref _nextId);
            project.SiteKey = string.IsNullOrWhiteSpace(project.SiteKey)
                ? $"pk_{Convert.ToHexString(RandomNumberGenerator.GetBytes(12)).ToLowerInvariant()}"
                : project.SiteKey;
            project.SecretKey = string.IsNullOrWhiteSpace(project.SecretKey)
                ? $"sk_{Convert.ToHexString(RandomNumberGenerator.GetBytes(16)).ToLowerInvariant()}"
                : project.SecretKey;

            _projectsBySiteKey[project.SiteKey] = project;
            return project;
        }
    }
}
