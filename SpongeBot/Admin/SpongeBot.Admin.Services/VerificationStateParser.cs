using NgSoftware.SpongeBot.Admin.Entities;

namespace NgSoftware.SpongeBot.Admin.Services;

/// <summary>
/// Парсер состояния верификации из формата "guid:state;guid:state"
/// </summary>
internal static class VerificationStateParser
{
    /// <summary>
    /// Получает состояние верификации для указанного верифаера
    /// </summary>
    public static VerificationResultState Parse(string? verificationState, Guid verifierId)
    {
        if (string.IsNullOrEmpty(verificationState))
        {
            return VerificationResultState.Unknown;
        }

        var states = verificationState.Split(';', StringSplitOptions.RemoveEmptyEntries);
        foreach (var state in states)
        {
            var parts = state.Split(':');
            if (parts.Length == 2 && Guid.TryParse(parts[0], out var id) && id == verifierId)
            {
                return parts[1] switch
                {
                    "Выполнен" => VerificationResultState.Completed,
                    "Не пройден" => VerificationResultState.Failed,
                    "В процессе" => VerificationResultState.InProgress,
                    _ => VerificationResultState.Unknown
                };
            }
        }

        return VerificationResultState.Unknown;
    }

    /// <summary>
    /// Получает цвет для отображения состояния
    /// </summary>
    public static string GetColor(VerificationResultState state)
    {
        return state switch
        {
            VerificationResultState.Completed => "green",
            VerificationResultState.Failed => "red",
            VerificationResultState.InProgress => "yellow",
            _ => "gray"
        };
    }
}
