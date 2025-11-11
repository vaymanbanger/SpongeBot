using Ahatornn.TestGenerator;
using FluentAssertions;
using FluentAssertions.Equivalency;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.Contracts.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Context.Tests;
using Xunit;

namespace NgSoftware.SpongeBot.Admin.Repositories.Tests;

/// <summary>
/// Тесты на <see cref="AddGroupRequestReadRepository"/>
/// </summary>
public class AddGroupRequestReadRepositoryTests : SpongeBotContextInMemory
{
    private readonly IAddGroupRequestReadRepository repository;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="AddGroupRequestReadRepositoryTests"/>
    /// </summary>
    public AddGroupRequestReadRepositoryTests()
    {
        repository = new AddGroupRequestReadRepository(Context);
        entityProvider = TestGeneratorFactory.Create();
    }

    /// <summary>
    /// Получение всех запросов должно возвращать значения
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnValues()
    {
        // Arrange
        var first = entityProvider.Create<AddGroupRequest>(x => x.Name = "a");
        var second = entityProvider.Create<AddGroupRequest>(x => x.Name = "b");
        var deleted = entityProvider.Create<AddGroupRequest>(x => x.DeletedAt = DateTimeOffset.Now);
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
        var deleted = entityProvider.Create<AddGroupRequest>(x => x.DeletedAt = DateTimeOffset.Now);
        Context.AddRange(deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetAll(CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Получение запросов по названию группы должно возвращать значения
    /// </summary>
    [Fact]
    public async Task GetByNameReturnValues()
    {
        // Arrange
        var first = entityProvider.Create<AddGroupRequest>(x => x.Name = "aaa");
        var second = entityProvider.Create<AddGroupRequest>(x => x.Name = "bbb");
        var deleted = entityProvider.Create<AddGroupRequest>(x =>
        {
            x.DeletedAt = DateTimeOffset.Now;
            x.Name = "aaa";
        });
        Context.AddRange(first, second, deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetByName("aaa", CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo([first], TableModelEquivalencyOpts);
    }

    /// <summary>
    /// Получение запросов по имени должно возвращать пустую коллекцию
    /// </summary>
    [Fact]
    public async Task GetByNameShouldReturnEmpty()
    {
        // Arrange
        var deleted = entityProvider.Create<AddGroupRequest>(x =>
        {
            x.Name = "aaa";
            x.DeletedAt = DateTimeOffset.Now;
        });
        Context.AddRange(deleted);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await repository.GetByName("aaa", CancellationToken.None);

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
        var first = entityProvider.Create<AddGroupRequest>(x => x.Id = 1);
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
        var first = entityProvider.Create<AddGroupRequest>(x => x.Id = 1);
        var deleted = entityProvider.Create<AddGroupRequest>(x =>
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

    private static EquivalencyAssertionOptions<AddGroupRequest> TableModelEquivalencyOpts(EquivalencyAssertionOptions<AddGroupRequest> opts)
        => opts
            .WithStrictOrdering()
            .Excluding(x => x.Learners)
            .Excluding(x => x.TelegramChatId)
            .Excluding(x => x.DeletedAt);
}
