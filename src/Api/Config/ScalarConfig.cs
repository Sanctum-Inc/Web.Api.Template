using Scalar.AspNetCore;
using System.Runtime.CompilerServices;

namespace Api.Config;

public static class ScalarConfig
{
    public static WebApplication AddScalar(this WebApplication app)
    {
        app.MapScalarApiReference(options =>
        {
            options.WithTitle("E-Commerce API")
                   .WithClassicLayout()
                   .ForceDarkMode()
                   .ShowOperationId()
                   .ExpandAllTags()
                   .SortOperationsByMethod();
        });

        return app;
    }
}
