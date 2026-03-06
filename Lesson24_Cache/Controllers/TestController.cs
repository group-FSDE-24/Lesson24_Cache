using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.Extensions.Caching.Memory;

namespace Lesson24_Cache.Controllers;

[Route("api/[controller]")]
[ApiController]
public class TestController : ControllerBase
{
    // Output Cache

    [HttpGet]
    [OutputCache(Duration = 10)]
    public async Task<IActionResult> Test()
    {
        await Task.Delay(5000);

        return Ok("Salamlaaaar");
    }

    private readonly IMemoryCache _memoryCache;

    public TestController(IMemoryCache memoryCache)
    {
        _memoryCache = memoryCache;
    }


    // InMemoryCache

    [HttpGet("[action]")]
    public async Task<IActionResult> TestWithMemoryCache()
    {
        if (_memoryCache.TryGetValue("aydin", out string dataCahce))
            return Ok(dataCahce);

        await Task.Delay(5000);

        var data = "Salamlar";

        _memoryCache.Set("aydin", data, new MemoryCacheEntryOptions()
        {
            SlidingExpiration = TimeSpan.FromSeconds(10),
            Priority = CacheItemPriority.High
        });
    
        return Ok(data);
    }
}
