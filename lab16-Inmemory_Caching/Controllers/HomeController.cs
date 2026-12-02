using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace lab16_Inmemory_Caching.Controllers
{
    public class HomeController : Controller
    {
        private readonly IMemoryCache _cache;

        public HomeController(IMemoryCache cache)
        {
            _cache = cache;
        }

        public IActionResult Index()
        {
            string cacheKey = "CurrentTime";

            if (!_cache.TryGetValue(cacheKey, out string? currentTime))
            {
                // Data is not available in cache
                currentTime = DateTime.Now.ToString("HH:mm:ss");

                // Cache options
                var cacheOptions = new MemoryCacheEntryOptions()
                    .SetAbsoluteExpiration(TimeSpan.FromSeconds(30));

                // Store data in cache
                _cache.Set(cacheKey, currentTime, cacheOptions);

                ViewBag.Message = "Data generated and stored in cache.";
            }
            else
            {
                ViewBag.Message = "Data retrieved from cache.";
            }

            ViewBag.CurrentTime = currentTime;

            return View();
        }
    }
}