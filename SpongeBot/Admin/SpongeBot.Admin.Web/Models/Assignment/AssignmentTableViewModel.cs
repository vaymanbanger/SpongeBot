using NgSoftware.SpongeBot.Admin.Web.Models.Verifier;

namespace NgSoftware.SpongeBot.Admin.Web.Models.Assignment;

/// <summary>
/// Модель представления задания, нужный для отображения списком
/// </summary>
public class AssignmentTableViewModel : AssignmentBaseViewModel
{
    /// <summary>
    /// Идентификатор
    /// </summary>
    public int Id { get; set; }

    /// <summary>
    /// Список верифаеров, привязанных к заданию
    /// </summary>
    public List<VerifierViewModel> Verifiers { get; set; } = new();

    /// <summary>
    /// Список идентификаторов верифаеров, полученных из сервиса
    /// </summary>
    public List<Guid> VerifierIds { get; set; } = new();
}
