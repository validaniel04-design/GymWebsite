using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using OrchardCore.Modules;

namespace GymWebsite.Module.Controllers;

public class CacheController : Controller
{
    private const string CacheKey = "WalleyGym_DemoCacheKey";

    private readonly IMemoryCache _memoryCache;
    private readonly ILocalClock _localClock;

    public CacheController(IMemoryCache memoryCache, ILocalClock localClock)
    {
        _memoryCache = memoryCache;
        _localClock = localClock;
    }

    // 39. videó: Gyorsítótár olvasása (3 másodperces lejárattal)
    [HttpGet("read-cache")]
    public async Task<string> ReadCache()
    {
        if (!_memoryCache.TryGetValue(CacheKey, out DateTimeOffset localTime))
        {
            localTime = await _localClock.GetLocalNowAsync();

            // 3 másodperces lejárati idő beállítása a tananyag szerint
            _memoryCache.Set(CacheKey, localTime, TimeSpan.FromSeconds(3));

            return $"[ÚJ ÉRTÉK GENERÁLVA ÉS CACHELVE (3 mp lejárat)]: {localTime:yyyy-MM-dd HH:mm:ss.fff}";
        }

        return $"[GYORSÍTÓTÁRBÓL OLVASVA]: {localTime:yyyy-MM-dd HH:mm:ss.fff}";
    }

    // 39. videó: Gyorsítótár azonnali érvénytelenítése
    [HttpGet("invalidate-cache")]
    public IActionResult InvalidateCache()
    {
        _memoryCache.Remove(CacheKey);
        return Content("A gyorsítótár bejegyzés sikeresen törölve (_memoryCache.Remove).");
    }
}