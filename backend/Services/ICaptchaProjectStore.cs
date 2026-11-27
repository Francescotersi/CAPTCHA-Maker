using backend.Models;

namespace backend.Services
{
    public interface ICaptchaProjectStore
    {
        IReadOnlyCollection<CaptchaProject> GetAll();
        CaptchaProject? GetBySiteKey(string siteKey);
        CaptchaProject? GetBySecretKey(string secretKey);
        CaptchaProject Create(CaptchaProject project);
    }
}