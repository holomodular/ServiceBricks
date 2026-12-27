namespace ServiceBricks
{
    /// <summary>
    /// This Controller event fires before create.
    /// </summary>
    /// <typeparam name="TDto"></typeparam>
    public partial class ControllerCreateEvent<TDto> : DomainEvent<TDto>
        where TDto : IDataTransferObject
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dto"></param>
        public ControllerCreateEvent(TDto dto) : base()
        {
            DomainObject = dto;           
        }
    }
}