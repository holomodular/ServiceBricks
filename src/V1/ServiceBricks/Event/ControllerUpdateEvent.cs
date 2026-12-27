namespace ServiceBricks
{
    /// <summary>
    /// This Controller event fires before update.
    /// </summary>
    /// <typeparam name="TDto"></typeparam>
    public partial class ControllerUpdateEvent<TDto> : DomainEvent<TDto>
        where TDto : IDataTransferObject
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dto"></param>
        public ControllerUpdateEvent(TDto dto) : base()
        {
            DomainObject = dto;
        }
    }
}