using Microsoft.AspNetCore.JsonPatch;

namespace ServiceBricks
{
    /// <summary>
    /// This API event fires before patch.
    /// </summary>
    /// <typeparam name="TDto"></typeparam>
    public partial class ApiPatchBeforeEvent<TDomain, TDto> : DomainEvent<TDomain>
        where TDto : class, IDataTransferObject
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="domain"></param>
        /// <param name="dto"></param>
        public ApiPatchBeforeEvent(TDomain domain, JsonPatchDocument<TDto> patchDocument) : base()
        {
            DomainObject = domain;
            PatchDocument = patchDocument;
        }

        /// <summary>
        /// The data transfer object.
        /// </summary>
        public virtual JsonPatchDocument<TDto> PatchDocument { get; set; }
    }
}