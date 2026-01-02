using Microsoft.Extensions.Caching.Distributed;

namespace SymBiosBroadbandAPI2.OTPService
{
    public class OtpService
    {
        private readonly IDistributedCache _cache;

        public OtpService(IDistributedCache cache)
        {
            this._cache = cache;
        }

        public void StoreOtp(string userId,string Otp)
        {
            _cache.SetString(userId, Otp, new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(3)
            });
        }

        public string RetrieveOtp(string userId)
        {
            return _cache.GetString(userId);
        }

        public void RemoveOtp(string userId)
        {
            _cache.Remove(userId);
        }

    }
}
