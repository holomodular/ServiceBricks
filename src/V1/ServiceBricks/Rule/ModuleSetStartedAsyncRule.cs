namespace ServiceBricks
{
    /// <summary>
    /// This rule sets a module as started
    /// </summary>
    /// <typeparam name="TModule"></typeparam>
    public sealed class ModuleSetStartedAsyncRule<TModule> : BusinessRule
        where TModule : IModule
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public ModuleSetStartedAsyncRule()
        {
            Priority = PRIORITY_AFTER_LOW;
        }

        /// <summary>
        /// Register the rule
        /// </summary>
        public static void Register(IBusinessRuleRegistry registry)
        {
            registry.Register(
                typeof(ModuleStartAsyncEvent<TModule>),
                typeof(ModuleSetStartedAsyncRule<TModule>));
        }

        /// <summary>
        /// UnRegister the rule.
        /// </summary>
        public static void UnRegister(IBusinessRuleRegistry registry)
        {
            registry.UnRegister(
                typeof(ModuleStartAsyncEvent<TModule>),
                typeof(ModuleSetStartedAsyncRule<TModule>));
        }

        /// <summary>
        /// Execute the business rule.
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override IResponse ExecuteRule(IBusinessRuleContext context)
        {
            var response = new Response();

            // AI: Make sure the context object is the correct type
            if (context == null || context.Object == null)
            {
                response.AddMessage(ResponseMessage.CreateError(LocalizationResource.PARAMETER_MISSING, "context"));
                return response;
            }
            var e = context.Object as ModuleStartAsyncEvent<TModule>;
            if (e == null || e.DomainObject == null)
            {
                response.AddMessage(ResponseMessage.CreateError(LocalizationResource.PARAMETER_MISSING, "context"));
                return response;
            }

            // AI: Perform logic
            e.DomainObject.Started = true;

            return response;
        }
    }
}