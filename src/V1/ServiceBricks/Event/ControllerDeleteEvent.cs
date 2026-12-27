namespace ServiceBricks
{
    /// <summary>
    /// This Controller event fires before delete.
    /// </summary>
    /// <typeparam name="TDomain"></typeparam>
    public partial class ControllerDeleteEvent<TDto> : DomainEvent<TDto>
        where TDto : IDataTransferObject
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dto"></param>
        public ControllerDeleteEvent(string storageKey) : base()
        {
            StorageKey = storageKey;
        }


        /// <summary>
        /// The storage key.
        /// </summary>
        public virtual string StorageKey { get; set; }
    }
}