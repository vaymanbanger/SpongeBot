using Ahatornn.TestGenerator;
using FluentValidation.TestHelper;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Validation;
using NgSoftware.SpongeBot.Context.Entities.Contracts;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests.ValidatorTests.Group;

/// <summary>
/// Тесты на валидатор <see cref="GroupModelValidatorTests"/>
/// </summary>
public class GroupModelValidatorTests : SpongeBotContextInMemory
{
    private readonly GroupModelValidator validator;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует экземпляр <see cref="GroupModelValidatorTests"/>
    /// </summary>
    public GroupModelValidatorTests()
    {
        validator = new(new GroupReadRepository(Context));
        entityProvider = TestGeneratorFactory.Create();
        entityProvider.AddPreset<GroupModel>();
    }

    /// <summary>
    /// Валидация должна работать
    /// </summary>
    [Fact]
    public async Task ValidationShouldWork()
    {
        // Arrange
        var existing = entityProvider.Create<Entities.Group>();
        Context.AddRange(existing);
        await UnitOfWork.SaveChangesAsync();
        var model = entityProvider.Create<GroupModel>(x => x.Id = existing.Id);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>
    /// Валидация должна работать при изменении названия на незанятое
    /// </summary>
    [Fact]
    public async Task ValidationShouldWorkWhenChangingToUniqueName()
    {
        // Arrange
        var existing = entityProvider.Create<Entities.Group>();
        Context.AddRange(existing);
        await UnitOfWork.SaveChangesAsync();
        var model = entityProvider.Create<GroupModel>(x =>
        {
            x.Id = existing.Id;
            x.Name = "Новое уникальное название";
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>
    /// Валидация должна работать при сохранении текущего названия
    /// </summary>
    [Fact]
    public async Task ValidationShouldWorkWhenKeepingSameName()
    {
        // Arrange
        var existing = entityProvider.Create<Entities.Group>();
        Context.AddRange(existing);
        await UnitOfWork.SaveChangesAsync();
        var model = entityProvider.Create<GroupModel>(x =>
        {
            x.Id = existing.Id;
            x.Name = existing.Name; // То же самое название
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для повторяющегося названия группы
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForExistingName()
    {
        // Arrange
        var existing1 = entityProvider.Create<Entities.Group>();
        var existing2 = entityProvider.Create<Entities.Group>();
        Context.AddRange(existing1, existing2);
        await UnitOfWork.SaveChangesAsync();
        var model = entityProvider.Create<GroupModel>(x =>
        {
            x.Id = existing1.Id;
            x.Name = existing2.Name; // Название другой существующей записи
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для пустого названия группы
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForEmptyName()
    {
        // Arrange
        var model = entityProvider.Create<GroupModel>(x => x.Name = string.Empty);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для слишком длинного названия группы
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForLongName()
    {
        // Arrange
        var model = entityProvider.Create<GroupModel>(x =>
            x.Name = new string('a', EntityConstants.ShortLength + 1));

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для слишком длинного описания
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForLongDescription()
    {
        // Arrange
        var model = entityProvider.Create<GroupModel>(x =>
            x.Description = new string('a', EntityConstants.LongLength + 1));

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }
}
