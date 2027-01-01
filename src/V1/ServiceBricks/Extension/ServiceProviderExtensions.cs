using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ServiceBricks
{
    public static class ServiceProviderExtensions
    {


        /// <summary>
        /// Start ServiceBricks
        /// </summary>
        /// <param name="applicationBuilder"></param>
        /// <returns></returns>
        public static async Task StartServiceBricksAsync(this IServiceProvider servicepProvider, CancellationToken cancellationToken = default)
        {
            // Wait until the system has been syncronously started
            while (!ServiceBricksModule.Instance.SyncStarted)
                await Task.Delay(10);

            // Get all modules registered
            var moduleKeys = ModuleRegistry.Instance.GetKeys();

            // Get all business rules
            var businessRuleKeys = BusinessRuleRegistry.Instance.GetKeys();

            // Create service scope
            using (var serviceScope = servicepProvider.GetRequiredService<IServiceScopeFactory>().CreateScope())
            {
                var loggerFactory = serviceScope.ServiceProvider.GetRequiredService<ILoggerFactory>();
                var logger = loggerFactory.CreateLogger(nameof(StartServiceBricksAsync));
                var moduleStartEventTypes = businessRuleKeys.Where(x =>
                x.IsConstructedGenericType &&
                x.GetGenericTypeDefinition() == typeof(ModuleStartAsyncEvent<>))
                    .ToList();

                // Order the modules by start priority
                moduleKeys = moduleKeys.OrderBy(x => x.StartPriority).ToList();
                var businessRuleService = serviceScope.ServiceProvider.GetRequiredService<IBusinessRuleService>();

                // AI: Fire ModuleStartAsyncEvent for each module
                foreach (var module in moduleKeys)
                {
                    // Find all registered business rules for this type
                    var moduleType = module.GetType();
                    var moduleStartEventType = moduleStartEventTypes.Where(x => x.GenericTypeArguments.Contains(moduleType)).FirstOrDefault();
                    if (moduleStartEventType != null)
                    {
                        try
                        {
                            // Create the event
                            var moduleStartAsyncEvent = (ModuleStartAsyncEvent)Activator.CreateInstance(moduleStartEventType);
                            moduleStartAsyncEvent.DomainObject = module;
                            moduleStartAsyncEvent.ServiceProvider = servicepProvider;

                            // Execute event                            
                            var respStartAsync = await businessRuleService.ExecuteEventAsync(moduleStartAsyncEvent, cancellationToken);
                            if (respStartAsync.Error)
                                logger.LogError(respStartAsync.GetMessage(Environment.NewLine));
                        }
                        catch (Exception ex)
                        {
                            logger.LogError(ex, ex.Message);
                        }
                    }
                }
            }

            // Set the system as started
            ServiceBricksModule.Instance.Started = true;
        }
    }
}
