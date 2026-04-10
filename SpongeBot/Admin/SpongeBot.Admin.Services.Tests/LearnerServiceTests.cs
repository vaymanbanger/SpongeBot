using Ahatornn.TestGenerator;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты на <see cref="LearnerService"/>
/// </summary>
public class LearnerServiceTests : SpongeBotContextInMemory
{
    private readonly ILearnerService learnerService;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="LearnerServiceTests"/>
    /// </summary>
    public LearnerServiceTests()
    {
        var expression = new MapperConfigurationExpression();
        expression.AddProfile<ServiceProfile>();

        var config = new MapperConfiguration(expression, NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        entityProvider = TestGeneratorFactory.Create();
        learnerService = new LearnerService(new LearnerReadRepository(Context),
            mapper,
            new LearnerWriteRepository(WriterContext),
            new GroupReadRepository(Context),
            UnitOfWork);
    }

    /// <summary>
    /// Create должен создать ученика
    /// </summary>
    [Fact]
    public async Task CreateShouldWork()
    {
        // Arrange
        var group = entityProvider.Create<Group>();
        group.Id = Random.Shared.Next();
        var learner = entityProvider.Create<LearnerCreateModel>(x => x.GroupId = group.Id);
        Context.Add(group);
        await Context.SaveChangesAsync();

        // Act
        var result = await learnerService.CreateAsync(learner, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(new { learner.FirstName, learner.LastName, learner.Patronymic });
    }

    /// <summary>
    /// Создание должно бросать исключение для несуществующей группы
    /// </summary>
    [Fact]
    public async Task CreateShouldThrowForNonExistGroup()
    {
        // Arrange
        var request = entityProvider.Create<LearnerCreateModel>(x => x.GroupId = 100);

        // Act
        var act = () => learnerService.CreateAsync(request, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<Group>>();
    }

    /// <summary>
    /// Update должен отредактировать ученика
    /// </summary>
    [Fact]
    public async Task UpdateShouldWork()
    {
        // Arrange
        var learner = entityProvider.Create<Learner>();
        await Context.AddAsync(learner);
        await UnitOfWork.SaveChangesAsync();

        var editLearner = entityProvider.Create<LearnerEditModel>(x =>
        {
            x.Id = learner.Id;
            x.Patronymic = $"Patronymic{Guid.NewGuid()}";
        });

        // Act
        var result = await learnerService.UpdateAsync(editLearner, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(editLearner);
    }

    /// <summary>
    /// Update должен выбросить ошибку о несуществующем Id обучающегося
    /// </summary>
    [Fact]
    public async Task UpdateShouldThrowExceptionByLearnerId()
    {
        // Arrange
        var learner = entityProvider.Create<Learner>();
        await Context.AddAsync(learner);
        await UnitOfWork.SaveChangesAsync();

        var editLearner = entityProvider.Create<LearnerEditModel>();

        // Act
        var result = () => learnerService.UpdateAsync(editLearner, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundByIdException<Learner>>($"*{editLearner.Id}*");
    }

    /// <summary>
    /// GetAllByGroupId должен вернуть список учеников по идентификатору группы
    /// </summary>
    [Fact]
    public async Task GetAllByGroupIdShouldReturnValues()
    {
        // Arrange
        var targetGroupId = Random.Shared.Next();

        var targetLearners = new List<Learner>
        {
            entityProvider.Create<Learner>(x => x.GroupId = targetGroupId),
            entityProvider.Create<Learner>(x => x.GroupId = targetGroupId),
            entityProvider.Create<Learner>(x =>
            {
                x.GroupId = targetGroupId;
                x.DeletedAt = DateTimeOffset.UtcNow;
            }),
        };
        await Context.AddRangeAsync(targetLearners);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await learnerService.GetAllByGroupIdAsync(targetGroupId, CancellationToken.None);

        // Assert
        result.Should()
            .HaveCount(3);
        result.Should()
            .ContainSingle(x => x.Id == targetLearners[0].Id);
        result.Should()
            .ContainSingle(x => x.Id == targetLearners[1].Id);
        result.Should()
            .ContainSingle(x => x.Id == targetLearners[2].Id);
    }

    /// <summary>
    /// GetAllByGroupId должен быть пустым
    /// </summary>
    [Fact]
    public async Task GetAllByGroupIdShouldBeEmpty()
    {
        // Arrange
        var learners = new List<Learner>
        {
            entityProvider.Create<Learner>(),
            entityProvider.Create<Learner>(x => x.DeletedAt = DateTimeOffset.UtcNow),
        };
        await Context.AddRangeAsync(learners);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await learnerService.GetAllByGroupIdAsync(Random.Shared.Next(), CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Delete должен удалить обучающегося
    /// </summary>
    [Fact]
    public async Task DeleteShouldWork()
    {
        // Arrange
        var learner = entityProvider.Create<Learner>();
        await Context.AddAsync(learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await learnerService.DeleteAsync(learner.Id, CancellationToken.None);

        // Assert
        var result = await Context.Set<Learner>().FirstOrDefaultAsync(x => x.Id == learner.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.DeletedAt.Should().NotBeNull();
    }

    /// <summary>
    /// Delete должен выбросить ошибку о несуществующем Id обучающегося
    /// </summary>
    [Fact]
    public async Task DeleteShouldThrowExceptionByLearnerId()
    {
        // Arrange
        var learner = entityProvider.Create<Learner>();
        await Context.AddAsync(learner);
        await UnitOfWork.SaveChangesAsync();

        var targetId = Random.Shared.Next();

        // Act
        var result = () => learnerService.DeleteAsync(targetId, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundByIdException<Learner>>($"*{targetId}*");
    }

    /// <summary>
    /// Recovery должен восстановить обучающегося
    /// </summary>
    [Fact]
    public async Task RecoveryShouldWork()
    {
        // Arrange
        var learner = entityProvider.Create<Learner>();
        await Context.AddAsync(learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await learnerService.RecoverAsync(learner.Id, CancellationToken.None);

        // Assert
        var result = await Context.Set<Learner>().FirstOrDefaultAsync(x => x.Id == learner.Id, CancellationToken.None);
        result.Should().NotBeNull();
        result!.DeletedAt.Should().BeNull();
    }

    /// <summary>
    /// Recovery должен выбросить ошибку о несуществующем Id обучающегося
    /// </summary>
    [Fact]
    public async Task RecoveryShouldThrowExceptionByLearnerId()
    {
        // Arrange
        var learner = entityProvider.Create<Learner>();
        await Context.AddAsync(learner);
        await UnitOfWork.SaveChangesAsync();

        var targetId = learner.Id + 1;

        // Act
        var result = () => learnerService.RecoverAsync(targetId, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundByIdException<Learner>>($"*{targetId}*");
    }
}
