using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using ServiceQuery;

namespace ServiceBricks.Xunit
{
    [Collection(Constants.SERVICEBRICKS_COLLECTION_NAME)]
    public partial class BusinessRuleTests
    {
        public virtual ISystemManager SystemManager { get; set; }

        public BusinessRuleTests()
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

        private class SuccessBusinessRule : BusinessRule
        {
            public override IResponse ExecuteRule(IBusinessRuleContext context)
            {
                return new Response();
            }
        }

        private class ErrorBusinessRule : BusinessRule
        {
            public override IResponse ExecuteRule(IBusinessRuleContext context)
            {
                var response = new Response();
                response.AddMessage(ResponseMessage.CreateError("Error"));
                return response;
            }
        }

        private class ExcludeErrorBusinessRule : BusinessRuleExclusion
        {
            public ExcludeErrorBusinessRule()
            {
                this.ExcludedDomainRuleKeys.Add(typeof(ErrorBusinessRule).FullName);
            }
        }

        private class ThrowExceptionBusinessRule : BusinessRuleExclusion
        {
            public ThrowExceptionBusinessRule()
            {
            }

            public override IResponse ExecuteRule(IBusinessRuleContext context)
            {
                throw new Exception("test");
            }

            public override Task<IResponse> ExecuteRuleAsync(IBusinessRuleContext context)
            {
                throw new Exception("test");
            }
        }

        private class ErrorDontStopBusinessRule : BusinessRule
        {
            public ErrorDontStopBusinessRule()
            {
                Priority = -1;
                StopOnError = false;
            }

            public override IResponse ExecuteRule(IBusinessRuleContext context)
            {
                var response = new Response();
                response.AddMessage(ResponseMessage.CreateError("Error"));
                return response;
            }
        }

        public class ExampleBroadcast : DomainBroadcast<ExampleBroadcast>
        {
        }

        [Fact]
        public virtual async Task RegisterOne()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();

            int currentCount = registry.GetKeys().Count;

            registry.Register(typeof(ExampleDto), typeof(SuccessBusinessRule));
            var list = registry.GetKeys();
            Assert.True(list.Count == currentCount + 1);

            var vals = registry.GetRegistryList(typeof(ExampleDto));
            Assert.True(vals.Count == 1);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task RegisterTwo()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();

            int currentCount = registry.GetKeys().Count;

            registry.Register(typeof(ExampleDto), typeof(SuccessBusinessRule));
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));

            var list = registry.GetKeys();
            Assert.True(list.Count == currentCount + 1);

            var vals = registry.GetRegistryList(typeof(ExampleDto));
            Assert.True(vals.Count == 2);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task RegisterDuplicate()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();

            int currentCount = registry.GetKeys().Count;

            registry.Register(typeof(ExampleDto), typeof(SuccessBusinessRule));
            registry.Register(typeof(ExampleDto), typeof(SuccessBusinessRule));
            var list = registry.GetKeys();
            Assert.True(list.Count == currentCount + 1);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task UnRegister()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();

            int currentCount = registry.GetKeys().Count;

            registry.Register(typeof(ExampleDto), typeof(SuccessBusinessRule));
            registry.UnRegister(typeof(ExampleDto));
            var list = registry.GetKeys();
            Assert.True(list.Count == currentCount, string.Join(",", list.Select(x => x.FullName)));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task UnRegisterItem()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();

            int currentCount = registry.GetKeys().Count;

            registry.Register(typeof(ExampleDto), typeof(SuccessBusinessRule));
            registry.UnRegister(typeof(ExampleDto), typeof(SuccessBusinessRule));
            var list = registry.GetKeys();
            Assert.True(list.Count == currentCount);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task RegisterTwoUnRegisterOne()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();

            int currentCount = registry.GetKeys().Count;

            registry.Register(typeof(ExampleDto), typeof(SuccessBusinessRule));
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));
            registry.UnRegister(typeof(ExampleDto), typeof(SuccessBusinessRule));
            var list = registry.GetKeys();
            Assert.True(list.Count == currentCount + 1);

            var vals = registry.GetRegistryList(typeof(ExampleDto));
            Assert.True(vals.Count == 1, $"Count is {vals.Count}");

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(SuccessBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = businessRuleService.ExecuteRules(context);
            Assert.True(response.Success);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();

        }

        [Fact]
        public virtual async Task ServiceSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(SuccessBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);
            Assert.True(response.Success);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceError()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = businessRuleService.ExecuteRules(context);
            Assert.True(response.Error);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceErrorAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceExceptionError()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ThrowExceptionBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = businessRuleService.ExecuteRules(context);
            Assert.True(response.Error);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceExceptionErrorAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ThrowExceptionBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceErrorExcludedBuiltIn()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));
            registry.Register(typeof(ExampleDto), typeof(ExcludeErrorBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = businessRuleService.ExecuteRules(context);
            Assert.True(response.Success);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();

        }

        [Fact]
        public virtual async Task ServiceErrorExcludedBuiltInAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));
            registry.Register(typeof(ExampleDto), typeof(ExcludeErrorBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);
            Assert.True(response.Success);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceErrorExcludedAdditional()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            List<IBusinessRule> additionalrules = new List<IBusinessRule>();
            additionalrules.Add(new ExcludeErrorBusinessRule());

            var response = businessRuleService.ExecuteRules(context, additionalrules);
            Assert.True(response.Success);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();

        }

        [Fact]
        public virtual async Task ServiceErrorExcludedAdditionalAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            List<IBusinessRule> additionalrules = new List<IBusinessRule>();
            additionalrules.Add(new ExcludeErrorBusinessRule());

            var response = await businessRuleService.ExecuteRulesAsync(context, additionalrules, TestContext.Current.CancellationToken);
            Assert.True(response.Success);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceErrorDontStop()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));
            registry.Register(typeof(ExampleDto), typeof(ErrorDontStopBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = businessRuleService.ExecuteRules(context);
            Assert.True(response.Error);
            Assert.True(response.Messages.Count == 2);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceErrorDontStopAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            registry.Register(typeof(ExampleDto), typeof(ErrorBusinessRule));
            registry.Register(typeof(ExampleDto), typeof(ErrorDontStopBusinessRule));

            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ExampleDto();

            var response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            Assert.True(response.Messages.Count == 2);

            // Cleanup
            registry.UnRegister(typeof(ExampleDto));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiConcurrencyByStringRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            ApiConcurrencyByStringRule<ExampleDomain, ExampleDto>.Register(registry, nameof(ExampleDomain.Name));

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(null, null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);

            // Cleanup
            ApiConcurrencyByStringRule<ExampleDomain, ExampleDto>.UnRegister(registry, nameof(ExampleDomain.Name));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiConcurrencyByStringRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            ApiConcurrencyByStringRule<ExampleDomain, ExampleDto>.Register(registry, nameof(ExampleDomain.Name));

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(null, null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);

            // Cleanup
            ApiConcurrencyByStringRule<ExampleDomain, ExampleDto>.UnRegister(registry, nameof(ExampleDomain.Name));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiConcurrencyByStringRuleError()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            ApiConcurrencyByStringRule<ExampleDomain, ExampleDto>.Register(registry, nameof(ExampleDomain.Name));

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "DifferentName", UpdateDate = now });

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(null, null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Error);

            // Cleanup
            ApiConcurrencyByStringRule<ExampleDomain, ExampleDto>.UnRegister(registry, nameof(ExampleDomain.Name));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiConcurrencyByStringRuleErrorAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            ApiConcurrencyByStringRule<ExampleDomain, ExampleDto>.Register(registry, nameof(ExampleDomain.Name));

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "DifferentName", UpdateDate = now });

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(null, null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Error);

            // Cleanup
            ApiConcurrencyByStringRule<ExampleDomain, ExampleDto>.UnRegister(registry, nameof(ExampleDomain.Name));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiConcurrencyByUpdateDateRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            ApiConcurrencyByUpdateDateRule<ExampleDomain, ExampleDto>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(null, null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);

            // Cleanup
            ApiConcurrencyByUpdateDateRule<ExampleDomain, ExampleDto>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiConcurrencyByUpdateDateRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            ApiConcurrencyByUpdateDateRule<ExampleDomain, ExampleDto>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(null, null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);

            // Cleanup
            ApiConcurrencyByUpdateDateRule<ExampleDomain, ExampleDto>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiConcurrencyByUpdateDateRuleError()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            ApiConcurrencyByUpdateDateRule<ExampleDomain, ExampleDto>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            DateTimeOffset later = now.AddSeconds(1);
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = later });

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(null, null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Error);

            // Cleanup
            ApiConcurrencyByUpdateDateRule<ExampleDomain, ExampleDto>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiConcurrencyByUpdateDateRuleErrorAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            ApiConcurrencyByUpdateDateRule<ExampleDomain, ExampleDto>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            DateTimeOffset later = now.AddSeconds(1);
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = later });

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new ApiUpdateBeforeEvent<ExampleDomain, ExampleDto>(null, null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Error);

            // Cleanup
            ApiConcurrencyByUpdateDateRule<ExampleDomain, ExampleDto>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();
        }

        public sealed class ExampleCreatedBroadcastRule : BusinessRule
        {
            public static bool WasExecuted { get; set; }

            public ExampleCreatedBroadcastRule()
            {
            }

            public static void RegisterServiceBus(IServiceBus serviceBus)
            {
                serviceBus.Subscribe(
                    typeof(CreatedBroadcast<ExampleDto>),
                    typeof(ExampleCreatedBroadcastRule));
            }

            public static void UnRegisterServiceBus(IServiceBus serviceBus)
            {
                serviceBus.UnSubscribe(
                    typeof(CreatedBroadcast<ExampleDto>),
                    typeof(ExampleCreatedBroadcastRule));
            }

            public override IResponse ExecuteRule(IBusinessRuleContext context)
            {
                var response = new Response();

                try
                {
                    var e = context.Object as CreatedBroadcast<ExampleDto>;
                    if (e == null || e.DomainObject == null)
                        return response;

                    WasExecuted = true;
                    return response;
                }
                catch
                {
                    response.AddMessage(ResponseMessage.CreateError(LocalizationResource.ERROR_BUSINESS_RULE));
                    return response;
                }
            }
        }

        public sealed class ExampleUpdatedBroadcastRule : BusinessRule
        {
            public static bool WasExecuted { get; set; }

            public ExampleUpdatedBroadcastRule()
            {
            }

            public static void RegisterServiceBus(IServiceBus serviceBus)
            {
                serviceBus.Subscribe(
                    typeof(UpdatedBroadcast<ExampleDto>),
                    typeof(ExampleUpdatedBroadcastRule));
            }

            public static void UnRegisterServiceBus(IServiceBus serviceBus)
            {
                serviceBus.UnSubscribe(
                    typeof(UpdatedBroadcast<ExampleDto>),
                    typeof(ExampleUpdatedBroadcastRule));
            }

            public override IResponse ExecuteRule(IBusinessRuleContext context)
            {
                var response = new Response();

                try
                {
                    if (context == null || context.Object == null)
                    {
                        response.AddMessage(ResponseMessage.CreateError(LocalizationResource.ERROR_SYSTEM));
                        return response;
                    }
                    var e = context.Object as UpdatedBroadcast<ExampleDto>;
                    if (e == null || e.DomainObject == null)
                    {
                        response.AddMessage(ResponseMessage.CreateError(LocalizationResource.ERROR_SYSTEM));
                        return response;
                    }

                    WasExecuted = true;
                    return response;
                }
                catch
                {
                    response.AddMessage(ResponseMessage.CreateError(LocalizationResource.ERROR_BUSINESS_RULE));
                    return response;
                }
            }
        }

        public sealed class ExampleDeletedBroadcastRule : BusinessRule
        {
            public static bool WasExecuted { get; set; }

            public ExampleDeletedBroadcastRule()
            {
            }

            public static void RegisterServiceBus(IServiceBus serviceBus)
            {
                serviceBus.Subscribe(
                    typeof(DeletedBroadcast<ExampleDto>),
                    typeof(ExampleDeletedBroadcastRule));
            }

            public static void UnRegisterServiceBus(IServiceBus serviceBus)
            {
                serviceBus.UnSubscribe(
                    typeof(DeletedBroadcast<ExampleDto>),
                    typeof(ExampleDeletedBroadcastRule));
            }

            public override IResponse ExecuteRule(IBusinessRuleContext context)
            {
                var response = new Response();

                try
                {
                    var e = context.Object as DeletedBroadcast<ExampleDto>;
                    if (e == null || e.DomainObject == null)
                        return response;

                    WasExecuted = true;
                    return response;
                }
                catch
                {
                    response.AddMessage(ResponseMessage.CreateError(LocalizationResource.ERROR_BUSINESS_RULE));
                    return response;
                }
            }
        }

        [Fact]
        public virtual async Task ApiCreatedBroadcastRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            var servicebus = SystemManager.ServiceProvider.GetRequiredService<IServiceBus>();
            // Register rule
            ApiCreatedBroadcastRule<ExampleDomain, ExampleDto>.Register(registry);
            ExampleCreatedBroadcastRule.RegisterServiceBus(servicebus);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiCreateAfterEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new ApiCreateAfterEvent<ExampleDomain, ExampleDto>(null, null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);

            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(3000);
            while (!ExampleCreatedBroadcastRule.WasExecuted)
            {
                if (cts.Token.IsCancellationRequested)
                    break;
            }

            Assert.True(ExampleCreatedBroadcastRule.WasExecuted);

            // Cleanup
            ApiCreatedBroadcastRule<ExampleDomain, ExampleDto>.UnRegister(registry);
            ExampleCreatedBroadcastRule.UnRegisterServiceBus(servicebus);
            ExampleCreatedBroadcastRule.WasExecuted = false;

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiCreatedBroadcastRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            var servicebus = SystemManager.ServiceProvider.GetRequiredService<IServiceBus>();
            // Register rule
            ApiCreatedBroadcastRule<ExampleDomain, ExampleDto>.Register(registry);
            ExampleCreatedBroadcastRule.RegisterServiceBus(servicebus);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiCreateAfterEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new ApiCreateAfterEvent<ExampleDomain, ExampleDto>(null, null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);

            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(3000);
            while (!ExampleCreatedBroadcastRule.WasExecuted)
            {
                if (cts.Token.IsCancellationRequested)
                    break;
            }

            Assert.True(ExampleCreatedBroadcastRule.WasExecuted);

            // Cleanup
            ApiCreatedBroadcastRule<ExampleDomain, ExampleDto>.UnRegister(registry);
            ExampleCreatedBroadcastRule.UnRegisterServiceBus(servicebus);
            ExampleCreatedBroadcastRule.WasExecuted = false;

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiUpdatedBroadcastRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            var servicebus = SystemManager.ServiceProvider.GetRequiredService<IServiceBus>();
            // Register rule
            ApiUpdatedBroadcastRule<ExampleDomain, ExampleDto>.Register(registry);
            ExampleUpdatedBroadcastRule.RegisterServiceBus(servicebus);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateAfterEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new ApiUpdateAfterEvent<ExampleDomain, ExampleDto>(null, null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);

            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(3000);
            while (!ExampleUpdatedBroadcastRule.WasExecuted)
            {
                if (cts.Token.IsCancellationRequested)
                    break;
            }

            Assert.True(ExampleUpdatedBroadcastRule.WasExecuted);

            // Cleanup
            ApiUpdatedBroadcastRule<ExampleDomain, ExampleDto>.UnRegister(registry);
            ExampleUpdatedBroadcastRule.UnRegisterServiceBus(servicebus);
            ExampleUpdatedBroadcastRule.WasExecuted = false;

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiUpdatedBroadcastRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            var servicebus = SystemManager.ServiceProvider.GetRequiredService<IServiceBus>();
            // Register rule
            ApiUpdatedBroadcastRule<ExampleDomain, ExampleDto>.Register(registry);
            ExampleUpdatedBroadcastRule.RegisterServiceBus(servicebus);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiUpdateAfterEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new ApiUpdateAfterEvent<ExampleDomain, ExampleDto>(null, null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);

            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(3000);
            while (!ExampleUpdatedBroadcastRule.WasExecuted)
            {
                if (cts.Token.IsCancellationRequested)
                    break;
            }

            Assert.True(ExampleUpdatedBroadcastRule.WasExecuted);

            // Cleanup
            ApiUpdatedBroadcastRule<ExampleDomain, ExampleDto>.UnRegister(registry);
            ExampleUpdatedBroadcastRule.UnRegisterServiceBus(servicebus);
            ExampleUpdatedBroadcastRule.WasExecuted = false;

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiDeletedBroadcastRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            var servicebus = SystemManager.ServiceProvider.GetRequiredService<IServiceBus>();
            // Register rule
            ApiDeletedBroadcastRule<ExampleDomain, ExampleDto>.Register(registry);
            ExampleDeletedBroadcastRule.RegisterServiceBus(servicebus);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiDeleteAfterEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new ApiDeleteAfterEvent<ExampleDomain, ExampleDto>(null, null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);

            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(3000);
            while (!ExampleDeletedBroadcastRule.WasExecuted)
            {
                if (cts.Token.IsCancellationRequested)
                    break;
            }

            Assert.True(ExampleDeletedBroadcastRule.WasExecuted);

            // Cleanup
            ApiDeletedBroadcastRule<ExampleDomain, ExampleDto>.UnRegister(registry);
            ExampleDeletedBroadcastRule.UnRegisterServiceBus(servicebus);
            ExampleDeletedBroadcastRule.WasExecuted = false;

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ApiDeletedBroadcastRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();
            var servicebus = SystemManager.ServiceProvider.GetRequiredService<IServiceBus>();
            // Register rule
            ApiDeletedBroadcastRule<ExampleDomain, ExampleDto>.Register(registry);
            ExampleDeletedBroadcastRule.RegisterServiceBus(servicebus);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new ApiDeleteAfterEvent<ExampleDomain, ExampleDto>(
                new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now },
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new ApiDeleteAfterEvent<ExampleDomain, ExampleDto>(null, null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);

            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(3000);
            while (!ExampleDeletedBroadcastRule.WasExecuted)
            {
                if (cts.Token.IsCancellationRequested)
                    break;
            }

            Assert.True(ExampleDeletedBroadcastRule.WasExecuted);

            // Cleanup
            ApiDeletedBroadcastRule<ExampleDomain, ExampleDto>.UnRegister(registry);
            ExampleDeletedBroadcastRule.UnRegisterServiceBus(servicebus);
            ExampleDeletedBroadcastRule.WasExecuted = false;

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ServiceBusWorkerSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var servicebus = SystemManager.ServiceProvider.GetRequiredService<IServiceBus>();
            // Register rule
            ApiCreatedBroadcastRule<ExampleDomain, ExampleDto>.Register(registry);
            ExampleCreatedBroadcastRule.RegisterServiceBus(servicebus);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            BusinessRuleContext context = new BusinessRuleContext();
            context.Object = new CreatedBroadcast<ExampleDto>(
                new ExampleDto() { StorageKey = "1", Name = "Name", UpdateDate = now });

            // Execute rule

            var worker = new ServiceBusTaskWorker<CreatedBroadcast<ExampleDto>>(
                SystemManager.ServiceProvider.GetRequiredService<ILoggerFactory>(),
                SystemManager.ServiceProvider.GetRequiredService<IServiceBus>(),
                SystemManager.ServiceProvider,
                SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>());

            await worker.DoWork(new ServiceBusTaskDetail<ServiceBusTaskWorker<CreatedBroadcast<ExampleDto>>, CreatedBroadcast<ExampleDto>>(
                new CreatedBroadcast<ExampleDto>(new ExampleDto()))
                , CancellationToken.None);

            // Assert
            CancellationTokenSource cts = new CancellationTokenSource();
            cts.CancelAfter(3000);
            while (!ExampleCreatedBroadcastRule.WasExecuted)
            {
                if (cts.Token.IsCancellationRequested)
                    break;
            }

            Assert.True(ExampleCreatedBroadcastRule.WasExecuted);

            // Cleanup
            ApiCreatedBroadcastRule<ExampleDomain, ExampleDto>.UnRegister(registry);
            ExampleCreatedBroadcastRule.UnRegisterServiceBus(servicebus);
            ExampleCreatedBroadcastRule.WasExecuted = false;

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainCreateDateRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainCreateDateRule<ExampleDomain>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            var domain = new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.CreateDate.Offset == TimeSpan.Zero);
            Assert.True(domain.CreateDate > now); // Always sets a new value on create

            // Do Update
            now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            domain.CreateDate = now;
            context.Object = new DomainUpdateBeforeEvent<ExampleDomain>(domain);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.CreateDate == now); // Does not change the value
            Assert.True(domain.CreateDate.Offset == TimeSpan.Zero);

            // Cleanup
            DomainCreateDateRule<ExampleDomain>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();

        }

        [Fact]
        public virtual async Task DomainCreateDateRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainCreateDateRule<ExampleDomain>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            var domain = new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.CreateDate.Offset == TimeSpan.Zero);
            Assert.True(domain.CreateDate > now); // Always sets a new value on create

            // Do Update
            now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            domain.CreateDate = now;
            context.Object = new DomainUpdateBeforeEvent<ExampleDomain>(domain);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.CreateDate == now); // Does not change the value
            Assert.True(domain.CreateDate.Offset == TimeSpan.Zero);

            // Cleanup
            DomainCreateDateRule<ExampleDomain>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainCreateUpdateDateRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainCreateUpdateDateRule<ExampleDomain>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            var domain = new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.CreateDate > now); // Always sets a new value on create
            Assert.True(domain.UpdateDate > now); // Always sets a new value on create
            Assert.True(domain.CreateDate.Offset == TimeSpan.Zero);
            Assert.True(domain.UpdateDate.Offset == TimeSpan.Zero);

            // Do Update
            now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            domain.CreateDate = now;
            domain.UpdateDate = now;
            context.Object = new DomainUpdateBeforeEvent<ExampleDomain>(domain);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.CreateDate == now); // Does not change the value
            Assert.True(domain.UpdateDate > now); // Always sets a new value on update
            Assert.True(domain.CreateDate.Offset == TimeSpan.Zero);
            Assert.True(domain.UpdateDate.Offset == TimeSpan.Zero);

            // Cleanup
            DomainCreateUpdateDateRule<ExampleDomain>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainCreateUpdateDateRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainCreateUpdateDateRule<ExampleDomain>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            var domain = new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success, response.GetMessage(","));
            Assert.True(domain.CreateDate > now); // Always sets a new value on create
            Assert.True(domain.UpdateDate > now); // Always sets a new value on create
            Assert.True(domain.CreateDate.Offset == TimeSpan.Zero);
            Assert.True(domain.UpdateDate.Offset == TimeSpan.Zero);

            // Do Update
            now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            domain.CreateDate = now;
            domain.UpdateDate = now;
            context.Object = new DomainUpdateBeforeEvent<ExampleDomain>(domain);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.CreateDate == now); // Does not change the value
            Assert.True(domain.UpdateDate > now); // Always sets a new value on update
            Assert.True(domain.CreateDate.Offset == TimeSpan.Zero);
            Assert.True(domain.UpdateDate.Offset == TimeSpan.Zero);

            // Cleanup
            DomainCreateUpdateDateRule<ExampleDomain>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainUpdateDateRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainUpdateDateRule<ExampleDomain>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            var domain = new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.UpdateDate > now); // Always sets a new value on create
            Assert.True(domain.UpdateDate.Offset == TimeSpan.Zero);

            // Do Update
            now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            domain.CreateDate = now;
            domain.UpdateDate = now;
            context.Object = new DomainUpdateBeforeEvent<ExampleDomain>(domain);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.UpdateDate > now); // Always sets a new value on update
            Assert.True(domain.UpdateDate.Offset == TimeSpan.Zero);

            // Cleanup
            DomainUpdateDateRule<ExampleDomain>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainUpdateDateRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainUpdateDateRule<ExampleDomain>.Register(registry);

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            var domain = new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.UpdateDate > now); // Always sets a new value on create
            Assert.True(domain.UpdateDate.Offset == TimeSpan.Zero);

            // Do Update
            now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            domain.CreateDate = now;
            domain.UpdateDate = now;
            context.Object = new DomainUpdateBeforeEvent<ExampleDomain>(domain);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);
            Assert.True(domain.UpdateDate > now); // Always sets a new value on update
            Assert.True(domain.UpdateDate.Offset == TimeSpan.Zero);

            // Cleanup
            DomainUpdateDateRule<ExampleDomain>.UnRegister(registry);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainDateTimeOffsetRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainDateTimeOffsetRule<ExampleDomain>.Register(registry,
                nameof(ExampleDomain.ExampleDate),
                nameof(ExampleDomain.ExampleNullableDate),
                nameof(ExampleDomain.ExampleNullableDateNotSet),
                nameof(ExampleDomain.SimpleDate),
                nameof(ExampleDomain.SimpleNullableDate),
                nameof(ExampleDomain.SimpleNullableDateNotSet));

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            DateTime nowDatetime = now.DateTime;
            var domain = new ExampleDomain()
            {
                Key = 1,
                Name = "Name",
                CreateDate = now,
                UpdateDate = now,
                ExampleDate = now,
                ExampleNullableDate = now,
                SimpleDate = nowDatetime,
                SimpleNullableDate = nowDatetime
            };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(now.Offset != TimeSpan.Zero);
            Assert.True(domain.ExampleDate == now);
            Assert.True(domain.ExampleDate.Offset == TimeSpan.Zero);
            Assert.True(domain.ExampleNullableDate.Value == now);
            Assert.True(domain.ExampleNullableDate.Value.Offset == TimeSpan.Zero);
            Assert.True(!domain.ExampleNullableDateNotSet.HasValue);
            Assert.True(domain.SimpleDate == nowDatetime);
            Assert.True(domain.SimpleNullableDate.Value == nowDatetime);
            Assert.True(!domain.SimpleNullableDateNotSet.HasValue);

            // Do Update
            now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            nowDatetime = now.DateTime;
            domain.ExampleDate = now;
            domain.ExampleNullableDate = now;
            domain.SimpleDate = now.DateTime;
            domain.SimpleNullableDate = now.DateTime;
            context.Object = new DomainUpdateBeforeEvent<ExampleDomain>(domain);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(now.Offset != TimeSpan.Zero);
            Assert.True(domain.ExampleDate == now);
            Assert.True(domain.ExampleDate.Offset == TimeSpan.Zero);
            Assert.True(domain.ExampleNullableDate.Value == now);
            Assert.True(domain.ExampleNullableDate.Value.Offset == TimeSpan.Zero);
            Assert.True(!domain.ExampleNullableDateNotSet.HasValue);
            Assert.True(domain.SimpleDate == nowDatetime);
            Assert.True(domain.SimpleNullableDate.Value == nowDatetime);
            Assert.True(!domain.SimpleNullableDateNotSet.HasValue);

            // Unknown object test
            var rule = new DomainDateTimeOffsetRule<ExampleDomain>(
                SystemManager.ServiceProvider.GetRequiredService<ITimezoneService>());
            rule.SetProperties(nameof(ExampleDomain.ExampleDate));
            var resp = rule.ExecuteRule(null);
            Assert.True(resp.Error);

            // Cleanup
            DomainDateTimeOffsetRule<ExampleDomain>.UnRegister(registry,
                nameof(ExampleDomain.ExampleDate),
                nameof(ExampleDomain.ExampleNullableDate),
                nameof(ExampleDomain.ExampleNullableDateNotSet),
                nameof(ExampleDomain.SimpleDate),
                nameof(ExampleDomain.SimpleNullableDate),
                nameof(ExampleDomain.SimpleNullableDateNotSet));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainDateTimeOffsetRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainDateTimeOffsetRule<ExampleDomain>.Register(registry, nameof(ExampleDomain.ExampleDate));

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            DateTime nowDatetime = now.DateTime;
            var domain = new ExampleDomain()
            {
                Key = 1,
                Name = "Name",
                CreateDate = now,
                UpdateDate = now,
                ExampleDate = now,
                ExampleNullableDate = now,
                SimpleDate = nowDatetime,
                SimpleNullableDate = nowDatetime
            };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);
            Assert.True(now.Offset != TimeSpan.Zero);
            Assert.True(domain.ExampleDate == now);
            Assert.True(domain.ExampleDate.Offset == TimeSpan.Zero);

            // Do Update
            now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            domain.ExampleDate = now;
            context.Object = new DomainUpdateBeforeEvent<ExampleDomain>(domain);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);
            Assert.True(now.Offset != TimeSpan.Zero);
            Assert.True(domain.ExampleDate == now);
            Assert.True(domain.ExampleDate.Offset == TimeSpan.Zero);

            // Unknown object test
            var rule = new DomainDateTimeOffsetRule<ExampleDomain>(
                SystemManager.ServiceProvider.GetRequiredService<ITimezoneService>());
            rule.SetProperties(nameof(ExampleDomain.ExampleDate));
            var resp = await rule.ExecuteRuleAsync(null);
            Assert.True(resp.Error);

            // Cleanup
            DomainDateTimeOffsetRule<ExampleDomain>.UnRegister(registry, nameof(ExampleDomain.ExampleDate));

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainDateTimeOffsetRuleError()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainDateTimeOffsetRule<ExampleDomain>.Register(registry,
                "UnknownPropertyName");

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            DateTime nowDatetime = now.DateTime;
            var domain = new ExampleDomain()
            {
                Key = 1,
                Name = "Name",
                CreateDate = now,
                UpdateDate = now,
                ExampleDate = now,
                ExampleNullableDate = now,
                SimpleDate = nowDatetime,
                SimpleNullableDate = nowDatetime
            };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);
            Assert.True(response.Error);

            // Cleanup
            DomainDateTimeOffsetRule<ExampleDomain>.UnRegister(registry,
                "UnknownPropertyName");


            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainDateTimeOffsetRuleErrorAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainDateTimeOffsetRule<ExampleDomain>.Register(registry,
                "UnknownPropertyName");

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            DateTime nowDatetime = now.DateTime;
            var domain = new ExampleDomain()
            {
                Key = 1,
                Name = "Name",
                CreateDate = now,
                UpdateDate = now,
                ExampleDate = now,
                ExampleNullableDate = now,
                SimpleDate = nowDatetime,
                SimpleNullableDate = nowDatetime
            };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do Create
            context.Object = new DomainCreateBeforeEvent<ExampleDomain>(domain);

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new DomainCreateBeforeEvent<ExampleDomain>(null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Cleanup
            DomainDateTimeOffsetRule<ExampleDomain>.UnRegister(registry,
                "UnknownPropertyName");

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task DomainQueryPropertyRenameRuleSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainQueryPropertyRenameRule<ExampleDomain>.Register(registry, "TestName", "NewName");

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            var domain = new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now, ExampleDate = now };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do query
            ServiceQueryRequest sqr = new ServiceQueryRequestBuilder()
                .IsEqual("TestName", "hello").Build();
            context.Object = new DomainQueryBeforeEvent<ExampleDomain>(sqr);
            Assert.True(sqr.Filters[0].Properties[0] == "TestName");

            // Execute error rules
            var response = businessRuleService.ExecuteRules(null);
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = businessRuleService.ExecuteRules(new BusinessRuleContext(new DomainQueryBeforeEvent<ExampleDomain>(null)));
            Assert.True(response.Error);

            // Execute rule
            response = businessRuleService.ExecuteRules(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(sqr.Filters[0].Properties[0] == "NewName");

            // Cleanup
            DomainQueryPropertyRenameRule<ExampleDomain>.UnRegister(registry, "TestName", "NewName");

            // Always call to stop testing
            await StopTestAsync();

        }

        [Fact]
        public virtual async Task DomainQueryPropertyRenameRuleSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var registry = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleRegistry>();
            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Register rule
            DomainQueryPropertyRenameRule<ExampleDomain>.Register(registry, "TestName", "NewName");

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            var domain = new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now, ExampleDate = now };
            BusinessRuleContext context = new BusinessRuleContext();

            // Do query
            ServiceQueryRequest sqr = new ServiceQueryRequestBuilder()
                .IsEqual("TestName", "hello").Build();
            context.Object = new DomainQueryBeforeEvent<ExampleDomain>(sqr);
            Assert.True(sqr.Filters[0].Properties[0] == "TestName");

            // Execute error rules
            var response = await businessRuleService.ExecuteRulesAsync(null, TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(null), TestContext.Current.CancellationToken);
            Assert.True(response.Error);
            response = await businessRuleService.ExecuteRulesAsync(new BusinessRuleContext(new DomainQueryBeforeEvent<ExampleDomain>(null)), TestContext.Current.CancellationToken);
            Assert.True(response.Error);

            // Execute rule
            response = await businessRuleService.ExecuteRulesAsync(context, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);
            Assert.True(sqr.Filters[0].Properties[0] == "NewName");

            // Cleanup
            DomainQueryPropertyRenameRule<ExampleDomain>.UnRegister(registry, "TestName", "NewName");

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task CallProcessSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Create context
            DomainProcess<ExampleDto> process = new DomainProcess<ExampleDto>();

            // Execute rule
            var response = businessRuleService.ExecuteProcess(process);

            // Assert
            Assert.True(response.Success);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task CallProcessSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Create context
            DomainProcess<ExampleDto> process = new DomainProcess<ExampleDto>();

            // Execute rule
            var response = await businessRuleService.ExecuteProcessAsync(process, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task CallEventSuccess()
        {
            // Always call to start testing
            await StartTestAsync();

            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Create context
            DomainEvent<ExampleDto> testevent = new DomainEvent<ExampleDto>();

            // Execute rule
            var response = businessRuleService.ExecuteEvent(testevent);

            // Assert
            Assert.True(response.Success);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task CallEventSuccessAsync()
        {
            // Always call to start testing
            await StartTestAsync();

            var businessRuleService = SystemManager.ServiceProvider.GetRequiredService<IBusinessRuleService>();

            // Create context
            DomainEvent<ExampleDto> testevent = new DomainEvent<ExampleDto>();

            // Execute rule
            var response = await businessRuleService.ExecuteEventAsync(testevent, TestContext.Current.CancellationToken);

            // Assert
            Assert.True(response.Success);

            // Always call to stop testing
            await StopTestAsync();
        }

        [Fact]
        public virtual async Task ModuleSetStartedRuleTest()
        {
            // Always call to start testing
            await StartTestAsync();

            ModuleSetStartedRule<TestModule> rule = new ModuleSetStartedRule<TestModule>();

            // Create context
            DateTimeOffset now = DateTimeOffset.Now.ToOffset(TimeSpan.FromHours(1));
            var domain = new ExampleDomain() { Key = 1, Name = "Name", CreateDate = now, UpdateDate = now, ExampleDate = now };
            BusinessRuleContext context = new BusinessRuleContext();

            TestModule.Instance.Started = false;
            var appbuilder = new ApplicationBuilder(SystemManager.ServiceProvider);
            context.Object = new ModuleStartEvent<TestModule>(TestModule.Instance, appbuilder);

            // Execute error rules
            var response = rule.ExecuteRule(null);
            Assert.True(response.Error);
            response = rule.ExecuteRule(new BusinessRuleContext(null));
            Assert.True(response.Error);
            response = rule.ExecuteRule(new BusinessRuleContext(new ModuleStartEvent<TestModule>(null, null)));
            Assert.True(response.Error);

            // Execute rule
            response = rule.ExecuteRule(context);

            // Assert
            Assert.True(response.Success);
            Assert.True(TestModule.Instance.Started);

            // Always call to stop testing
            await StopTestAsync();

        }
    }
}