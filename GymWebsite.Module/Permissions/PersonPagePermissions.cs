using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using OrchardCore.Security.Permissions;

namespace GymWebsite.Module.Permissions;

public class PersonPagePermissions : IPermissionProvider
{
    public static readonly Permission ManagePersonPages = new(
        nameof(ManagePersonPages),
        "Walley Gym: Személyek és edzők kezelése"
    );

    public Task<IEnumerable<Permission>> GetPermissionsAsync()
    {
        return Task.FromResult(new[] { ManagePersonPages }.AsEnumerable());
    }

    public IEnumerable<PermissionStereotype> GetDefaultStereotypes()
    {
        return new[]
        {
            new PermissionStereotype
            {
                Name = "Administrator",
                Permissions = new[] { ManagePersonPages }
            }
        };
    }
}