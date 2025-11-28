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
/// Тесты на <see cref="LearnerReadRepository"/>
/// </summary>
public class LearnerReadRepositoryTests : SpongeBotContextInMemory
{
    private readonly ILearnerReadRepository repository;
    private readonly TestEntityProvider entityProvider;
    private readonly Group group; //todo использовать через навигационное свойство

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerReadRepositoryTests"/>
    /// </summary>
    public LearnerReadRepositoryTests()
    {
        repository = new LearnerReadRepository(Context);
        entityProvider = TestGeneratorFactory.Create();
        var ch = 'a';
        group = entityProvider.Create<Group>();
        entityProvider.AddPreset<Learner>(x =>
        {
            x.FirstName = ch.ToString();
            x.LastName = ch.ToString();
            ch++;
            x.Group = group;
        });
    }

    /// <summary>
    /// Получение всех студентов группы должно работать и возвращать всех студентов, включая удалённых
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnWithDeleted()
    {
        // Arrange
        var first = entityProvider.Create<Learner>();
        var deleted = entityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow);
        Context.AddRange(first, deleted, group);
        await Context.SaveChangesAsync();

        // Act
        var result = await repository.GetAll(group.Id, new(), CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo([first, deleted], LearnerEquivalencyOpts);
    }

    /// <summary>
    /// Получение всех студентов группы должно работать и возвращать всех студентов, но не удалённых
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnWithoutDeleted()
    {
        // Arrange
        var first = entityProvider.Create<Learner>();
        var deleted = entityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow);
        Context.AddRange(first, deleted, group);
        await Context.SaveChangesAsync();

        // Act
        var result = await repository.GetAll(group.Id, new(false), CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo([first], LearnerEquivalencyOpts);
    }

    /// <summary>
    /// Получение всех студентов группы должно работать и возвращать всех студентов, но не удалённых
    /// </summary>
    [Fact]
    public async Task GetAllShouldReturnEmpty()
    {
        // Arrange
        var deleted = entityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow);
        Context.AddRange(deleted, group);
        await Context.SaveChangesAsync();

        // Act
        var result = await repository.GetAll(group.Id, new(false), CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Получение студента по идентификатору должно вернуть значение
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnValue()
    {
        // Arrange
        var deleted = entityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow);
        Context.AddRange(deleted, group);
        await Context.SaveChangesAsync();

        // Act
        var result = await repository.GetById(deleted.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(deleted, LearnerEquivalencyOpts);
    }

    /// <summary>
    /// Получение студента по идентификатору должно вернуть null
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnNull()
    {
        // Arrange
        var deleted = entityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow);
        Context.AddRange(deleted, group);
        await Context.SaveChangesAsync();

        // Act
        var result = await repository.GetById(12345, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    private static EquivalencyAssertionOptions<Learner> LearnerEquivalencyOpts(EquivalencyAssertionOptions<Learner> opts)
        => opts.Excluding(x => x.Group);
}
