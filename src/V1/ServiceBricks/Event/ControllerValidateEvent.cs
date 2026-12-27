namespace ServiceBricks
{
    /// <summary>
    /// This Controller event fires for validation.
    /// </summary>
    /// <typeparam name="TDto"></typeparam>
    public partial class ControllerValidateEvent<TDto> : DomainEvent<TDto>
        where TDto : IDataTransferObject
    {
        /// <summary>
        /// Constructor
        /// </summary>
        /// <param name="dto"></param>
        public ControllerValidateEvent(TDto dto) : base()
        {
            DomainObject = dto;
        }
    }
}