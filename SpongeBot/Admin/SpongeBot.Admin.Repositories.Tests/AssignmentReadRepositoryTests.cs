using Ahatornn.TestGenerator;
using FluentAssertions;
using FluentAssertions.Equivalency;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.Models.Assignment;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Context.Tests;
using Xunit;

namespace NgSoftware.SpongeBot.Admin.Repositories.Tests;

/// <summary>
/// Тесты на <see cref="AssignmentReadRepositoryTests"/>
/// </summary>
public class AssignmentReadRepositoryTests : SpongeBotContextInMemory
{
    private readonly IAssignmentReadRepository repository;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AssignmentReadRepositoryTests"/>
    /// </summary>
    public AssignmentReadRepositoryTests()
    {
        repository = new AssignmentReadRepository(Context);
        entityProvider = TestGeneratorFactory.Create();
    }

    /// <summary>
    /// Получение всех запросов должно возвращать значения
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnValues()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>(x => x.Name = "aaaa");
        var second = entityProvider.Create<Assignment>(x => x.Name = "b");
        var deleted = entityProvider.Create<Assignment>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(first, second, deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetAll(CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo([first, second], TableModelEquivalencyOpts);
    }

    /// <summary>
    /// Получение всех запросов должно возвращать пустую коллекцию
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnEmpty()
    {
        // Arrange
        var deleted = entityProvider.Create<Assignment>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetAll(CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Получение запроса по идентификатору должно возвращать значение
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnValue()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>(x => x.Id = 1);
        Context.AddRange(first);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetById(first.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(first);
    }

    /// <summary>
    /// Получение запроса по идентификатору должно возвращать null
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnNull()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>(x => x.Id = 1);
        var deleted = entityProvider.Create<Assignment>(x =>
        {
            x.DeletedAt = DateTimeOffset.Now;
            x.Id = 8;
        });
        Context.AddRange(first, deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetById(deleted.Id, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// GetByNameAndStatus должен вернуть значение
    /// </summary>
    [Fact]
    public async Task GetByNameAndStatusShouldReturnValue()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>(x =>
        {
            x.Name = "ddd";
            x.DeletedAt = DateTimeOffset.Now;
        });
        var second = entityProvider.Create<Assignment>(x =>
        {
            x.Name = "dddd";
            x.DeletedAt = DateTimeOffset.Now;
        });
        Context.AddRange(first, second);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetByNameAndStatus(new AssignmentFilter
        { Name = "ddd", WithDeleted = true }, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo([first, second], TableModelEquivalencyOpts);
    }

    /// <summary>
    /// GetByNameAndStatus должен возвращать пустую коллекцию
    /// </summary>
    [Fact]
    public async Task GetByNameAndStatusShouldReturnEmpty()
    {
        // Arrange
        var first = entityProvider.Create<Assignment>(x =>
        {
            x.Name = "ddd";
            x.DeletedAt = DateTimeOffset.Now;
        });
        var second = entityProvider.Create<Assignment>(x =>
        {
            x.Name = "dddd";
            x.DeletedAt = DateTimeOffset.Now;
        });
        Context.AddRange(first, second);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetByNameAndStatus(new AssignmentFilter
        { Name = "ddd", WithDeleted = false }, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    private static EquivalencyAssertionOptions<Assignment> TableModelEquivalencyOpts(EquivalencyAssertionOptions<Assignment> opts)
        => opts
            .WithStrictOrdering()
            .Excluding(x => x.Checklist)
            .Excluding(x => x.Picture)
            .Excluding(x => x.WorkDays)
            .Excluding(x => x.TelegramPresenter)
            .Excluding(x => x.DeletedAt);
}
