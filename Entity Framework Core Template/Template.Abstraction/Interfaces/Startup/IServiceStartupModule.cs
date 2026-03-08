using Microsoft.Extensions.DependencyInjection;

namespace Template.Abstraction.Interfaces.Startup
{
    public interface IServiceStartupModule
    {
        void ConfigureServices(IServiceCollection services);
    }
}