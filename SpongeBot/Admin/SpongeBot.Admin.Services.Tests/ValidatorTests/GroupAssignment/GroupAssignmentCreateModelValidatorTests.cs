using Ahatornn.TestGenerator;
using FluentValidation.TestHelper;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Admin.Services.Validation.GroupAssignment;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests.ValidatorTests.GroupAssignment;

/// <summary>
/// Тесты на валидатор <see cref="GroupAssignmentCreateModelValidator"/>
/// </summary>
public class GroupAssignmentCreateModelValidatorTests : SpongeBotContextInMemory
{
    private readonly GroupAssignmentCreateModelValidator validator;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует экземпляр <see cref="GroupAssignmentCreateModelValidatorTests"/>
    /// </summary>
    public GroupAssignmentCreateModelValidatorTests()
    {
        validator = new(
            new GroupReadRepository(Context),
            new AssignmentReadRepository(Context),
            new GroupAssignmentReadRepository(Context));
        entityProvider = TestGeneratorFactory.Create();
        entityProvider.AddPreset<GroupAssignmentCreateModel>(x => x.Color = "#AABBCC");
    }

    /// <summary>
    /// Валидация должна работать
    /// </summary>
    [Fact]
    public async Task ValidationShouldWork()
    {
        // Arrange
        var group = entityProvider.Create<Entities.Group>();
        var assignment = entityProvider.Create<Entities.Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для нулевого GroupId
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForZeroGroupId()
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentCreateModel>(x => x.GroupId = 0);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GroupId);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для несуществующей группы
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForNotFoundGroup()
    {
        // Arrange
        var assignment = entityProvider.Create<Entities.Assignment>();
        Context.AddRange(assignment);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = 99999;
            x.AssignmentId = assignment.Id;
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.GroupId);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для нулевого AssignmentId
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForZeroAssignmentId()
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentCreateModel>(x => x.AssignmentId = 0);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.AssignmentId);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для несуществующего задания
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForNotFoundAssignment()
    {
        // Arrange
        var group = entityProvider.Create<Entities.Group>();
        Context.AddRange(group);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = 99999;
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.AssignmentId);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку, если задание уже добавлено в группу
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForAlreadyAddedAssignment()
    {
        // Arrange
        var group = entityProvider.Create<Entities.Group>();
        var assignment = entityProvider.Create<Entities.Assignment>();
        var groupAssignment = entityProvider.Create<Entities.GroupAssignment>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.Group = group;
            x.Assignment = assignment;
        });
        Context.AddRange(group, assignment, groupAssignment);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.AssignmentId);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для пустого цвета
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForEmptyColor()
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentCreateModel>(x => x.Color = string.Empty);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Color);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для невалидного формата цвета
    /// </summary>
    [Theory]
    [InlineData("ZZZZZZZ")]
    [InlineData("#12345")]
    [InlineData("#12345678")]
    [InlineData("123456")]
    public async Task ValidationShouldThrowForInvalidColorFormat(string color)
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentCreateModel>(x => x.Color = color);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Color);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для некорректного типа оценки
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForInvalidRateType()
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
            x.RateType = (RateType)999);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.RateType);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку, если дата начала позже даты окончания
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForStartDateAfterEndDate()
    {
        // Arrange
        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.StartDate = DateTime.Today.AddDays(1);
            x.EndDate = DateTime.Today.AddDays(-1);
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.StartDate);
    }

    /// <summary>
    /// Валидация должна проходить для null-дат
    /// </summary>
    [Fact]
    public async Task ValidationShouldNotThrowForNullDates()
    {
        // Arrange
        var group = entityProvider.Create<Entities.Group>();
        var assignment = entityProvider.Create<Entities.Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.StartDate = null;
            x.EndDate = null;
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>
    /// Валидация должна проходить для равных дат начала и окончания
    /// </summary>
    [Fact]
    public async Task ValidationShouldNotThrowForEqualDates()
    {
        // Arrange
        var group = entityProvider.Create<Entities.Group>();
        var assignment = entityProvider.Create<Entities.Assignment>();
        Context.AddRange(group, assignment);
        await UnitOfWork.SaveChangesAsync();

        var today = DateTime.Today;
        var model = entityProvider.Create<GroupAssignmentCreateModel>(x =>
        {
            x.GroupId = group.Id;
            x.AssignmentId = assignment.Id;
            x.StartDate = today;
            x.EndDate = today;
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }
}
