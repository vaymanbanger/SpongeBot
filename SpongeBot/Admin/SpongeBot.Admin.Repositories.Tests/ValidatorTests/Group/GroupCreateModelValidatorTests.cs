using Ahatornn.TestGenerator;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.Group;
using NgSoftware.SpongeBot.Admin.Services.Validation;
using NgSoftware.SpongeBot.Context.Tests;

namespace NgSoftware.SpongeBot.Admin.Repositories.Tests.ValidatorTests.Group;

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
}
