namespace ServiceBricks
{
    /// <summary>
    /// This Controller event fires before get.
    /// </summary>
    /// <typeparam name="TDomainObject"></typeparam>
    public partial class ControllerGetEvent<TDto> : DomainEvent<TDto>
        where TDto : IDataTransferObject
    {
        /// <summary>
        /// Constructor.
        /// </summary>
        /// <param name="storageKey"></param>
        public ControllerGetEvent(string storageKey) : base()
        {
            StorageKey = storageKey;            
        }

        /// <summary>
        /// The storage key.
        /// </summary>
        public virtual string StorageKey { get; set; }
    }
}