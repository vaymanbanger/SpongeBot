using NgSoftware.SpongeBot.Admin.Services.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты для <see cref="QrCodeGenerator"/>
/// </summary>
public class QrCodeGeneratorTests
{
    private readonly IQrCodeGenerator generator = new QrCodeGenerator();

    /// <summary>
    /// Генерация qr-кода в svg должна возвращать правильный svg
    /// </summary>
    [Fact]
    public Task GenerateQrCodeSvgShouldWork()
    {
        // Arrange
        const string toEncode = "https://google.com/";

        // Act
        var svg = generator.GenerateQrSvg(toEncode);

        // Assert
        return Verify(svg);
    }
}
