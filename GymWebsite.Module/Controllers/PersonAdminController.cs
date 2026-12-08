using System.Threading.Tasks;
using GymWebsite.Module.Permissions;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OrchardCore.Admin;

namespace GymWebsite.Module.Controllers;

[Admin]
public class PersonAdminController : Controller
{
    private readonly IAuthorizationService _authorizationService;

    public PersonAdminController(IAuthorizationService authorizationService)
    {
        _authorizationService = authorizationService;
    }

    [HttpGet]
    [Route("Admin/GymWebsite/Persons")]
    public async Task<IActionResult> Index()
    {
        // 35. & 36. videó: Jogosultság ellenőrzése a bejelentkezett felhasználón
        if (!await _authorizationService.AuthorizeAsync(User, PersonPagePermissions.ManagePersonPages))
        {
            return Forbid();
        }

        // Ha van joga, átirányítjuk a személyek / edzők tartalomlistájára az adminban
        return Redirect("~/Admin/Contents/ContentItems?contentType=PersonPage");
    }
}