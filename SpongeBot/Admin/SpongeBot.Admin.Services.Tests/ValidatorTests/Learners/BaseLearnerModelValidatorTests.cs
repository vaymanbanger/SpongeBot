using Ahatornn.TestGenerator;
using FluentValidation.TestHelper;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Admin.Services.Validation.Learners;
using NgSoftware.SpongeBot.Context.Entities.Contracts;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests.ValidatorTests.Learners;

/// <summary>
/// Тесты на валидатор <see cref="BaseLearnerModel"/>
/// </summary>
public class BaseLearnerModelValidatorTests : SpongeBotContextInMemory
{
    private readonly BaseLearnerModelValidator<BaseLearnerModel> validator;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует экземпляр <see cref="BaseLearnerModelValidatorTests"/>
    /// </summary>
    public BaseLearnerModelValidatorTests()
    {
        validator = new();
        entityProvider = TestGeneratorFactory.Create();
        entityProvider.AddPreset<BaseLearnerModel>(x =>
        {
            x.LastName = "Фамилия";
            x.FirstName = "Имя";
        });
    }

    /// <summary>
    /// Валидация должна работать
    /// </summary>
    [Fact]
    public async Task ValidationShouldWork()
    {
        // Arrange
        var model = entityProvider.Create<BaseLearnerModel>();

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для пустого имени
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForEmptyFirstName()
    {
        // Arrange
        var model = entityProvider.Create<BaseLearnerModel>(x => x.FirstName = string.Empty);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для слишком длинного имени
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForLongFirstName()
    {
        // Arrange
        var model = entityProvider.Create<BaseLearnerModel>(x =>
            x.FirstName = new string('a', EntityConstants.ShortLength + 1));

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.FirstName);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для пустой фамилии
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForEmptyLastName()
    {
        // Arrange
        var model = entityProvider.Create<BaseLearnerModel>(x => x.LastName = string.Empty);

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.LastName);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для слишком длинной фамилии
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForLongLastName()
    {
        // Arrange
        var model = entityProvider.Create<BaseLearnerModel>(x =>
            x.LastName = new string('a', EntityConstants.ShortLength + 1));

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.LastName);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для слишком длинного отчества
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForLongPatronymic()
    {
        // Arrange
        var model = entityProvider.Create<BaseLearnerModel>(x =>
            x.Patronymic = new string('a', EntityConstants.ShortLength + 1));

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Patronymic);
    }
}
