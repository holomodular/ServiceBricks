using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServiceQuery;

namespace ServiceBricks.Xunit
{
    [Collection(Constants.SERVICEBRICKS_COLLECTION_NAME)]
    public partial class DomainRepositoryTests
    {
        public virtual ISystemManager SystemManager { get; set; }

        public DomainRepositoryTests()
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


        public class ExampleStorageRepository : IStorageRepository<ExampleDomain>
        {
            public bool CreateCalled = false;

            public IResponse Create(ExampleDomain model)
            {
                CreateCalled = true;
                return new Response();
            }

            public bool CreateAsyncCalled = false;

            public Task<IResponse> CreateAsync(ExampleDomain model, CancellationToken cancellationToken = default)
            {
                CreateAsyncCalled = true;
                return Task.FromResult<IResponse>(new Response());
            }

            public bool DeleteCalled = false;

            public IResponse Delete(ExampleDomain model)
            {
                DeleteCalled = true;
                return new Response();
            }

            public bool DeleteAsyncCalled = false;

            public Task<IResponse> DeleteAsync(ExampleDomain model, CancellationToken cancellationToken = default)
            {
                DeleteAsyncCalled = true;
                return Task.FromResult<IResponse>(new Response());
            }

            public bool GetCalled = false;

            public IResponseItem<ExampleDomain> Get(ExampleDomain model)
            {
                GetCalled = true;
                return new ResponseItem<ExampleDomain>(new ExampleDomain());
            }

            public bool GetAsyncCalled = false;

            public Task<IResponseItem<ExampleDomain>> GetAsync(ExampleDomain model, CancellationToken cancellationToken = default)
            {
                GetAsyncCalled = true;
                return Task.FromResult<IResponseItem<ExampleDomain>>(new ResponseItem<ExampleDomain>(new ExampleDomain()));
            }

            public IStorageRepository<ExampleDomain> GetStorageRepository()
            {
                return this;
            }

            public bool QueryCalled = false;

            public IResponseItem<ServiceQueryResponse<ExampleDomain>> ServiceQuery(ServiceQueryRequest request)
            {
                QueryCalled = true;
                return new ResponseItem<ServiceQueryResponse<ExampleDomain>>(new ServiceQueryResponse<ExampleDomain>());
            }

            public bool QueryAsyncCalled = false;

            public Task<IResponseItem<ServiceQueryResponse<ExampleDomain>>> ServiceQueryAsync(ServiceQueryRequest request, CancellationToken cancellationToken = default)
            {
                QueryAsyncCalled = true;
                return Task.FromResult<IResponseItem<ServiceQueryResponse<ExampleDomain>>>(new ResponseItem<ServiceQueryResponse<ExampleDomain>>(new ServiceQueryResponse<ExampleDomain>()));
            }

            public bool UpdateCalled = false;

            public IResponse Update(ExampleDomain model)
            {
                UpdateCalled = true;
                return new Response();
            }

            public bool UpdateAsyncCalled = false;

            public Task<IResponse> UpdateAsync(ExampleDomain model, CancellationToken cancellationToken = default)
            {
                UpdateAsyncCalled = true;
                return Task.FromResult<IResponse>(new Response());
            }
        }

        [Fact]
        public virtual async Task DomainCallStorageSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            var storageRepository = new ExampleStorageRepository();
            var domainRepo = new DomainRepository<ExampleDomain>(
                SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>(),
                businessRuleService,
                storageRepository);
            var domain = new ExampleDomain();

            // Create
            Assert.True(!storageRepository.CreateCalled);
            domainRepo.Create(domain);
            Assert.True(storageRepository.CreateCalled);

            // Update
            Assert.True(!storageRepository.UpdateCalled);
            domainRepo.Update(domain);
            Assert.True(storageRepository.UpdateCalled);

            // Delete
            Assert.True(!storageRepository.DeleteCalled);
            domainRepo.Delete(domain);
            Assert.True(storageRepository.DeleteCalled);

            // Get
            Assert.True(!storageRepository.GetCalled);
            domainRepo.Get(domain);
            Assert.True(storageRepository.GetCalled);

            // Query
            Assert.True(!storageRepository.QueryCalled);
            domainRepo.ServiceQuery(new ServiceQueryRequest());
            Assert.True(storageRepository.QueryCalled);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainCallStorageSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            var storageRepository = new ExampleStorageRepository();
            var domainRepo = new DomainRepository<ExampleDomain>(
                SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>(),
                businessRuleService,
                storageRepository);
            var domain = new ExampleDomain();

            // Create
            Assert.True(!storageRepository.CreateAsyncCalled);
            await domainRepo.CreateAsync(domain, TestContext.Current.CancellationToken);
            Assert.True(storageRepository.CreateAsyncCalled);

            // Update
            Assert.True(!storageRepository.UpdateAsyncCalled);
            await domainRepo.UpdateAsync(domain, TestContext.Current.CancellationToken);
            Assert.True(storageRepository.UpdateAsyncCalled);

            // Delete
            Assert.True(!storageRepository.DeleteAsyncCalled);
            await domainRepo.DeleteAsync(domain, TestContext.Current.CancellationToken);
            Assert.True(storageRepository.DeleteAsyncCalled);

            // Get
            Assert.True(!storageRepository.GetAsyncCalled);
            await domainRepo.GetAsync(domain, TestContext.Current.CancellationToken);
            Assert.True(storageRepository.GetAsyncCalled);

            // Query
            Assert.True(!storageRepository.QueryAsyncCalled);
            await domainRepo.ServiceQueryAsync(new ServiceQueryRequest(), TestContext.Current.CancellationToken);
            Assert.True(storageRepository.QueryAsyncCalled);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainCallEventsSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            var storageRepository = new ExampleStorageRepository();
            var domainRepo = new DomainRepository<ExampleDomain>(
                SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>(),
                businessRuleService,
                storageRepository);
            var domain = new ExampleDomain();

            // Create
            Assert.True(!storageRepository.CreateCalled);
            domainRepo.Create(domain);
            Assert.True(storageRepository.CreateCalled);

            // Update
            Assert.True(!storageRepository.UpdateCalled);
            domainRepo.Update(domain);
            Assert.True(storageRepository.UpdateCalled);

            // Delete
            Assert.True(!storageRepository.DeleteCalled);
            domainRepo.Delete(domain);
            Assert.True(storageRepository.DeleteCalled);

            // Get
            Assert.True(!storageRepository.GetCalled);
            domainRepo.Get(domain);
            Assert.True(storageRepository.GetCalled);

            // Query
            Assert.True(!storageRepository.QueryCalled);
            domainRepo.ServiceQuery(new ServiceQueryRequest());
            Assert.True(storageRepository.QueryCalled);

            // Always call to stop testing
            await StopTestAsync();

        }

        [Fact]
        public virtual async Task DomainCallEventsSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            var storageRepository = new ExampleStorageRepository();
            var domainRepo = new DomainRepository<ExampleDomain>(
                SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>(),
                businessRuleService,
                storageRepository);
            var domain = new ExampleDomain();

            // Create
            Assert.True(!storageRepository.CreateAsyncCalled);
            await domainRepo.CreateAsync(domain, TestContext.Current.CancellationToken);
            Assert.True(storageRepository.CreateAsyncCalled);

            // Update
            Assert.True(!storageRepository.UpdateAsyncCalled);
            await domainRepo.UpdateAsync(domain, TestContext.Current.CancellationToken);
            Assert.True(storageRepository.UpdateAsyncCalled);

            // Delete
            Assert.True(!storageRepository.DeleteAsyncCalled);
            await domainRepo.DeleteAsync(domain, TestContext.Current.CancellationToken);
            Assert.True(storageRepository.DeleteAsyncCalled);

            // Get
            Assert.True(!storageRepository.GetAsyncCalled);
            await domainRepo.GetAsync(domain, TestContext.Current.CancellationToken);
            Assert.True(storageRepository.GetAsyncCalled);

            // Query
            Assert.True(!storageRepository.QueryAsyncCalled);
            await domainRepo.ServiceQueryAsync(new ServiceQueryRequest(), TestContext.Current.CancellationToken);
            Assert.True(storageRepository.QueryAsyncCalled);

            // Always call to stop testing
            await StopTestAsync();
        }
    }
}