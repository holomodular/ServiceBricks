using Microsoft.AspNetCore.JsonPatch;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Options;
using ServiceQuery;
using System.Net;

namespace ServiceBricks
{
    /// <summary>
    /// This is a REST API controller for a domain object.
    /// By default, no security policy is added to this base class. Use AdminPolicyRestApiController instead.
    /// </summary>
    /// <typeparam name="TDto"></typeparam>
    public partial class ApiController<TDto> : ApiControllerBase, IApiController<TDto>
        where TDto : class, IDataTransferObject, new()
    {
        protected readonly IApiService<TDto> _apiService;
        protected readonly IBusinessRuleService _businessRuleService;

        public ApiController(
            IApiService<TDto> apiService,            
            IOptions<ApiOptions> apiOptions,
            IBusinessRuleService businessRuleService)
            : base(apiOptions)
        {
            _apiService = apiService;
            _businessRuleService = businessRuleService;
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
        public virtual async Task<ActionResult> GetAsync(
            [FromRoute] string storageKey,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerGetEvent<TDto> controllerEvent = new ControllerGetEvent<TDto>(storageKey);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.GetAsync(storageKey, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return response
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(resp.Item);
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
        public virtual async Task<ActionResult> GetFromQueryAsync(
            [FromQuery] string storageKey,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerGetEvent<TDto> controllerEvent = new ControllerGetEvent<TDto>(storageKey);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.GetAsync(storageKey, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);
            
            // Return response
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(resp.Item);           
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
        public virtual async Task<ActionResult> UpdateAsync(
            [FromBody] TDto dto,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerUpdateEvent<TDto> controllerEvent = new ControllerUpdateEvent<TDto>(dto);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.UpdateAsync(dto, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return resposse
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(resp.Item);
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
        public virtual async Task<ActionResult> UpdateAckAsync(
            [FromBody] TDto dto,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerUpdateEvent<TDto> controllerEvent = new ControllerUpdateEvent<TDto>(dto);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.UpdateAckAsync(dto, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return response
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(true);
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
        public virtual async Task<ActionResult> CreateAsync(
            [FromBody] TDto dto,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerCreateEvent<TDto> controllerEvent = new ControllerCreateEvent<TDto>(dto);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.CreateAsync(dto, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            if (Response != null && resp.Item != null && !string.IsNullOrWhiteSpace(resp.Item.StorageKey))
            {
                var encodedKey = Uri.EscapeDataString(resp.Item.StorageKey);
                Response.Headers.Location = $"Get?storageKey={encodedKey}";
            }

            // Return response
            if (UseModernResponse())
                return StatusCode((int)HttpStatusCode.Created, resp);
            else
                return StatusCode((int)HttpStatusCode.Created, resp.Item);            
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
        public virtual async Task<ActionResult> CreateAckAsync(
            [FromBody] TDto dto,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerCreateEvent<TDto> controllerEvent = new ControllerCreateEvent<TDto>(dto);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.CreateAsync(dto, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            if (Response != null && resp.Item != null && !string.IsNullOrEmpty(resp.Item.StorageKey))
            {
                var encodedKey = Uri.EscapeDataString(resp.Item.StorageKey);
                Response.Headers.Location = $"Get?storageKey={encodedKey}";
            }

            // Return response
            if (UseModernResponse())
                return StatusCode((int)HttpStatusCode.Created, resp);
            else
                return StatusCode((int)HttpStatusCode.Created, true);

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
        public virtual async Task<ActionResult> DeleteAsync(
            [FromRoute] string storageKey,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerDeleteEvent<TDto> controllerEvent = new ControllerDeleteEvent<TDto>(storageKey);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.DeleteAsync(storageKey, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return response
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(true);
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
        public virtual async Task<ActionResult> DeleteFromQueryAsync(
            [FromQuery] string storageKey,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerDeleteEvent<TDto> controllerEvent = new ControllerDeleteEvent<TDto>(storageKey);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.DeleteAsync(storageKey, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return response
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(true);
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
        public virtual async Task<ActionResult> ServiceQueryAsync(
            [FromBody] ServiceQueryRequest request,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerQueryEvent<TDto> controllerEvent = new ControllerQueryEvent<TDto>(request);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.ServiceQueryAsync(request, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return respone
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(resp.Item);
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
        public virtual async Task<ActionResult> PatchAsync(
            [FromRoute] string storageKey,
            [FromBody] JsonPatchDocument<TDto> patchDocument,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerPatchEvent<TDto> controllerEvent = new ControllerPatchEvent<TDto>(storageKey, patchDocument);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.PatchAsync(storageKey, patchDocument, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return response
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(resp.Item);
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
        public virtual async Task<ActionResult> PatchFromQueryAsync(
            [FromQuery] string storageKey,
            [FromBody] JsonPatchDocument<TDto> patchDocument,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerPatchEvent<TDto> controllerEvent = new ControllerPatchEvent<TDto>(storageKey, patchDocument);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.PatchAsync(storageKey, patchDocument, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return response
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(resp.Item);            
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
        public virtual async Task<ActionResult> PatchAckAsync(
            [FromRoute] string storageKey,
            [FromBody] JsonPatchDocument<TDto> patchDocument,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerPatchEvent<TDto> controllerEvent = new ControllerPatchEvent<TDto>(storageKey, patchDocument);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.PatchAckAsync(storageKey, patchDocument, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return response
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(true);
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
        public virtual async Task<ActionResult> PatchAckFromQueryAsync(
            [FromQuery] string storageKey,
            [FromBody] JsonPatchDocument<TDto> patchDocument,
            CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerPatchEvent<TDto> controllerEvent = new ControllerPatchEvent<TDto>(storageKey, patchDocument);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.PatchAckAsync(storageKey, patchDocument, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return response
            if (UseModernResponse())
                return Ok(resp);
            else
                return Ok(true);            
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
        public virtual async Task<ActionResult> ValidateAsync([FromBody] TDto dto, CancellationToken cancellationToken = default)
        {
            // Process controller event
            ControllerValidateEvent<TDto> controllerEvent = new ControllerValidateEvent<TDto>(dto);
            var respRule = await _businessRuleService.ExecuteEventAsync(controllerEvent, cancellationToken);
            if (respRule.Error)
                return GetErrorResponse(respRule);

            // Call API
            var resp = await _apiService.ValidateAsync(dto, cancellationToken);
            if (resp.Error)
                return GetErrorResponse(resp);

            // Return response
            if (UseModernResponse())
                return StatusCode((int)HttpStatusCode.OK, resp);
            else
                return StatusCode((int)HttpStatusCode.OK, true);
        }

    }
}