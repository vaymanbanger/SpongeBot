using FluentAssertions;
using NgSoftware.SpongeBot.Admin.Services.Contracts;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты на сервис парсера
/// </summary>
public class ParserServiceTests
{
    private readonly IParserService parserService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="ParserServiceTests"/>
    /// </summary>
    public ParserServiceTests()
    {
        parserService = new ParserService();
    }

    /// <summary>
    /// ParseLearners должен вернуть значение
    /// </summary>
    [Fact]
    public void ParseLearnersShouldReturnValue()
    {
        // Arrange
        var input = "Колобов Виктор Алексеевич\nБердников Вадим\nАбдулгаджиев Насрудин Магомедович";

        // Act
        var result = parserService.ParseLearners(input);

        // Assert
        result.Should().HaveCount(3);
        result.Select(l => l.LastName).Should().Equal("Колобов", "Бердников", "Абдулгаджиев");
    }


    /// <summary>
    /// ParseLearners должен вернуть значение
    /// </summary>
    [Fact]
    public void ParseLearnersShouldBeEmpty()
    {
        // Arrange
        var input = "Колоб\nПетуши\nЯглут Крутой Парень Вообще";

        // Act
        var result = parserService.ParseLearners(input);

        // Assert
        result.Should().BeEmpty();
    }
}
