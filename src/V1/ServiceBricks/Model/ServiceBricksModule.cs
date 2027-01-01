using System.Reflection;

namespace ServiceBricks
{
    /// <summary>
    /// The module definition for the Service Bricks module.
    /// </summary>
    public partial class ServiceBricksModule : ServiceBricks.Module
    {
        /// <summary>
        /// Static instance
        /// </summary>
        public static ServiceBricksModule Instance = new ServiceBricksModule();

        /// <summary>
        /// Constructor.
        /// </summary>
        public ServiceBricksModule()
        {
        }

        /// <summary>
        /// Flag to denote if the module has been completed.
        /// </summary>
        public virtual bool Completed { get; set; }

        /// <summary>
        /// Flag to denote if the module has been syncronously started.
        /// </summary>
        public virtual bool SyncStarted { get; set; }

    }
}