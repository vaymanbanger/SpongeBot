using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment
{
    /// <summary>
    /// Модель добавления задания в группу
    /// </summary>
    public class AddGroupAssignmentRequest
    {
        /// <summary>
        /// Идентификатор группы
        /// </summary>
        public int GroupId { get; set; }

        /// <summary>
        /// Идентификатор задания
        /// </summary>
        public int AssignmentId { get; set; }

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
    }
}
