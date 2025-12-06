using Ahatornn.TestGenerator;
using FluentAssertions;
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
    private readonly ILearnerReadRepository learnerReadRepository;
    private readonly TestEntityProvider testEntityProvider;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerReadRepositoryTests"/>
    /// </summary>
    public LearnerReadRepositoryTests()
    {
        learnerReadRepository = new LearnerReadRepository(Context);
        testEntityProvider = TestEntityProvider.Shared;
    }

    /// <summary>
    /// GetAllByGroupId должен вернуть пустой список
    /// </summary>
    [Fact]
    public async Task GetAllByGroupIdShouldBeEmpty()
    {
        // Arrange
        var targetId = Random.Shared.Next();
        var learners = new List<Learner>
        {
            testEntityProvider.Create<Learner>(),
            testEntityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow)
        };
        Context.AddRange(learners);
        await Context.SaveChangesAsync();

        // Act
        var result = await learnerReadRepository.GetAllByGroupIdAsync(targetId, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// GetAllByGroupId должен вернуть список учеников
    /// </summary>
    [Fact]
    public async Task GetAllByGroupIdShouldReturnValue()
    {
        // Arrange
        var targetId = Random.Shared.Next();
        var targetList = new List<Learner>
        {
            testEntityProvider.Create<Learner>(x => x.GroupId = targetId),
            testEntityProvider.Create<Learner>(x =>
            {
                x.GroupId = targetId;
                x.DeletedAt = DateTimeOffset.UtcNow;
            })
        };
        var other = new List<Learner>
        {
            testEntityProvider.Create<Learner>(),
            testEntityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow)
        };
        Context.AddRange(targetList);
        Context.AddRange(other);
        await Context.SaveChangesAsync();

        // Act
        var result = await learnerReadRepository.GetAllByGroupIdAsync(targetId, CancellationToken.None);

        // Assert
        result.Should()
            .NotBeEmpty()
            .And.HaveCount(2)
            .And.BeEquivalentTo(targetList);
    }

    /// <summary>
    /// GetAllByGroupId должен вернуть список учеников отсортированных по фамилии
    /// </summary>
    [Fact]
    public async Task GetAllByGroupIdShouldReturnOrderedValue()
    {
        // Arrange
        var targetId = Random.Shared.Next();
        var targetList = new List<Learner>
        {
            testEntityProvider.Create<Learner>(x =>
            {
                x.GroupId = targetId;
                x.LastName = "А";
            }),
            testEntityProvider.Create<Learner>(x =>
            {
                x.LastName = "Б";
                x.GroupId = targetId;
                x.DeletedAt = DateTimeOffset.UtcNow;
            }),
            testEntityProvider.Create<Learner>(x =>
            {
                x.GroupId = targetId;
                x.LastName = "В";
            })
        };
        Context.AddRange(targetList);
        await Context.SaveChangesAsync();

        // Act
        var result = await learnerReadRepository.GetAllByGroupIdAsync(targetId, CancellationToken.None);

        // Assert
        result.Should()
            .NotBeEmpty()
            .And.HaveCount(3);
        result.Select(x => x.Id).Should()
            .ContainInOrder(targetList.Select(x => x.Id));
    }

    /// <summary>
    /// GetById должен вернуть null
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnNull()
    {
        // Arrange
        var targetId = Random.Shared.Next();
        var learners = new List<Learner>
        {
            testEntityProvider.Create<Learner>(),
            testEntityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow)
        };
        Context.AddRange(learners);
        await Context.SaveChangesAsync();

        // Act
        var result = await learnerReadRepository.GetByIdAsync(targetId, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }

    /// <summary>
    /// GetById должен вернуть ученика
    /// </summary>
    [Fact]
    public async Task GetByIdShouldReturnValue()
    {
        // Arrange
        var target = testEntityProvider.Create<Learner>();
        var other = new List<Learner>
        {
            testEntityProvider.Create<Learner>(),
            testEntityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow)
        };
        Context.Add(target);
        Context.AddRange(other);
        await Context.SaveChangesAsync();

        // Act
        var result = await learnerReadRepository.GetByIdAsync(target.Id, CancellationToken.None);

        // Assert
        result.Should()
            .NotBeNull()
            .And.BeEquivalentTo(target);
    }
}
