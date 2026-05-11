using Ahatornn.TestGenerator;
using FluentValidation.TestHelper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Services.Validation.GroupAssignment;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests.ValidatorTests.GroupAssignment;

/// <summary>
/// Тесты на валидатор <see cref="GroupAssignmentStartModelValidator"/>
/// </summary>
public class GroupAssignmentStartModelValidatorTests : SpongeBotContextInMemory
{
    private readonly GroupAssignmentStartModelValidator validator;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует экземпляр <see cref="GroupAssignmentStartModelValidatorTests"/>
    /// </summary>
    public GroupAssignmentStartModelValidatorTests()
    {
        validator = new(new GroupAssignmentReadRepository(Context));
        entityProvider = TestGeneratorFactory.Create();
    }

    /// <summary>
    /// Валидация должна работать
    /// </summary>
    [Fact]
    public async Task ValidationShouldWork()
    {
        // Arrange
        var group = entityProvider.Create<Entities.Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<Entities.GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentStartModel>(x =>
        {
            x.GroupAssignmentId = ga.Id;
            x.StartDate = DateTime.Today;
            x.EndDate = DateTime.Today.AddDays(7);
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для нулевого GroupAssignmentId
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForZeroGroupAssignmentId()
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentStartModel>(x => x.GroupAssignmentId = 0);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GroupAssignmentId);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для несуществующего GroupAssignment
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForNotFoundGroupAssignment()
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentStartModel>(x => x.GroupAssignmentId = 99999);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GroupAssignmentId);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку, если дата начала позже даты окончания
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForStartDateAfterEndDate()
    {
        // Arrange
        var group = entityProvider.Create<Entities.Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<Entities.GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentStartModel>(x =>
        {
            x.GroupAssignmentId = ga.Id;
            x.StartDate = DateTimeOffset.UtcNow.AddDays(7);
            x.EndDate = DateTimeOffset.UtcNow;
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.StartDate);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку, если задание уже запущено
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForAlreadyStartedAssignment()
    {
        // Arrange
        var group = entityProvider.Create<Entities.Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<Entities.GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.StartDate = DateTimeOffset.UtcNow;
            x.EndDate = DateTimeOffset.UtcNow.AddDays(7);
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentStartModel>(x =>
        {
            x.GroupAssignmentId = ga.Id;
            x.StartDate = DateTimeOffset.UtcNow;
            x.EndDate = DateTimeOffset.UtcNow.AddDays(7);
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GroupAssignmentId);
    }

    /// <summary>
    /// Валидация должна проходить для равных дат начала и окончания
    /// </summary>
    [Fact]
    public async Task ValidationShouldNotThrowForEqualDates()
    {
        // Arrange
        var group = entityProvider.Create<Entities.Group>();
        var assignment = entityProvider.Create<Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var ga = entityProvider.Create<Entities.GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
        });
        Context.Add(ga);
        await UnitOfWork.SaveChangesAsync();

        var now = DateTimeOffset.UtcNow;
        var model = entityProvider.Create<GroupAssignmentStartModel>(x =>
        {
            x.GroupAssignmentId = ga.Id;
            x.StartDate = now;
            x.EndDate = now;
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
