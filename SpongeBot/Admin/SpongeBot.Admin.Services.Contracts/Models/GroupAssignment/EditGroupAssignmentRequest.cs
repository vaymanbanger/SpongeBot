using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment
{
    /// <summary>
    /// Модель редактирования задания группы
    /// </summary>
    public class EditGroupAssignmentRequest
    {
        /// <summary>
        /// Идентификатор задания группы
        /// </summary>
        public int GroupAssignmentId { get; set; }

        /// <summary>
        /// Идентификатор относительного задания группы (опционально)
        /// </summary>
        public int? RelativeGroupAssignmentId { get; set; }

        /// <summary>
        /// Направление вставки (опционально)
        /// </summary>
        public InsertDirection? Direction { get; set; }

        /// <summary>
        /// Цвет колонки в HEX формате
        /// </summary>
        public string ColumnColorHex { get; set; } = string.Empty;

        /// <summary>
        /// Тип оценки
        /// </summary>
        public RateType RateType { get; set; }

        /// <summary>
        /// Дата начала (опционально)
        /// </summary>
        public DateTime? StartDate { get; set; }

        /// <summary>
        /// Дата окончания (опционально)
        /// </summary>
        public DateTime? EndDate { get; set; }
    }
}
