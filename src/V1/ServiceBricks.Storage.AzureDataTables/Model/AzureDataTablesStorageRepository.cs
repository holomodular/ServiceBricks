using Azure;
using Azure.Data.Tables;
using Microsoft.Extensions.Logging;
using ServiceQuery;

namespace ServiceBricks.Storage.AzureDataTables
{
    /// <summary>
    /// This storage repository uses Azure Data Tables to provide specific functions.
    /// </summary>
    /// <typeparam name="TDomain"></typeparam>
    public partial class AzureDataTablesStorageRepository<TDomain> : IStorageRepository<TDomain>
        where TDomain : class, IAzureDataTablesDomainObject<TDomain>, new()
    {
        protected readonly ILogger _logger;

        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="loggerFactory"></param>
        public AzureDataTablesStorageRepository(
            ILoggerFactory loggerFactory)
        {
            _logger = loggerFactory.CreateLogger<AzureDataTablesStorageRepository<TDomain>>();
            LogExceptions = true;
            LogServiceQueryErrors = false;
        }

        /// <summary>
        /// The ServiceQueryOptions.
        /// </summary>
        public virtual ServiceQueryOptions ServiceQueryOptions { get; set; }

        /// <summary>
        /// The AzureDataTablesOptions.
        /// </summary>
        public virtual AzureDataTablesOptions AzureDataTablesOptions { get; set; }

        /// <summary>
        /// The connection string.
        /// </summary>
        public virtual string ConnectionString { get; set; }

        /// <summary>
        /// The table name
        /// </summary>
        public virtual string TableName { get; set; }

        /// <summary>
        /// Log service query errors.
        /// </summary>
        public virtual bool LogServiceQueryErrors { get; set; }

        /// <summary>
        /// Determines if logging is enabled.
        /// </summary>
        public virtual bool LogExceptions { get; set; }

        /// <summary>
        /// Get the storage repository.
        /// </summary>
        /// <returns></returns>
        public virtual IStorageRepository<TDomain> GetStorageRepository()
        {
            return this;
        }

        /// <summary>
        /// Delete a domain object.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual IResponse Delete(TDomain obj)
        {
            var resp = new Response();
            try
            {
                TableClient tableClient = new TableClient(ConnectionString, TableName);
                tableClient.DeleteEntity(obj.PartitionKey, obj.RowKey);
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(Delete)} {ex.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                resp.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return resp;
        }

        /// <summary>
        /// Delete a domain object.
        /// </summary>
        /// <param name="model"></param>
        /// <returns></returns>
        public virtual async Task<IResponse> DeleteAsync(TDomain obj, CancellationToken cancellationToken = default)
        {
            var resp = new Response();
            try
            {
                TableClient tableClient = new TableClient(ConnectionString, TableName);
                await tableClient.DeleteEntityAsync(obj.PartitionKey, obj.RowKey, cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(DeleteAsync)} {ex.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                resp.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return resp;
        }

        /// <summary>
        /// Create a domain object.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public virtual IResponse Create(TDomain obj)
        {
            Response resp = new Response();

            try
            {
                TableClient tableClient = new TableClient(ConnectionString, TableName);
                tableClient.AddEntity(obj);
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(Create)} {ex.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                resp.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return resp;
        }

        /// <summary>
        /// Create a domain object.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public virtual async Task<IResponse> CreateAsync(TDomain obj, CancellationToken cancellationToken = default)
        {
            Response resp = new Response();

            try
            {
                TableClient tableClient = new TableClient(ConnectionString, TableName);
                await tableClient.AddEntityAsync(obj, cancellationToken);
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(CreateAsync)} {ex.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                resp.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return resp;
        }

        /// <summary>
        /// Update a domain object.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public virtual IResponse Update(TDomain obj)
        {
            var resp = new Response();
            try
            {
                TableClient tableClient = new TableClient(ConnectionString, TableName);
                tableClient.UpdateEntity(obj, ETag.All);
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(Update)} {ex.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                resp.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return resp;
        }

        /// <summary>
        /// Update a domain object.
        /// </summary>
        /// <param name="obj"></param>
        /// <returns></returns>
        public virtual async Task<IResponse> UpdateAsync(TDomain obj, CancellationToken cancellationToken = default)
        {
            var resp = new Response();
            try
            {
                TableClient tableClient = new TableClient(ConnectionString, TableName);
                await tableClient.UpdateEntityAsync(obj, ETag.All, cancellationToken: cancellationToken);
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(UpdateAsync)} {ex.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                resp.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return resp;
        }

        /// <summary>
        /// GetItem domain objects.
        /// </summary>
        /// <returns></returns>
        public virtual IResponseItem<TDomain> Get(TDomain obj)
        {
            var response = new ResponseItem<TDomain>();
            try
            {
                TableClient tableClient = new TableClient(ConnectionString, TableName);
                response.Item = tableClient.GetEntity<TDomain>(obj.PartitionKey, obj.RowKey);
                return response;
            }
            catch (Azure.RequestFailedException rfe)
            {
                if (rfe.ErrorCode == "ResourceNotFound") //no errors if missing
                    return response;

                if (LogExceptions)
                    _logger.LogError(rfe, $"{nameof(Get)} {rfe.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                response.AddMessage(ResponseMessage.CreateError(rfe, LocalizationResource.ERROR_STORAGE));
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(Get)} {ex.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                response.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return response;
        }

        /// <summary>
        /// GetItem domain objects.
        /// </summary>
        /// <returns></returns>
        public virtual async Task<IResponseItem<TDomain>> GetAsync(TDomain obj, CancellationToken cancellationToken = default)
        {
            var response = new ResponseItem<TDomain>();
            try
            {
                TableClient tableClient = new TableClient(ConnectionString, TableName);
                response.Item = await tableClient.GetEntityAsync<TDomain>(obj.PartitionKey, obj.RowKey, cancellationToken: cancellationToken);
                return response;
            }
            catch (Azure.RequestFailedException rfe)
            {
                if (rfe.ErrorCode == "ResourceNotFound") //no errors if missing
                    return response;

                if (LogExceptions)
                    _logger.LogError(rfe, $"{nameof(GetAsync)} {rfe.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                response.AddMessage(ResponseMessage.CreateError(rfe, LocalizationResource.ERROR_STORAGE));
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(GetAsync)} {ex.Message} {JsonSerializer.Instance.SerializeObject(obj)}");
                response.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return response;
        }

        /// <summary>
        /// Query domain objects.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public virtual IResponseItem<ServiceQueryResponse<TDomain>> ServiceQuery(ServiceQueryRequest request)
        {
            IResponseItem<ServiceQueryResponse<TDomain>> response = new ResponseItem<ServiceQueryResponse<TDomain>>();
            try
            {
                if (request == null)
                {
                    response.AddMessage(ResponseMessage.CreateError(LocalizationResource.PARAMETER_MISSING));
                    return response;
                }

                var tableClient = new TableClient(ConnectionString, TableName);
                response.Item = request.Execute<TDomain>(tableClient, ServiceQueryOptions, AzureDataTablesOptions);
                return response;
            }
            catch (ServiceQueryException sqe)
            {
                if (LogServiceQueryErrors)
                    _logger.LogError(sqe, $"{nameof(ServiceQuery)} {sqe.Message} {JsonSerializer.Instance.SerializeObject(request)}");
                response.AddMessage(ResponseMessage.CreateError(sqe, LocalizationResource.ERROR_SERVICEQUERY));
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(ServiceQuery)} {ex.Message} {JsonSerializer.Instance.SerializeObject(request)}");
                response.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return response;
        }

        /// <summary>
        /// Query domain objects.
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        public virtual async Task<IResponseItem<ServiceQueryResponse<TDomain>>> ServiceQueryAsync(ServiceQueryRequest request, CancellationToken cancellationToken = default)
        {
            IResponseItem<ServiceQueryResponse<TDomain>> response = new ResponseItem<ServiceQueryResponse<TDomain>>();
            try
            {
                if (request == null)
                {
                    response.AddMessage(ResponseMessage.CreateError(LocalizationResource.PARAMETER_MISSING));
                    return response;
                }

                var tableClient = new TableClient(ConnectionString, TableName);
                response.Item = await request.ExecuteAsync<TDomain>(tableClient, ServiceQueryOptions, AzureDataTablesOptions, cancellationToken);
                return response;
            }
            catch (ServiceQueryException sqe)
            {
                if (LogServiceQueryErrors)
                    _logger.LogError(sqe, $"{nameof(ServiceQueryAsync)} {sqe.Message} {JsonSerializer.Instance.SerializeObject(request)}");
                response.AddMessage(ResponseMessage.CreateError(sqe, LocalizationResource.ERROR_SERVICEQUERY));
            }
            catch (Exception ex)
            {
                if (LogExceptions)
                    _logger.LogError(ex, $"{nameof(ServiceQueryAsync)} {ex.Message} {JsonSerializer.Instance.SerializeObject(request)}");
                response.AddMessage(ResponseMessage.CreateError(ex, LocalizationResource.ERROR_STORAGE));
            }
            return response;
        }
    }
}