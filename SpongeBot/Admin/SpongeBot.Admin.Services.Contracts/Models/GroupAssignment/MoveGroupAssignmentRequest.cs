namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment
{
    /// <summary>
    /// Модель перемещения задания группы
    /// </summary>
    public class MoveGroupAssignmentRequest
    {
        /// <summary>
        /// Идентификатор задания группы
        /// </summary>
        public int GroupAssignmentId { get; set; }

        /// <summary>
        /// Идентификатор относительного задания группы
        /// </summary>
        public int RelativeGroupAssignmentId { get; set; }

        /// <summary>
        /// Направление вставки
        /// </summary>
        public InsertDirection Direction { get; set; }
    }
}
