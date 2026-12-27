using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using ServiceQuery;
using System.Net;

namespace ServiceBricks
{
    /// <summary>
    /// This is a REST API controller for a DTO requiring the admin security policy to invoke all methods.
    /// </summary>
    /// <typeparam name="TDto"></typeparam>
    public partial class AdminPolicyApiController<TDto> : ApiController<TDto>
        where TDto : class, IDataTransferObject, new()
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="domainObjectService"></param>
        /// <param name="apiOptions"></param>
        public AdminPolicyApiController(
            IApiService<TDto> domainObjectService,            
            IOptions<ApiOptions> apiOptions,
            IBusinessRuleService businessRuleService)
            : base(domainObjectService, apiOptions, businessRuleService)
        {
        }


        /// <summary>
        /// Get
        /// </summary>
        /// <param name="storageKey"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("{storageKey}")]
        [Route("Get/{storageKey}")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> GetAsync([FromRoute] string storageKey, CancellationToken cancellationToken = default)
        {
            return await base.GetAsync(storageKey);
        }

        /// <summary>
        /// Get
        /// </summary>
        /// <param name="storageKey"></param>
        /// <returns></returns>
        [HttpGet]
        [Route("")]
        [Route("Get")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> GetFromQueryAsync([FromQuery] string storageKey, CancellationToken cancellationToken = default)
        {
            return await base.GetAsync(storageKey);
        }


        /// <summary>
        /// Update
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("")]
        [Route("Update")]
        [Consumes("application/json")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> UpdateAsync([FromBody] TDto dto, CancellationToken cancellationToken = default)
        {
            return await base.UpdateAsync(dto);
        }

        /// <summary>
        /// Update
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPut]
        [Route("UpdateAck")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> UpdateAckAsync([FromBody] TDto dto, CancellationToken cancellationToken = default)
        {
            return await base.UpdateAckAsync(dto);
        }


        /// <summary>
        /// Create
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("")]
        [Route("Create")]
        [Consumes("application/json")]
        [ProducesResponseType((int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> CreateAsync([FromBody] TDto dto, CancellationToken cancellationToken = default)
        {
            return await base.CreateAsync(dto);
        }


        /// <summary>
        /// Create
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("CreateAck")]
        [Consumes("application/json")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.Created)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> CreateAckAsync([FromBody] TDto dto, CancellationToken cancellationToken = default)
        {
            return await base.CreateAckAsync(dto);
        }

       
        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="storageKey"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("{storageKey}")]
        [Route("Delete/{storageKey}")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> DeleteAsync([FromRoute] string storageKey, CancellationToken cancellationToken = default)
        {
            return await base.DeleteAsync(storageKey);
        }

        /// <summary>
        /// Delete
        /// </summary>
        /// <param name="storageKey"></param>
        /// <returns></returns>
        [HttpDelete]
        [Route("")]
        [Route("Delete")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> DeleteFromQueryAsync([FromQuery] string storageKey, CancellationToken cancellationToken = default)
        {
            return await base.DeleteAsync(storageKey);
        }

        /// <summary>
        /// ServiceQuery
        /// </summary>
        /// <param name="request"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("ServiceQuery")]
        [Consumes("application/json")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> ServiceQueryAsync([FromBody] ServiceQueryRequest request, CancellationToken cancellationToken = default)
        {
            return await base.ServiceQueryAsync(request);
        }



        /// <summary>
        /// Patch
        /// </summary>
        /// <param name="storageKey"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("{storageKey}")]
        [Route("Patch/{storageKey}")]
        [Consumes("application/json-patch+json")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> PatchAsync(
            [FromRoute] string storageKey,
            [FromBody] JsonPatchDocument<TDto> patchDocument,
            CancellationToken cancellationToken = default)
        {
            return await base.PatchAsync(storageKey, patchDocument);
        }

        /// <summary>
        /// Patch
        /// </summary>
        /// <param name="storageKey"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("")]
        [Route("Patch")]
        [Consumes("application/json-patch+json")]
        [ProducesResponseType((int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> PatchFromQueryAsync(
            [FromQuery] string storageKey,
            [FromBody] JsonPatchDocument<TDto> patchDocument,
            CancellationToken cancellationToken = default)
        {
            return await base.PatchAsync(storageKey, patchDocument);
        }



        /// <summary>
        /// Patch
        /// </summary>
        /// <param name="storageKey"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("PatchAck/{storageKey}")]
        [Consumes("application/json-patch+json")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> PatchAckAsync(
            [FromRoute] string storageKey,
            [FromBody] JsonPatchDocument<TDto> patchDocument,
            CancellationToken cancellationToken = default)
        {
            return await base.PatchAckAsync(storageKey, patchDocument);
        }

        /// <summary>
        /// Patch
        /// </summary>
        /// <param name="storageKey"></param>
        /// <param name="patchDocument"></param>
        /// <returns></returns>
        [HttpPatch]
        [Route("PatchAck")]
        [Consumes("application/json-patch+json")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> PatchAckFromQueryAsync(
            [FromQuery] string storageKey,
            [FromBody] JsonPatchDocument<TDto> patchDocument,
            CancellationToken cancellationToken = default)
        {
            return await base.PatchAckAsync(storageKey, patchDocument);
        }

        /// <summary>
        /// Validate
        /// </summary>
        /// <param name="dto"></param>
        /// <returns></returns>
        [HttpPost]
        [Route("Validate")]
        [ProducesResponseType(typeof(bool), (int)HttpStatusCode.OK)]
        [ProducesResponseType(typeof(ProblemDetails), (int)HttpStatusCode.BadRequest)]
        [Authorize(Policy = ServiceBricksConstants.SECURITY_POLICY_ADMIN)]
        public override async Task<ActionResult> ValidateAsync([FromBody] TDto dto, CancellationToken cancellationToken = default)
        {
            return await base.ValidateAsync(dto, cancellationToken);
        }

    }
}