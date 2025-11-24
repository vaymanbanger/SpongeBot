using Ahatornn.TestGenerator;
using FluentValidation.TestHelper;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Learner;
using NgSoftware.SpongeBot.Admin.Services.Validation;
using NgSoftware.SpongeBot.Context.Entities.Contracts;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Services.Tests.ValidatorTests.Group;

/// <summary>
/// Тесты на валидатор <see cref="GroupCreateModelValidator"/>
/// </summary>
public class GroupCreateModelValidatorTests : SpongeBotContextInMemory
{
    private readonly GroupCreateModelValidator validator;
    private readonly TestEntityProvider entityProvider;

    /// <summary>
    /// Инициализирует экземпляр <see cref="GroupCreateModelValidatorTests"/>
    /// </summary>
    public GroupCreateModelValidatorTests()
    {
        validator = new(new GroupReadRepository(Context));
        entityProvider = TestGeneratorFactory.Create();
    }

    /// <summary>
    /// Валидация должна работать
    /// </summary>
    [Fact]
    public async Task ValidationShouldWork()
    {
        // Arrange
        var model = entityProvider.Create<GroupCreateModel>();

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
        var existing = entityProvider.Create<Entities.Group>();
        Context.AddRange(existing);
        await UnitOfWork.SaveChangesAsync();
        var model = entityProvider.Create<GroupCreateModel>(x => x.Name = existing.Name);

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
        var model = entityProvider.Create<GroupCreateModel>(x => x.Name = string.Empty);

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
        var model = entityProvider.Create<GroupCreateModel>(x =>
            x.Name = new string('a', EntityConstants.MediumLength + 1));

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
        var model = entityProvider.Create<GroupCreateModel>(x =>
            x.Description = new string('a', EntityConstants.LongLength + 1));

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку, если хотя бы один учащийся не имеет имени или фамилии.
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForEmptyNameOrLastName()
    {
        // Arrange
        var model = entityProvider.Create<GroupCreateModel>(x =>
        {
            x.Learners =
            [
                new LearnerCreateModel { FirstName = "Мага", LastName = "Абдулгаджиев"},
                new LearnerCreateModel { FirstName = "Магистр", LastName = ""}
            ];
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Learners);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для слишком длинного имени учащийся
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForLongFirstName()
    {
        // Arrange
        var model = entityProvider.Create<GroupCreateModel>(x =>
        {
            x.Learners =
            [
                new LearnerCreateModel { FirstName = new string('a', EntityConstants.ShortLength + 1), LastName = "Абдулгаджиев"},
                new LearnerCreateModel { FirstName = "Магистр", LastName = "Чукчаев"}
            ];
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Learners);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для слишком длинной фамилии учащийся
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForLongLastName()
    {
        // Arrange
        var model = entityProvider.Create<GroupCreateModel>(x =>
        {
            x.Learners =
            [
                new LearnerCreateModel { FirstName = "Мага", LastName = "Абдулгаджиев"},
                new LearnerCreateModel { FirstName = "Магистр", LastName = new string('a', EntityConstants.ShortLength + 1)}
            ];
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Learners);
    }

    /// <summary>
    /// Валидация должна возвращать ошибку для слишком длинного отчества учащийся
    /// </summary>
    [Fact]
    public async Task ValidationShouldThrowForLongPatronymic()
    {
        // Arrange
        var model = entityProvider.Create<GroupCreateModel>(x =>
        {
            x.Learners =
            [
                new LearnerCreateModel { FirstName = "Мага", LastName = "Абдулгаджиев"},
                new LearnerCreateModel { FirstName = "Магистр", LastName = "Азаматов",
                    Patronymic = new string('a', EntityConstants.ShortLength + 1)}
            ];
        });

        // Act
        var result = await validator.TestValidateAsync(model);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Learners);
    }
}
