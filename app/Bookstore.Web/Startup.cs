using Microsoft.AspNetCore.Owin;
using Microsoft.AspNetCore.Builder;


namespace Bookstore.Web
{
    public class Startup
    {
        public void Configure(IApplicationBuilder app)
        {
            // LoggingSetup.ConfigureLogging() removed – the type/class is not defined in the project            ConfigurationSetup.ConfigureConfiguration();

            // DependencyInjectionSetup.ConfigureDependencyInjection(app);

            // AuthenticationConfig.ConfigureAuthentication(app);
        }
    }
}
