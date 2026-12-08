using System;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GymWebsite.Module.Indexes;
using GymWebsite.Module.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Localization;
using Microsoft.Extensions.Logging;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Records;
using OrchardCore.DisplayManagement.Notify;
using OrchardCore.Media;
using OrchardCore.Modules;
using YesSql;

namespace GymWebsite.Module.Controllers;

public class TestServicesController : Controller
{
    private readonly INotifier _notifier;
    private readonly IHtmlLocalizer<TestServicesController> _htmlLocalizer;
    private readonly ILogger<TestServicesController> _logger;
    private readonly IMediaFileStore _mediaFileStore;
    private readonly ISession _session;
    private readonly IClock _clock;

    public TestServicesController(
        INotifier notifier,
        IHtmlLocalizer<TestServicesController> htmlLocalizer,
        ILogger<TestServicesController> logger,
        IMediaFileStore mediaFileStore,
        ISession session,
        IClock clock)
    {
        _notifier = notifier;
        _htmlLocalizer = htmlLocalizer;
        _logger = logger;
        _mediaFileStore = mediaFileStore;
        _session = session;
        _clock = clock;
    }

    [HttpGet("test-services")]
    public async Task<IActionResult> Index()
    {
        _logger.LogInformation("A TestServicesController lefutott.");
        await _notifier.SuccessAsync(_htmlLocalizer["Sikeres teszt! A szolgáltatások működnek."]);

        var content = "Walley Gym Halasztelek - Tesztfájl";
        using var stream = new MemoryStream(Encoding.UTF8.GetBytes(content));
        await _mediaFileStore.CreateFileFromStreamAsync("WalleyGym_Demo.txt", stream, overwrite: true);

        return Redirect("~/");
    }

    // 32. videó: YesSql index lekérdezés a 40 év alatti közzétett személyekre
    [HttpGet]
    [Route("PersonList")]
    public async Task<IActionResult> PersonList()
    {
        var thresholdDate = _clock.UtcNow.AddYears(-40);

        var personsUnder40 = await _session
            .Query<ContentItem, PersonPartIndex>(index => index.BirthDate > thresholdDate)
            .With<ContentItemIndex>(c => c.Published)
            .ListAsync();

        var names = string.Join(", ", personsUnder40.Select(c => c.DisplayText));

        await _notifier.InformationAsync(_htmlLocalizer["40 év alatti személyek az adatbázisban: {0}", string.IsNullOrEmpty(names) ? "Nincs találat" : names]);

        return Redirect("~/");
    }
}