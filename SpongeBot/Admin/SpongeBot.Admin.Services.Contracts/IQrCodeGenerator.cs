namespace NgSoftware.SpongeBot.Admin.Services.Contracts;

/// <summary>
/// Генератор QR-кодов
/// </summary>
public interface IQrCodeGenerator
{
    /// <summary>
    /// Сгенерировать QR-код для заданной строки в формате svg
    /// </summary>
    string GenerateQrSvg(string val);
}
