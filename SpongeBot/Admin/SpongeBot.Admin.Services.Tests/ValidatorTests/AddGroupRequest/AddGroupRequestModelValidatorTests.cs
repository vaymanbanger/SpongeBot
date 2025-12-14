using Ahatornn.TestGenerator;
using FluentValidation.TestHelper;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.AddGroupRequest;
using NgSoftware.SpongeBot.Admin.Services.Validation;
using NgSoftware.SpongeBot.Admin.Services.Validation.AddGroupRequest;
using NgSoftware.SpongeBot.Context.Entities.Contracts;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests.ValidatorTests.AddGroupRequest;

/// <summary>
/// Тесты на валидатор <see cref="AddGroupRequestModelValidator"/>
/// </summary>
public class AddGroupRequestModelValidatorTests : SpongeBotContextInMemory
{
    private readonly AddGroupRequestModelValidator validator;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует экземпляр <see cref="AddGroupRequestModelValidatorTests"/>
    /// </summary>
    public AddGroupRequestModelValidatorTests()
    {
        validator = new(new AddGroupRequestReadRepository(Context));
        entityProvider = TestGeneratorFactory.Create();
        entityProvider.AddPreset<AddGroupRequestModel>(x => x.Learners = string.Empty);
    }

    /// <summary>
    /// Валидация должна работать
    /// </summary>
    [Fact]
    public async Task ValidationShouldWork()
    {
        // Arrange
        var existing = entityProvider.Create<Entities.AddGroupRequest>();
        Context.AddRange(existing);
        await UnitOfWork.SaveChangesAsync();
        var model = entityProvider.Create<AddGroupRequestModel>(x => x.Id = existing.Id);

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
        var existing = entityProvider.Create<Entities.AddGroupRequest>();
        Context.AddRange(existing);
        await UnitOfWork.SaveChangesAsync();
        var model = entityProvider.Create<AddGroupRequestModel>(x =>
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
        var existing = entityProvider.Create<Entities.AddGroupRequest>();
        Context.AddRange(existing);
        await UnitOfWork.SaveChangesAsync();
        var model = entityProvider.Create<AddGroupRequestModel>(x =>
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
        var existing1 = entityProvider.Create<Entities.AddGroupRequest>();
        var existing2 = entityProvider.Create<Entities.AddGroupRequest>();
        Context.AddRange(existing1, existing2);
        await UnitOfWork.SaveChangesAsync();
        var model = entityProvider.Create<AddGroupRequestModel>(x =>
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
        var model = entityProvider.Create<AddGroupRequestModel>(x => x.Name = string.Empty);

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
        var model = entityProvider.Create<AddGroupRequestModel>(x =>
            x.Name = new('a', EntityConstants.ShortLength + 1));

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
        var model = entityProvider.Create<AddGroupRequestModel>(x =>
            x.Description = new('a', EntityConstants.LongLength + 1));

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для некорректного формата списка учащихся
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForInvalidLearnersFormat()
    {
        // Arrange
        var model = entityProvider.Create<AddGroupRequestModel>(x =>
            x.Learners = "Иван\nПетр Сидоров"); // Одна строка содержит только имя

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Learners);
    }

    /// <summary>
    /// Валидация должна работать для корректного формата списка учащихся
    /// </summary>
    [Fact]
    public async Task ValidationShouldWorkForValidLearnersFormat()
    {
        // Arrange
        var model = entityProvider.Create<AddGroupRequestModel>(x =>
            x.Learners = "Иван Петров\nАнна Сидорова");

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Learners);
    }

    /// <summary>
    /// Валидация должна работать для пустого списка учащихся
    /// </summary>
    [Fact]
    public async Task ValidationShouldWorkForEmptyLearners()
    {
        // Arrange
        var model = entityProvider.Create<AddGroupRequestModel>(x => x.Learners = string.Empty);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Learners);
    }
}
