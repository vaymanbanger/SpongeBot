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
using NgSoftware.SpongeBot.Admin.Verifiers.Contracts;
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
            UnitOfWork,
            new GroupAssignmentReadRepository(Context),
            new AssignmentResultReadRepository(Context),
            new AssignmentResultWriteRepository(WriterContext),
            []);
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

    /// <summary>
    /// SetRateAsync должен нормализовать оценку для бинарной шкалы (rate > 2 → 5)
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldNormalizeBinaryScaleTo5()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x => x.RateType = RateType.Binary);
        var learner = entityProvider.Create<Learner>();
        Context.AddRange(groupAssignment, learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await learnerService.SetRateAsync(groupAssignment.Id, learner.Id, 4, CancellationToken.None);

        // Assert
        var result = await Context.Set<AssignmentResult>().FirstOrDefaultAsync(x =>
            x.GroupAssignmentId == groupAssignment.Id && x.LearnerId == learner.Id);
        result.Should().NotBeNull();
        result!.Rate.Should().Be(5);
    }

    /// <summary>
    /// SetRateAsync должен нормализовать оценку для бинарной шкалы (rate &lt;= 2 → 2)
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldNormalizeBinaryScaleTo2()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x => x.RateType = RateType.Binary);
        var learner = entityProvider.Create<Learner>();
        Context.AddRange(groupAssignment, learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await learnerService.SetRateAsync(groupAssignment.Id, learner.Id, 1, CancellationToken.None);

        // Assert
        var result = await Context.Set<AssignmentResult>().FirstOrDefaultAsync(x =>
            x.GroupAssignmentId == groupAssignment.Id && x.LearnerId == learner.Id);
        result.Should().NotBeNull();
        result!.Rate.Should().Be(2);
    }

    /// <summary>
    /// SetRateAsync должен сохранять оценку 1 для пятибалльной шкалы
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldAcceptFivePointScaleRate1()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x => x.RateType = RateType.FivePointScale);
        var learner = entityProvider.Create<Learner>();
        Context.AddRange(groupAssignment, learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await learnerService.SetRateAsync(groupAssignment.Id, learner.Id, 1, CancellationToken.None);

        // Assert
        var result = await Context.Set<AssignmentResult>().FirstOrDefaultAsync(x =>
            x.GroupAssignmentId == groupAssignment.Id && x.LearnerId == learner.Id);
        result.Should().NotBeNull();
        result!.Rate.Should().Be(1);
    }

    /// <summary>
    /// SetRateAsync должен сохранять оценку 3 для пятибалльной шкалы
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldAcceptFivePointScaleRate3()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x => x.RateType = RateType.FivePointScale);
        var learner = entityProvider.Create<Learner>();
        Context.AddRange(groupAssignment, learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await learnerService.SetRateAsync(groupAssignment.Id, learner.Id, 3, CancellationToken.None);

        // Assert
        var result = await Context.Set<AssignmentResult>().FirstOrDefaultAsync(x =>
            x.GroupAssignmentId == groupAssignment.Id && x.LearnerId == learner.Id);
        result.Should().NotBeNull();
        result!.Rate.Should().Be(3);
    }

    /// <summary>
    /// SetRateAsync должен сохранять оценку 5 для пятибалльной шкалы
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldAcceptFivePointScaleRate5()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x => x.RateType = RateType.FivePointScale);
        var learner = entityProvider.Create<Learner>();
        Context.AddRange(groupAssignment, learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await learnerService.SetRateAsync(groupAssignment.Id, learner.Id, 5, CancellationToken.None);

        // Assert
        var result = await Context.Set<AssignmentResult>().FirstOrDefaultAsync(x =>
            x.GroupAssignmentId == groupAssignment.Id && x.LearnerId == learner.Id);
        result.Should().NotBeNull();
        result!.Rate.Should().Be(5);
    }

    /// <summary>
    /// SetRateAsync должен выбрасывать исключение для оценки 0 в пятибалльной шкале
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldThrowForInvalidFivePointScaleRate0()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x => x.RateType = RateType.FivePointScale);
        var learner = entityProvider.Create<Learner>();
        Context.AddRange(groupAssignment, learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => learnerService.SetRateAsync(groupAssignment.Id, learner.Id, 0, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotValidationException>();
    }

    /// <summary>
    /// SetRateAsync должен выбрасывать исключение для оценки 6 в пятибалльной шкале
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldThrowForInvalidFivePointScaleRate6()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x => x.RateType = RateType.FivePointScale);
        var learner = entityProvider.Create<Learner>();
        Context.AddRange(groupAssignment, learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => learnerService.SetRateAsync(groupAssignment.Id, learner.Id, 6, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotValidationException>();
    }

    /// <summary>
    /// SetRateAsync должен выбрасывать исключение для оценки -1 в пятибалльной шкале
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldThrowForInvalidFivePointScaleRateMinus1()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x => x.RateType = RateType.FivePointScale);
        var learner = entityProvider.Create<Learner>();
        Context.AddRange(groupAssignment, learner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var act = () => learnerService.SetRateAsync(groupAssignment.Id, learner.Id, -1, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotValidationException>();
    }

    /// <summary>
    /// SetRateAsync должен обновлять существующий результат вместо создания нового
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldUpdateExistingResult()
    {
        // Arrange
        var groupAssignment = entityProvider.Create<GroupAssignment>(x => x.RateType = RateType.FivePointScale);
        var learner = entityProvider.Create<Learner>();
        var existingResult = new AssignmentResult
        {
            GroupAssignmentId = groupAssignment.Id,
            LearnerId = learner.Id,
            Rate = 2
        };
        Context.AddRange(groupAssignment, learner, existingResult);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await learnerService.SetRateAsync(groupAssignment.Id, learner.Id, 5, CancellationToken.None);

        // Assert
        var results = await Context.Set<AssignmentResult>().Where(x =>
            x.GroupAssignmentId == groupAssignment.Id && x.LearnerId == learner.Id).ToListAsync();
        results.Should().HaveCount(1);
        results[0].Rate.Should().Be(5);
    }

    /// <summary>
    /// SetRateAsync должен выбрасывать исключение для несуществующего GroupAssignment
    /// </summary>
    [Fact]
    public async Task SetRateAsyncShouldThrowForNonExistentGroupAssignment()
    {
        // Arrange
        var nonExistentId = Random.Shared.Next(1000, 2000);

        // Act
        var act = () => learnerService.SetRateAsync(nonExistentId, 1, 5, CancellationToken.None);

        // Assert
        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<GroupAssignment>>();
    }

    /// <summary>
    /// GetPerformanceAsync должен вернуть успеваемость обучающегося
    /// </summary>
    [Fact]
    public async Task GetPerformanceAsyncShouldReturnPerformanceData()
    {
        var verifierId = Guid.NewGuid();
        var verifiers = new List<IVerifier>
        {
            new VerifierStub(verifierId, "Test Verifier", "🔍")
        };
        var localLearnerService = CreateLearnerService(verifiers);

        var group = entityProvider.Create<Group>(x => x.Name = "TestGroup");
        var learner = entityProvider.Create<Learner>(x =>
        {
            x.GroupId = group.Id;
            x.FirstName = "Ivan";
            x.LastName = "Ivanov";
            x.Patronymic = "Ivanovich";
            x.DeletedAt = null;
        });
        var assignment = entityProvider.Create<Assignment>(x => x.Name = "Test Assignment");
        var groupAssignment = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Assignment = assignment;
            x.Order = 1;
            x.RateType = RateType.FivePointScale;
            assignment.VerifierIds = [verifierId];
        });

        group.Learners = [learner];
        group.GroupAssignments = [groupAssignment];
        assignment.GroupAssignments = [groupAssignment];

        Context.AddRange(group, learner, assignment, groupAssignment);
        await Context.SaveChangesAsync();

        var assignmentResult = new AssignmentResult
        {
            LearnerId = learner.Id,
            GroupAssignmentId = groupAssignment.Id,
            Rate = 5,
            VerificationState = $"{verifierId}:Выполнен"
        };
        groupAssignment.Results = [assignmentResult];
        Context.Add(assignmentResult);
        await Context.SaveChangesAsync();

        var result = await localLearnerService.GetPerformanceAsync(learner.Id, group.Id, CancellationToken.None);

        result.LearnerName.Should().Be("Ivanov Ivan Ivanovich");
        result.GroupId.Should().Be(group.Id);
        result.GroupName.Should().Be("TestGroup");
        result.Assignments.Should().HaveCount(1);
        result.Assignments.First().AssignmentName.Should().Be("Test Assignment");
        result.Assignments.First().CurrentRate.Should().Be(5);
        result.Assignments.First().Verifiers.Should().HaveCount(1);
        result.Assignments.First().Verifiers.First().Id.Should().Be(verifierId);
        result.Assignments.First().Verifiers.First().VerificationState.Should().Be(VerificationResultState.Completed);
        result.Assignments.First().Verifiers.First().Color.Should().Be("green");
    }

    /// <summary>
    /// GetPerformanceAsync должен выбросить исключение для несуществующего обучающегося
    /// </summary>
    [Fact]
    public async Task GetPerformanceAsyncShouldThrowForNonExistentLearner()
    {
        var group = entityProvider.Create<Group>();
        Context.Add(group);
        await Context.SaveChangesAsync();

        var act = () => learnerService.GetPerformanceAsync(99999, group.Id, CancellationToken.None);

        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<Learner>>();
    }

    /// <summary>
    /// GetPerformanceAsync должен вернуть пустой список заданий, если их нет
    /// </summary>
    [Fact]
    public async Task GetPerformanceAsyncShouldReturnEmptyAssignments()
    {
        var group = entityProvider.Create<Group>(x => x.Name = "EmptyGroup");
        var learner = entityProvider.Create<Learner>(x =>
        {
            x.FirstName = "John";
            x.LastName = "Doe";
            x.Patronymic = null;
            x.DeletedAt = null;
        });

        Context.AddRange(group, learner);
        await Context.SaveChangesAsync();

        learner.GroupId = group.Id;
        Context.Update(learner);
        await Context.SaveChangesAsync();

        var result = await learnerService.GetPerformanceAsync(learner.Id, group.Id, CancellationToken.None);

        result.LearnerName.Should().Be("Doe John");
        result.Assignments.Should().BeEmpty();
    }

    /// <summary>
    /// GetPerformanceAsync должен корректно маппить состояния верификаторов
    /// </summary>
    [Fact]
    public async Task GetPerformanceAsyncShouldMapVerifierStatesCorrectly()
    {
        var verifierId1 = Guid.NewGuid();
        var verifierId2 = Guid.NewGuid();
        var verifiers = new List<IVerifier>
        {
            new VerifierStub(verifierId1, "Verifier 1", "🔍"),
            new VerifierStub(verifierId2, "Verifier 2", "🔎")
        };
        var localLearnerService = CreateLearnerService(verifiers);

        var group = entityProvider.Create<Group>();
        var learner = entityProvider.Create<Learner>(x =>
        {
            x.GroupId = group.Id;
            x.DeletedAt = null;
        });
        var assignment = entityProvider.Create<Assignment>(x => x.Name = "Multi Verifier Assignment");
        var groupAssignment = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Assignment = assignment;
            x.Order = 1;
            x.RateType = RateType.Binary;
            assignment.VerifierIds = [verifierId1, verifierId2];
        });

        group.Learners = [learner];
        group.GroupAssignments = [groupAssignment];
        assignment.GroupAssignments = [groupAssignment];

        Context.AddRange(group, learner, assignment, groupAssignment);
        await Context.SaveChangesAsync();

        var assignmentResult = new AssignmentResult
        {
            LearnerId = learner.Id,
            GroupAssignmentId = groupAssignment.Id,
            Rate = 5,
            VerificationState = $"{verifierId1}:Выполнен;{verifierId2}:Не пройден"
        };
        groupAssignment.Results = [assignmentResult];
        Context.Add(assignmentResult);
        await Context.SaveChangesAsync();

        var result = await localLearnerService.GetPerformanceAsync(learner.Id, group.Id, CancellationToken.None);

        var verifierStates = result.Assignments.First().Verifiers.ToDictionary(v => v.Id, v => (v.VerificationState, v.Color));
        verifierStates[verifierId1].VerificationState.Should().Be(VerificationResultState.Completed);
        verifierStates[verifierId1].Color.Should().Be("green");
        verifierStates[verifierId2].VerificationState.Should().Be(VerificationResultState.Failed);
        verifierStates[verifierId2].Color.Should().Be("red");
    }

    /// <summary>
    /// GetPerformanceAsync должен выбросить исключение для несуществующей группы
    /// </summary>
    [Fact]
    public async Task GetPerformanceAsyncShouldThrowForNonExistentGroup()
    {
        var learner = entityProvider.Create<Learner>();
        Context.Add(learner);
        await Context.SaveChangesAsync();

        var act = () => learnerService.GetPerformanceAsync(learner.Id, 99999, CancellationToken.None);

        await act.Should().ThrowAsync<SpongeBotNotFoundByIdException<Learner>>();
    }

    /// <summary>
    /// GetPerformanceAsync должен вернуть null для оценки, если результат отсутствует
    /// </summary>
    [Fact]
    public async Task GetPerformanceAsyncShouldReturnNullRateWhenNoResult()
    {
        var verifierId = Guid.NewGuid();
        var verifiers = new List<IVerifier>
        {
            new VerifierStub(verifierId, "Test Verifier", "🔍")
        };
        var localLearnerService = CreateLearnerService(verifiers);

        var group = entityProvider.Create<Group>(x => x.Name = "TestGroup");
        var learner = entityProvider.Create<Learner>(x =>
        {
            x.GroupId = group.Id;
            x.DeletedAt = null;
        });
        var assignment = entityProvider.Create<Assignment>(x => x.Name = "No Result Assignment");
        var groupAssignment = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Assignment = assignment;
            x.Order = 1;
            x.RateType = RateType.FivePointScale;
            assignment.VerifierIds = [verifierId];
        });

        group.Learners = [learner];
        group.GroupAssignments = [groupAssignment];
        assignment.GroupAssignments = [groupAssignment];

        Context.AddRange(group, learner, assignment, groupAssignment);
        await Context.SaveChangesAsync();

        var result = await localLearnerService.GetPerformanceAsync(learner.Id, group.Id, CancellationToken.None);

        result.Assignments.Should().HaveCount(1);
        result.Assignments.First().CurrentRate.Should().BeNull();
    }

    /// <summary>
    /// GetPerformanceAsync должен вернуть несколько заданий
    /// </summary>
    [Fact]
    public async Task GetPerformanceAsyncShouldReturnMultipleAssignments()
    {
        var verifierId = Guid.NewGuid();
        var verifiers = new List<IVerifier>
        {
            new VerifierStub(verifierId, "Verifier", "🔍")
        };
        var localLearnerService = CreateLearnerService(verifiers);

        var group = entityProvider.Create<Group>(x => x.Name = "MultiGroup");
        var learner = entityProvider.Create<Learner>(x =>
        {
            x.GroupId = group.Id;
            x.DeletedAt = null;
        });
        var assignment1 = entityProvider.Create<Assignment>(x =>
        {
            x.Name = "Assignment 1";
            x.VerifierIds = [verifierId];
        });
        var assignment2 = entityProvider.Create<Assignment>(x =>
        {
            x.Name = "Assignment 2";
            x.VerifierIds = [verifierId];
        });
        var groupAssignment1 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment1.Id;
            x.Assignment = assignment1;
            x.Order = 1;
            x.RateType = RateType.FivePointScale;
        });
        var groupAssignment2 = entityProvider.Create<GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment2.Id;
            x.Assignment = assignment2;
            x.Order = 2;
            x.RateType = RateType.Binary;
        });

        group.Learners = [learner];
        group.GroupAssignments = [groupAssignment1, groupAssignment2];
        assignment1.GroupAssignments = [groupAssignment1];
        assignment2.GroupAssignments = [groupAssignment2];

        Context.AddRange(group, learner, assignment1, assignment2, groupAssignment1, groupAssignment2);
        await Context.SaveChangesAsync();

        var result1 = new AssignmentResult
        {
            LearnerId = learner.Id,
            GroupAssignmentId = groupAssignment1.Id,
            Rate = 4,
            VerificationState = $"{verifierId}:Выполнен"
        };
        var result2 = new AssignmentResult
        {
            LearnerId = learner.Id,
            GroupAssignmentId = groupAssignment2.Id,
            Rate = 2,
            VerificationState = $"{verifierId}:Не пройден"
        };
        groupAssignment1.Results = [result1];
        groupAssignment2.Results = [result2];
        Context.AddRange(result1, result2);
        await Context.SaveChangesAsync();

        var result = await localLearnerService.GetPerformanceAsync(learner.Id, group.Id, CancellationToken.None);

        result.Assignments.Should().HaveCount(2);
        result.Assignments.Should().ContainSingle(a => a.AssignmentName == "Assignment 1" && a.CurrentRate == 4);
        result.Assignments.Should().ContainSingle(a => a.AssignmentName == "Assignment 2" && a.CurrentRate == 2);
    }

    private ILearnerService CreateLearnerService(IEnumerable<IVerifier> verifiers)
    {
        var expression = new MapperConfigurationExpression();
        expression.AddProfile<ServiceProfile>();
        var config = new MapperConfiguration(expression, NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();

        return new LearnerService(
            new LearnerReadRepository(Context),
            mapper,
            new LearnerWriteRepository(WriterContext),
            new GroupReadRepository(Context),
            UnitOfWork,
            new GroupAssignmentReadRepository(Context),
            new AssignmentResultReadRepository(Context),
            new AssignmentResultWriteRepository(WriterContext),
            verifiers);
    }

    private record VerifierStub(Guid Id, string Name, string Icon) : IVerifier;
}
