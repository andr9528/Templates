using Microsoft.Extensions.DependencyInjection;
using Template.Abstraction.Interfaces.Persistence;
using Template.Abstraction.Interfaces.Startup;

namespace Template.Startup.Modules
{
    public class EntityQueryServiceStartupModule<TQuery, TEntity, TSearchable> : IServiceStartupModule
        where TQuery : class, IEntityQueryService<TEntity, TSearchable>
        where TEntity : class, IEntity
        where TSearchable : class, ISearchable
    {
        /// <inheritdoc />
        public void ConfigureServices(IServiceCollection services)
        {
            services.AddScoped<IEntityQueryService<TEntity, TSearchable>, TQuery>();
        }
    }
}