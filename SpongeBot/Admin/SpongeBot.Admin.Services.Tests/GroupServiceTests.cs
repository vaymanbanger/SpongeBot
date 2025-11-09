using Ahatornn.TestGenerator;
using AutoMapper;
using FluentAssertions;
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
        var config = new MapperConfiguration(opts =>
        {
            opts.AddProfile<ServiceProfile>();
        });
        var mapper = config.CreateMapper();
        groupService = new GroupService(new GroupReadRepository(Context), mapper,
            new GroupWriteRepository(WriterContext),
            UnitOfWork);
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
        var result= () => groupService.GetByIdAsync(testGroup.Id, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBobNotFoundException>();
    }

    /// <summary>
    /// GetByIdAsync олжен выбросить ошибку о несуществующем Id группы
    /// </summary>
    [Fact]
    public async Task GetByIdAsyncShouldThrowExceptionByGroupId()
    {
        // Arrange
        var testGroup = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(testGroup);
        await UnitOfWork.SaveChangesAsync();

        // Act
        var result= () => groupService.GetByIdAsync(0, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBobNotFoundException>();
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
        result.Should().BeEquivalentTo(testGroup, options => options.ExcludingMissingMembers());
    }


    /// <summary>
    /// CreateAsync должен создать группу
    /// </summary>
    [Fact]
    public async Task CreateAsyncShouldCreateGroup()
    {
        // Arrange
        var learner = TestEntityProvider.Shared.Create<LearnerCreateModel>();
        await Context.AddRangeAsync(learner);
        await UnitOfWork.SaveChangesAsync();
        var testGroup = TestEntityProvider.Shared.Create<GroupCreateModel>(x =>
        {
            x.Learners = [learner];
        });

        // Act
        var result = await groupService.CreateAsync(testGroup, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(testGroup, options => options.Excluding(x => x.Learners));
    }

    /// <summary>
    /// UpdateAsync должен отредактировать группу
    /// </summary>
    [Fact]
    public async Task UpdateAsyncShouldUpdateGroup()
    {
        // Arrange
        var learner = TestEntityProvider.Shared.Create<LearnerCreateModel>();
        var groupTest = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(groupTest, learner);
        await UnitOfWork.SaveChangesAsync();

        var editGroup = TestEntityProvider.Shared.Create<GroupCreateModel>(x =>
        {
            x.Name = "ИП-21-3";
            x.Description = "Нереальное программирование";
            x.TelegramChatId = 21324;
            x.Learners = [learner];
        });

        // Act
        var result = await groupService.UpdateAsync(groupTest.Id, editGroup, CancellationToken.None);

        // Assert
        result.Should().BeEquivalentTo(editGroup, options => options.Excluding(x => x.Learners));
    }

    /// <summary>
    /// UpdateAsync должен выбросить ошибку о несуществующем Id документа
    /// </summary>
    [Fact]
    public async Task UpdateAsyncShouldThrowExceptionByGroupId()
    {
        // Arrange
        var learner = TestEntityProvider.Shared.Create<LearnerCreateModel>();
        var groupTest = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(groupTest, learner);
        await UnitOfWork.SaveChangesAsync();

        var editGroup = TestEntityProvider.Shared.Create<GroupCreateModel>(x =>
        {
            x.Name = "ИП-21-3";
            x.Description = "Нереальное программирование";
            x.TelegramChatId = 21324;
            x.Learners = [learner];
        });

        // Act
        var result = () => groupService.UpdateAsync(0, editGroup, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBobNotFoundException>();
    }


    /// <summary>
    /// EditAsync должен выбросить ошибку о несуществующем Id группы
    /// </summary>
    [Fact]
    public async Task EditAsyncShouldThrowExceptionByDocumentId()
    {
        // Arrange
        var learner = TestEntityProvider.Shared.Create<LearnerCreateModel>();
        var groupTest = TestEntityProvider.Shared.Create<Group>();
        await Context.AddRangeAsync(groupTest, learner);
        await UnitOfWork.SaveChangesAsync();

        var editGroup = TestEntityProvider.Shared.Create<GroupCreateModel>(x =>
        {
            x.Name = "ИП-21-3";
            x.Description = "Нереальное программирование против петушов";
            x.TelegramChatId = 21324;
            x.Learners = [learner];
        });

        // Act
        var result = () => groupService.UpdateAsync(0, editGroup, CancellationToken.None);

        // Assert
        await result.Should().ThrowAsync<SpongeBobNotFoundException>();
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
}
