using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Records;
using YesSql;

namespace GymWebsite.Module.Controllers;

public class TrainersController : Controller
{
    private readonly YesSql.ISession _session;

    public TrainersController(YesSql.ISession session)
    {
        _session = session;
    }

    [HttpGet("/edzoink")]
    public async Task<IActionResult> Index()
    {
        var trainers = await _session
            .Query<ContentItem, ContentItemIndex>(x => x.ContentType == "PersonPage" && x.Published)
            .ListAsync();

        return View(trainers.OrderBy(t => t.DisplayText).ToList());
    }
}