using Microsoft.AspNetCore.JsonPatch;

namespace ServiceBricks
{
    /// <summary>
    /// This Controller event fires before update.
    /// </summary>
    /// <typeparam name="TDto"></typeparam>
    public partial class ControllerPatchEvent<TDto> : DomainEvent<TDto>
        where TDto : class, IDataTransferObject
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="storageKey"></param>
        /// <param name="patchDocument"></param>
        public ControllerPatchEvent(string storageKey, JsonPatchDocument<TDto> patchDocument) : base()
        {
            StorageKey = storageKey;
            PatchDocument = patchDocument;
        }

        /// <summary>
        /// The storage key.
        /// </summary>
        public virtual string StorageKey { get; set; }

        /// <summary>
        /// The patch document.
        /// </summary>
        public virtual JsonPatchDocument<TDto> PatchDocument { get; set; }
    }
}