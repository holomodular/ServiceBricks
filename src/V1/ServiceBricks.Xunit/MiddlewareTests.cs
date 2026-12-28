using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace ServiceBricks.Xunit
{
    [Collection(Constants.SERVICEBRICKS_COLLECTION_NAME)]
    public partial class MiddlewareTests
    {
        public virtual ISystemManager SystemManager { get; set; }

        public MiddlewareTests()
        {
            SystemManager = ServiceBricksSystemManager.GetSystemManager(typeof(ServiceBricksStartup));
        }

#pragma warning disable xUnit1013 // Public method should be marked as test
        public virtual async Task StartTestAsync()
#pragma warning restore xUnit1013 // Public method should be marked as test
        {
            // Start ServiceBricks Async
            if (SystemManager == null || SystemManager.ServiceProvider == null)
                throw new ArgumentNullException(nameof(SystemManager));
            await SystemManager.StartServiceBricksAsync(TestContext.Current.CancellationToken);
        }

#pragma warning disable xUnit1013 // Public method should be marked as test
        public virtual async Task StopTestAsync()
#pragma warning restore xUnit1013 // Public method should be marked as test
        {
        }

        public class TestHttpContextAccessor : IHttpContextAccessor
        {
            public TestHttpContextAccessor()
            {
                HttpContext = new DefaultHttpContext();
            }

            public HttpContext HttpContext { get; set; }
        }

        [Fact]
        public virtual async Task PropogateExceptionTest()
        {
            // Always call to start testing
            await StartTestAsync();

            var testHttpContextAccessor = new TestHttpContextAccessor();
            testHttpContextAccessor.HttpContext.Request.Path = "/api/test";
            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var mapper = SystemManager.ServiceProvider.GetRequiredService<IMapper>();
            var options = new OptionsWrapper<ApiOptions>(new ApiOptions() { });

            Exception exception = null;
            try
            {
                PropogateExceptionResponseMiddleware middleware = new PropogateExceptionResponseMiddleware(
                                    (context) =>
                                   {
                                       throw new Exception("Test Exception");
                                   },
                                 loggerFactory,
                                 mapper,
                                 options);

                await middleware.InvokeAsync(testHttpContextAccessor.HttpContext);
            }
            catch (Exception ex)
            {
                exception = ex;
            }

            Assert.True(exception != null);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task PropogateExceptionTestReturnResponse()
        {
            // Always call to start testing
            await StartTestAsync();

            var testHttpContextAccessor = new TestHttpContextAccessor();
            testHttpContextAccessor.HttpContext.Request.Path = "/api/test";
            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var mapper = SystemManager.ServiceProvider.GetRequiredService<IMapper>();
            var options = new OptionsWrapper<ApiOptions>(new ApiOptions() { ReturnResponseObject = true });

            Exception exception = null;
            try
            {
                PropogateExceptionResponseMiddleware middleware = new PropogateExceptionResponseMiddleware(
                                    (context) =>
                                    {
                                        throw new Exception("Test Exception");
                                    },
                                 loggerFactory,
                                 mapper,
                                 options);

                await middleware.InvokeAsync(testHttpContextAccessor.HttpContext);
            }
            catch (Exception ex)
            {
                exception = ex;
            }

            Assert.True(exception != null);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task TrapExceptionTest()
        {
            // Always call to start testing
            await StartTestAsync();

            var testHttpContextAccessor = new TestHttpContextAccessor();
            testHttpContextAccessor.HttpContext.Request.Path = "/api/test";
            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var mapper = SystemManager.ServiceProvider.GetRequiredService<IMapper>();
            var options = new OptionsWrapper<ApiOptions>(new ApiOptions() { });

            Exception exception = null;
            try
            {
                TrapExceptionResponseMiddleware middleware = new TrapExceptionResponseMiddleware(
                                   (context) =>
                                   {
                                       throw new Exception("Test Exception");
                                   },
                                 loggerFactory,
                                 mapper,
                                 options);

                await middleware.InvokeAsync(testHttpContextAccessor.HttpContext);
            }
            catch (Exception ex)
            {
                exception = ex;
            }

            Assert.True(exception == null);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task TrapExceptionTestReturnResponse()
        {
            // Always call to start testing
            await StartTestAsync();

            var testHttpContextAccessor = new TestHttpContextAccessor();
            testHttpContextAccessor.HttpContext.Request.Path = "/api/test";
            var loggerFactory = SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>();
            var mapper = SystemManager.ServiceProvider.GetRequiredService<IMapper>();
            var options = new OptionsWrapper<ApiOptions>(new ApiOptions() { ReturnResponseObject = true });

            Exception exception = null;
            try
            {
                TrapExceptionResponseMiddleware middleware = new TrapExceptionResponseMiddleware(
                                   (context) =>
                                   {
                                       throw new Exception("Test Exception");
                                   },
                                 loggerFactory,
                                 mapper,
                                 options);

                await middleware.InvokeAsync(testHttpContextAccessor.HttpContext);
            }
            catch (Exception ex)
            {
                exception = ex;
            }

            Assert.True(exception == null);

            // Always call to stop testing
            await StopTestAsync();
        }
    }
}