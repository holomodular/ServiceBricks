using ServiceQuery;

namespace ServiceBricks
{
    /// <summary>
    /// This is a background task that to start ServiceBricks for async providers
    /// </summary>
    public static partial class StartServiceBricksAsyncTask
    {
        /// <summary>
        /// Queue the work to the background task queue.
        /// </summary>
        /// <param name="backgroundTaskQueue"></param>
        public static void QueueWork(this ITaskQueue backgroundTaskQueue)
        {
            backgroundTaskQueue.Queue(new Detail());
        }

        /// <summary>
        /// The detail class provides any additional information needed to perform the work.
        /// In this case, no additional information is needed.
        /// </summary>
        public class Detail : ITaskDetail<Detail, Worker>
        {
        }

        /// <summary>
        /// The worker class performs the work detail. It should also be registered as a scoped service
        /// </summary>
        public class Worker : ITaskWork<Detail, Worker>
        {
            private readonly IServiceProvider _servicepProvider;

            /// <summary>
            /// Constructor
            /// </summary>
            /// <param name="servicepProvider"></param>
            public Worker(IServiceProvider servicepProvider)
            {
                _servicepProvider = servicepProvider;
            }

            /// <summary>
            /// Perform the work detail.
            /// </summary>
            /// <param name="detail"></param>
            /// <param name="cancellationToken"></param>
            /// <returns></returns>
            public async Task DoWork(Detail detail, CancellationToken cancellationToken)
            {
                await _servicepProvider.StartServiceBricksAsync(cancellationToken);
            }
        }
    }
}