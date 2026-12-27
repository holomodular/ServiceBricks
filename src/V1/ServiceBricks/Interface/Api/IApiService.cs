using Microsoft.AspNetCore.JsonPatch;
using ServiceQuery;

namespace ServiceBricks
{
    /// <summary>
    /// This is the API service interface.
    /// </summary>
    public partial interface IApiService
    {
    }

    /// <summary>
    /// This is the API service for a Dto object.
    /// </summary>
    /// <typeparam name="TDto"></typeparam>
    public partial interface IApiService<TDto> : IApiService
        where TDto : class
    {
        /// <summary>
        /// Get
        /// </summary>
        /// <param name="storageKey"></param>
        /// <returns></returns>
        IResponseItem<TDto> Get(string storageKey);

        /// <summary>
        /// Get
        /// </summary>
        /// <param name="storageKey"></param>
        /// <returns></returns>
        Task<IResponseItem<TDto>> GetAsync(string storageKey, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        IResponseItem<TDto> Update(TDto dto);

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<IResponseItem<TDto>> UpdateAsync(TDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        IResponse UpdateAck(TDto dto);

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<IResponse> UpdateAckAsync(TDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        IResponseItem<TDto> Create(TDto dto);

        /// <summary>
        /// Create
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<IResponseItem<TDto>> CreateAsync(TDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Create
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        IResponse CreateAck(TDto dto);

        /// <summary>
        /// Create
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<IResponse> CreateAckAsync(TDto dto, CancellationToken cancellationToken = default);

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="storageKey"></param>
        /// <returns></returns>
        IResponse Delete(string storageKey);

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="storageKey"></param>
        /// <returns></returns>
        Task<IResponse> DeleteAsync(string storageKey, CancellationToken cancellationToken = default);

        /// <summary>
        /// Query
        /// </summary>
        /// <param name="serviceQueryRequest"></param>
        /// <returns></returns>
        IResponseItem<ServiceQueryResponse<TDto>> ServiceQuery(ServiceQueryRequest serviceQueryRequest);

        /// <summary>
        /// Query
        /// </summary>
        /// <param name="serviceQueryRequest"></param>
        /// <returns></returns>
        Task<IResponseItem<ServiceQueryResponse<TDto>>> ServiceQueryAsync(ServiceQueryRequest serviceQueryRequest, CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch
        /// </summary>
        /// <param name="storageKey"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        IResponseItem<TDto> Patch(string storageKey, JsonPatchDocument<TDto> patchDocument);

        /// <summary>
        /// Patch
        /// </summary>
        /// <param name="storageKey"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        Task<IResponseItem<TDto>> PatchAsync(string storageKey, JsonPatchDocument<TDto> patchDocument, CancellationToken cancellationToken = default);

        /// <summary>
        /// Patch
        /// </summary>
        /// <param name="storageKey"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        IResponse PatchAck(string storageKey, JsonPatchDocument<TDto> patchDocument);

        /// <summary>
        /// Patch
        /// </summary>
        /// <param name="storageKey"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        Task<IResponse> PatchAckAsync(string storageKey, JsonPatchDocument<TDto> patchDocument, CancellationToken cancellationToken = default);

        /// <summary>
        /// Validate.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        IResponse Validate(TDto dto);

        /// <summary>
        /// Validate.
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        Task<IResponse> ValidateAsync(TDto dto, CancellationToken cancellationToken = default);

    }
}