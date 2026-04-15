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
        testEntityProvider = TestGeneratorFactory.Create();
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
            testEntityProvider.Create<Learner>(), testEntityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow)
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
            testEntityProvider.Create<Learner>(), testEntityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow)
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
        result.Select(x => x.Id)
            .Should()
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
            testEntityProvider.Create<Learner>(), testEntityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow)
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
            testEntityProvider.Create<Learner>(), testEntityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow)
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

    /// <summary>
    /// GetLearnersWithResultsAsync должен вернуть пустой список
    /// </summary>
    [Fact]
    public async Task GetLearnersWithResultsAsyncShouldBeEmpty()
    {
        // Arrange
        var targetId = Random.Shared.Next();
        Context.AddRange(testEntityProvider.Create<Learner>());
        await Context.SaveChangesAsync();

        // Act
        var result = await learnerReadRepository.GetLearnersWithResultsAsync(targetId, CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// GetLearnersWithResultsAsync должен вернуть учеников с результатами
    /// </summary>
    [Fact]
    public async Task GetLearnersWithResultsAsyncShouldReturnLearnersWithResults()
    {
        // Arrange
        var group = testEntityProvider.Create<Group>();
        var assignment = testEntityProvider.Create<Assignment>();
        var groupAssignment = testEntityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Assignment = assignment;
        });
        var learner = testEntityProvider.Create<Learner>(x => x.GroupId = group.Id);
        var result = testEntityProvider.Create<AssignmentResult>(x =>
        {
            x.LearnerId = learner.Id;
            x.GroupAssignmentId = groupAssignment.Id;
            x.Rate = 5;
        });
        learner.AssignmentResults = [result];
        group.Learners = [learner];
        group.GroupAssignments = [groupAssignment];

        Context.AddRange(group, assignment, groupAssignment, learner, result);
        await Context.SaveChangesAsync();

        // Act
        var learners = await learnerReadRepository.GetLearnersWithResultsAsync(group.Id, CancellationToken.None);

        // Assert
        learners.Should().HaveCount(1);
        learners.First().Id.Should().Be(learner.Id);
        learners.First().Results.Should().HaveCount(1);
        learners.First().Results.First().Rate.Should().Be(5);
    }

    /// <summary>
    /// GetLearnersWithResultsAsync должен вернуть учеников, отсортированных по ФИО
    /// </summary>
    [Fact]
    public async Task GetLearnersWithResultsAsyncShouldReturnSortedByName()
    {
        // Arrange
        var group = testEntityProvider.Create<Group>();
        var learner1 = testEntityProvider.Create<Learner>(x =>
        {
            x.GroupId = group.Id;
            x.LastName = "Иванов";
            x.FirstName = "Иван";
            x.Patronymic = "Иванович";
        });
        var learner2 = testEntityProvider.Create<Learner>(x =>
        {
            x.GroupId = group.Id;
            x.LastName = "Алексеев";
            x.FirstName = "Алексей";
            x.Patronymic = "Алексеевич";
        });
        var learner3 = testEntityProvider.Create<Learner>(x =>
        {
            x.GroupId = group.Id;
            x.LastName = "Борисов";
            x.FirstName = "Борис";
            x.Patronymic = "Борисович";
        });
        group.Learners = [learner1, learner2, learner3];

        Context.AddRange(group, learner1, learner2, learner3);
        await Context.SaveChangesAsync();

        // Act
        var learners = await learnerReadRepository.GetLearnersWithResultsAsync(group.Id, CancellationToken.None);

        // Assert
        learners.Should().HaveCount(3);
        learners.Select(x => x.LastName).Should().BeInAscendingOrder();
        learners.First().LastName.Should().Be("Алексеев");
        learners.ElementAt(1).LastName.Should().Be("Борисов");
        learners.Last().LastName.Should().Be("Иванов");
    }
}
