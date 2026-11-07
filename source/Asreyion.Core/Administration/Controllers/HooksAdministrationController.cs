using Asreyion.Core.Administration.Models;
using Asreyion.Core.Hooks.Extensions;
using Microsoft.AspNetCore.Mvc;

namespace Asreyion.Core.Administration.Controllers;

/// <summary>
/// Creates the dashboard with hook metadata and a scope factory.
/// </summary>
/// <param name="registeredHooks">Hook registrations discovered by the host.</param>
/// <param name="scopeFactory">Creates scopes for reading hook descriptors.</param>
[Area("Administration")]
public class HooksAdministrationController(IEnumerable<RegisteredHook> registeredHooks, IServiceScopeFactory scopeFactory) : Controller
{
    /// <summary>
    /// Hook registrations discovered by the host.
    /// </summary>
    private readonly IEnumerable<RegisteredHook> registeredHooks = registeredHooks;
    /// <summary>
    /// Creates scopes for reading hook descriptors.
    /// </summary>
    private readonly IServiceScopeFactory scopeFactory = scopeFactory;

    /// <summary>
    /// Displays registered hooks and the contracts they provide.
    /// </summary>
    /// <returns>The hook status view.</returns>
    [Route("administration/system/hooks")]
    public IActionResult Hooks()
    {
        // Create a new scope and resolve the hooks.
        using IServiceScope scope = this.scopeFactory.CreateScope();
        List<HookStatusViewModel> hooks = [];

        // Iterate over and process the hooks.
        foreach (IGrouping<Type, RegisteredHook> registration in this.registeredHooks
                     .GroupBy(hook => hook.ImplementationType)
                     .OrderBy(group => group.Key.FullName))
        {
            // Create the hook view model.
            hooks.Add(new HookStatusViewModel(
                registration.Key.FullName ?? registration.Key.Name,
                HookAttributeExtensions.GetHookName(registration.Key) ?? registration.Key.Name,
                HookAttributeExtensions.GetHookDescription(registration.Key),
                HookAttributeExtensions.GetHookDependencies(registration.Key),
                [.. registration.SelectMany(hook => hook.ServiceTypes)
                    .Select(type => type.Name)
                    .Distinct()
                    .OrderBy(name => name)]));
        }

        // Return the models.
        return this.View(hooks);
    }
}