using Ahatornn.TestGenerator;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging.Abstractions;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests;

/// <summary>
/// Тесты на сервис групп
/// </summary>
public class GroupServiceTests : SpongeBotContextInMemory
{
    private readonly IGroupService groupService;

    /// <summary>
    /// Инициализирует новый экземпляр <see cref="GroupServiceTests"/>
    /// </summary>
    public GroupServiceTests()
    {
        var expression = new MapperConfigurationExpression();
        expression.AddProfile<ServiceProfile>();

        var config = new MapperConfiguration(expression, NullLoggerFactory.Instance);
        var mapper = config.CreateMapper();
        groupService = new GroupService(
            new GroupReadRepository(Context),
            mapper,
            new GroupWriteRepository(WriterContext),
            UnitOfWork,
            new LearnerWriteRepository(WriterContext),
            new AssignmentReadRepository(Context),
            new LearnerReadRepository(Context));
    }

    /// <summary>
    /// RestoreArchiveAsync должен выбросить ошибку о несуществующем Id группы
    /// </summary>
    [Fact]
    public async Task RestoreArchiveAsyncShouldThrowExceptionByGroupId()
    {
        // Act
        var result = () => groupService.RestoreArchiveAsync(0, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundException>();
    }

    /// <summary>
    /// RestoreArchiveAsync должен восстановить архивную группу
    /// </summary>
    [Fact]
    public async Task RestoreArchiveAsyncShouldRestore()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>(x =>
            x.DeletedAt = DateTimeOffset.UtcNow);
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.RestoreArchiveAsync(testGroup.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(testGroup, options => options.ExcludingMissingMembers().Excluding(x => x.ExternalId));
    }

    /// <summary>
    /// GetArchiveByIdAsync должен выбросить ошибку о несуществующем Id группы
    /// </summary>
    [Fact]
    public async Task GetArchiveByIdAsyncShouldThrowExceptionByGroupId()
    {
        // Act
        var result = () => groupService.GetWithArchiveByIdAsync(0, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundException>();
    }


    /// <summary>
    /// GetArchiveByIdAsync должен вернуть значение
    /// </summary>
    [Fact]
    public async Task GetArchiveByIdAsyncShouldReturnValue()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetWithArchiveByIdAsync(testGroup.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(testGroup, options => options.ExcludingMissingMembers().Excluding(x => x.ExternalId));
    }

    /// <summary>
    /// GetByIdAsync должен выбросить ошибку о несуществующем Id группы с мягким удалением
    /// </summary>
    [Fact]
    public async Task GetByIdAsyncShouldThrowExceptionBySoftDelete()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>(x =>
            x.DeletedAt = DateTimeOffset.UtcNow);
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = () => groupService.GetByIdAsync(testGroup.Id, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundException>();
    }

    /// <summary>
    /// GetByIdAsync должен выбросить ошибку о несуществующем Id группы
    /// </summary>
    [Fact]
    public async Task GetByIdAsyncShouldThrowExceptionByGroupId()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = () => groupService.GetByIdAsync(0, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundException>();
    }


    /// <summary>
    /// GetByIdAsync должен вернуть значение
    /// </summary>
    [Fact]
    public async Task GetByIdAsyncShouldReturnValue()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetByIdAsync(testGroup.Id, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(testGroup, options => options.ExcludingMissingMembers().Excluding(x => x.ExternalId));
    }


    /// <summary>
    /// CreateAsync должен создать группу
    /// </summary>
    [Fact]
    public async Task CreateAsyncShouldCreateGroup()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<GroupCreateModel>(x =>
        {
            x.Learners = [
                new LearnerCreateModel { FirstName = "Василий", LastName = "Соболев", Patronymic = "Мерседесович" },
                new LearnerCreateModel { FirstName = "Сашко", LastName = "Соболев", Patronymic = null }
            ];
        });

        // Act
        var result = await groupService.CreateAsync(testGroup, CancellationToken.None);

        // Assert
        result.TelegramChatId.Should().Be(testGroup.TelegramChatId);
        result.Name.Should().Be(testGroup.Name);
    }

    /// <summary>
    /// UpdateAsync должен отредактировать группу
    /// </summary>
    [Fact]
    public async Task UpdateAsyncShouldUpdateGroup()
    {
        // Arrange
        var groupTest = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(groupTest);
        await UnitOfWork.SaveChangesAsync();

        var editGroup = TestEntityProvider.Shared.Create<GroupModel>(x =>
        {
            x.Id = groupTest.Id;
            x.Name = "ИП-21-3";
            x.Description = "Нереальное программирование";
            x.TelegramChatId = 21324;
        });

        // Act
        var result = await groupService.UpdateAsync(editGroup, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(editGroup, opts => opts.Excluding(x => x.ExternalId));
    }

    /// <summary>
    /// UpdateAsync должен выбросить ошибку о несуществующем Id группы
    /// </summary>
    [Fact]
    public async Task UpdateAsyncShouldThrowExceptionByGroupId()
    {
        // Arrange
        var groupTest = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(groupTest);
        await UnitOfWork.SaveChangesAsync();

        var editGroup = TestEntityProvider.Shared.Create<GroupModel>(x =>
        {
            x.Id = 123214;
            x.Name = "ИП-21-3";
            x.Description = "Нереальное программирование";
            x.TelegramChatId = 21324;
        });

        // Act
        var result = () => groupService.UpdateAsync(editGroup, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundException>();
    }

    /// <summary>
    /// UpdateAsync должен выбросить ошибку при попытке изменить название на уже занятое другой группой
    /// </summary>
    [Fact]
    public async Task UpdateAsyncShouldThrowValidationExceptionWhenNameIsTaken()
    {
        // Arrange
        var groupTest1 = TestEntityProvider.Shared.Create<Group>(x =>
            x.Name = "Группа1");

        var groupTest2 = TestEntityProvider.Shared.Create<Group>(x =>
            x.Name = "Группа2");

        await Context.AddRangeAsync(groupTest1, groupTest2);
        await UnitOfWork.SaveChangesAsync();

        var editGroup = TestEntityProvider.Shared.Create<GroupModel>(x =>
        {
            x.Id = groupTest1.Id;
            x.Name = groupTest2.Name;
        });
        // Act
        var result = () => groupService.UpdateAsync(editGroup, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotValidationException>();
    }

    /// <summary>
    /// UpdateAsync не должен выбросить исключение при изменении названия на то же самое (редактирование без изменения имени)
    /// </summary>
    [Fact]
    public async Task UpdateAsyncShouldNotThrowExceptionWhenNameIsSame()
    {
        // Arrange
        var groupTest1 = TestEntityProvider.Shared.Create<Group>(x =>
        {
            x.Name = "Группа1";
            x.Description = "Первая группа";
            x.TelegramChatId = 12345;
        });

        await Context.AddRangeAsync(groupTest1);
        await UnitOfWork.SaveChangesAsync();

        var editGroup = TestEntityProvider.Shared.Create<GroupModel>(x =>
        {
            x.Id = groupTest1.Id;
            x.Name = groupTest1.Name;
            x.Description = "Обновленное описание";
        });

        // Act
        var result = await groupService.UpdateAsync(editGroup, CancellationToken.None);

        // Assert
        result.Name.Should().Be(groupTest1.Name);
        result.Description.Should().Be("Обновленное описание");
        result.Should().BeEquivalentTo(editGroup, opts => opts.Excluding(x => x.ExternalId));
    }

    /// <summary>
    /// GetAllActiveAsync должен вернуть значения
    /// </summary>
    [Fact]
    public async Task GetAllActiveAsyncShouldReturnValues()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        var testGroup1 = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        var testGroup2 = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(testGroup, testGroup1, testGroup2);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetAllActiveAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(g => g.Id != testGroup1.Id);
    }

    /// <summary>
    /// GetAllActiveAsync должен быть пустым
    /// </summary>
    [Fact]
    public async Task GetAllActiveAsyncShouldBeEmpty()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetAllActiveAsync(CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }


    /// <summary>
    /// GetAllArchiveAsync должен вернуть значения
    /// </summary>
    [Fact]
    public async Task GetAllArchiveAsyncShouldReturnValues()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        var testGroup1 = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        var testGroup2 = TestEntityProvider.Shared.Create<Group>(
            x => x.DeletedAt = DateTimeOffset.UtcNow);
        await Context.AddRangeAsync(testGroup, testGroup1, testGroup2);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetAllArchiveAsync(CancellationToken.None);

        // Assert
        result.Should().HaveCount(2);
        result.Should().Contain(g => g.Id != testGroup.Id);
    }

    /// <summary>
    /// GetAllArchiveAsync должен быть пустым
    /// </summary>
    [Fact]
    public async Task GetAllArchiveAsyncShouldBeEmpty()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetAllArchiveAsync(CancellationToken.None);

        // Assert
        result.Should().BeEmpty();
    }

    /// <summary>
    /// DeleteAsync должен удалить группу
    /// </summary>
    [Fact]
    public async Task DeleteAsyncShouldDeleteGroup()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        await groupService.DeleteAsync(testGroup.Id, CancellationToken.None);

        // Assert
        var result = Context.Set<Group>()
            .Single(x => x.Id == testGroup.Id);
        result.DeletedAt.Should().NotBeNull();
    }

    /// <summary>
    /// DeleteAsync должен выбросить ошибку
    /// </summary>
    [Fact]
    public async Task DeleteAsyncShouldThrowException()
    {
        // Arrange
        var groupId = 0;

        // Act
        var result = () => groupService.DeleteAsync(groupId, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundException>();
    }

    /// <summary>
    /// GetGradeSheetByGroupIdAsync должен выбросить ошибку о несуществующем Id группы
    /// </summary>
    [Fact]
    public async Task GetGradeSheetByGroupIdAsyncShouldThrowExceptionByGroupId()
    {
        // Act
        var result = () => groupService.GetGradeSheetByGroupIdAsync(0, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundException>();
    }

    /// <summary>
    /// GetGradeSheetByGroupIdAsync должен вернуть ведомость с данными
    /// </summary>
    [Fact]
    public async Task GetGradeSheetByGroupIdAsyncShouldReturnGradeSheet()
    {
        // Arrange
        var testAssignment = TestEntityProvider.Shared.Create<Assignment>();
        var testGroupAssignment = TestEntityProvider.Shared.Create<GroupAssignment>(x =>
        {
            x.Assignment = testAssignment;
            x.AssignmentId = testAssignment.Id;
            x.Color = "#FF0000";
            x.RateType = RateType.FivePointScale;
            x.StartDate = DateTime.UtcNow;
            x.EndDate = DateTime.UtcNow.AddDays(7);
        });
        var testLearner = TestEntityProvider.Shared.Create<Learner>(x =>
        {
            x.FirstName = "Иван";
            x.LastName = "Иванов";
            x.Patronymic = "Иванович";
        });
        var testResult = TestEntityProvider.Shared.Create<AssignmentResult>(x =>
        {
            x.GroupAssignment = testGroupAssignment;
            x.GroupAssignmentId = testGroupAssignment.Id;
            x.Learner = testLearner;
            x.LearnerId = testLearner.Id;
            x.Rate = 5;
        });
        var testGroup = TestEntityProvider.Shared.Create<Group>(x =>
        {
            x.GroupAssignments = [testGroupAssignment];
            x.Learners = [testLearner];
        });
        testGroupAssignment.GroupId = testGroup.Id;
        testLearner.GroupId = testGroup.Id;

        await Context.AddRangeAsync(testGroup, testAssignment, testGroupAssignment, testLearner, testResult);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetGradeSheetByGroupIdAsync(testGroup.Id, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Assignments.Should().HaveCount(1);
        result.Assignments.First().Name.Should().Be(testAssignment.Name);
        result.Assignments.First().Color.Should().Be("#FF0000");
        result.Learners.Should().HaveCount(1);
        result.Learners.First().FirstName.Should().Be("Иван");
        result.Learners.First().AssignmentResults.Should().ContainKey(testGroupAssignment.Id);
        result.Learners.First().AssignmentResults[testGroupAssignment.Id].Should().Be(5);
    }

    /// <summary>
    /// GetGradeSheetByGroupIdAsync должен вернуть пустую ведомость (нет учеников и заданий)
    /// </summary>
    [Fact]
    public async Task GetGradeSheetByGroupIdAsyncShouldReturnEmptyGradeSheet()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetGradeSheetByGroupIdAsync(testGroup.Id, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Assignments.Should().BeEmpty();
        result.Learners.Should().BeEmpty();
    }

    /// <summary>
    /// GetGradeSheetByExternalIdAsync должен выбросить ошибку о несуществующем ExternalId
    /// </summary>
    [Fact]
    public async Task GetGradeSheetByExternalIdAsyncShouldThrowExceptionByExternalId()
    {
        // Act
        var result = () => groupService.GetGradeSheetByExternalIdAsync(Guid.NewGuid(), CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBotNotFoundException>();
    }

    /// <summary>
    /// GetGradeSheetByExternalIdAsync должен вернуть ведомость по внешнему идентификатору
    /// </summary>
    [Fact]
    public async Task GetGradeSheetByExternalIdAsyncShouldReturnGradeSheet()
    {
        // Arrange
        var externalId = Guid.NewGuid();
        var testLearner = TestEntityProvider.Shared.Create<Learner>();
        var testGroup = TestEntityProvider.Shared.Create<Group>(x =>
        {
            x.ExternalId = externalId;
            x.Learners = [testLearner];
        });
        testLearner.GroupId = testGroup.Id;

        await Context.AddRangeAsync(testGroup, testLearner);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result = await groupService.GetGradeSheetByExternalIdAsync(externalId, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Learners.Should().HaveCount(1);
    }
}
