using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ServiceBricks
{
    /// <summary>
    /// This event fires when the module is Started
    /// </summary>
    /// <typeparam name="IModule"></typeparam>
    public abstract partial class ModuleStartAsyncEvent : DomainEvent<IModule>
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public ModuleStartAsyncEvent() : base()
        {
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="module"></param>
        /// <param name="applicationBuilder"></param>
        public ModuleStartAsyncEvent(
            IModule module,
            IServiceProvider serviceProvider) : base()
        {
            DomainObject = module;
            ServiceProvider = serviceProvider;
        }

        /// <summary>
        /// The application builder
        /// </summary>
        public virtual IServiceProvider ServiceProvider { get; set; }
    }

    /// <summary>
    /// This event fires when the module is Started
    /// </summary>
    /// <typeparam name="TModule"></typeparam>
    public partial class ModuleStartAsyncEvent<TModule> : ModuleStartAsyncEvent
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        public ModuleStartAsyncEvent() : base()
        {
        }

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="module"></param>
        /// <param name="serviceProvider"></param>
        public ModuleStartAsyncEvent(
            IModule module,
            IServiceProvider serviceProvider) : base(module, serviceProvider)
        {
        }
    }
}