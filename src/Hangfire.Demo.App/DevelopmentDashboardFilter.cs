using Hangfire.Dashboard;
using Microsoft.Extensions.Hosting;

namespace Hangfire.Demo.App;

public sealed class DevelopmentDashboardFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var http = context.GetHttpContext();
        var environment = http.RequestServices.GetService<IHostEnvironment>();
        return environment?.IsDevelopment() == true;
    }
}
