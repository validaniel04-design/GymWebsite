using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc.Localization;
using OrchardCore.DisplayManagement.Notify;
using OrchardCore.Users;
using OrchardCore.Users.Events;

namespace GymWebsite.Module.Events;

public class LoginGreeting : LoginFormEventBase
{
    private readonly INotifier _notifier;
    private readonly IHtmlLocalizer<LoginGreeting> _htmlLocalizer;

    public LoginGreeting(INotifier notifier, IHtmlLocalizer<LoginGreeting> htmlLocalizer)
    {
        _notifier = notifier;
        _htmlLocalizer = htmlLocalizer;
    }

    public override async Task LoggedInAsync(IUser user)
    {
        await _notifier.SuccessAsync(_htmlLocalizer["Üdv újra a Váli Gym rendszerében, {0}! Sikeres bejelentkezés.", user.UserName]);
    }

    public override Task LoggingInAsync(string userName, Action<string, string> reportError) => Task.CompletedTask;

    public override Task LoggingInFailedAsync(string userName) => Task.CompletedTask;
}