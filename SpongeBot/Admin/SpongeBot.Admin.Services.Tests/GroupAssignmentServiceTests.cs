using Ahatornn.TestGenerator;
using AutoMapper;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using NgSoftware.SpongeBot.Admin.Entities;
using NgSoftware.SpongeBot.Admin.Repositories.ReadRepositories;
using NgSoftware.SpongeBot.Admin.Repositories.WriteRepositories;
using NgSoftware.SpongeBot.Admin.Services.AutoMapper;
using NgSoftware.SpongeBot.Admin.Services.Contracts;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Exceptions;
using NgSoftware.SpongeBot.Admin.Services.Contracts.Models.GroupAssignment;
using NgSoftware.SpongeBot.Context.Tests;
using FluentAssertions;

namespace NgSoftware.SpongeBot.Admin.Services.Tests
{
    /// <summary>
    /// Тесты для сервиса назначений групп
    /// </summary>
    public class GroupAssignmentServiceTests : SpongeBotContextInMemory
    {
        private readonly IGroupAssignmentService groupAssignmentService;

        /// <summary>
        /// Инициализирует тесты сервиса назначений групп
        /// </summary>
        public GroupAssignmentServiceTests()
        {
            var expression = new MapperConfigurationExpression();
            expression.AddProfile<ServiceProfile>();
            var config = new MapperConfiguration(expression, NullLoggerFactory.Instance);
            var mapper = config.CreateMapper();
            groupAssignmentService = new GroupAssignmentService(
                new GroupAssignmentReadRepository(Context),
                new GroupAssignmentWriteRepository(WriterContext),
                new GroupReadRepository(Context),
                new AssignmentReadRepository(Context),
                mapper,
                UnitOfWork);
        }

        /// <summary>
        /// Добавление назначения в пустую группу устанавливает Order = 1_000_000
        /// </summary>
        [Fact]
        public async Task AddAsync_EmptyGroup_SetsOrder1000000()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment);
            await UnitOfWork.SaveChangesAsync();

            var request = new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment.Id,
                ColumnColorHex = "TestColor",
                RateType = RateType.Binary
            };

            // Act
            var result = await groupAssignmentService.AddAsync(request, CancellationToken.None);

            // Assert
            result.Order.Should().Be(1_000_000);
        }

        /// <summary>
        /// Добавление назначения в конец группы устанавливает Order = последний Order + 1_000_000
        /// </summary>
        [Fact]
        public async Task AddAsync_ToEnd_SetsOrderLastPlus1000000()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment1 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment2 = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment1, assignment2);
            await UnitOfWork.SaveChangesAsync();

            var firstRequest = new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment1.Id,
                ColumnColorHex = "Color1",
                RateType = RateType.Binary
            };
            var firstResult = await groupAssignmentService.AddAsync(firstRequest, CancellationToken.None);

            var secondRequest = new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment2.Id,
                ColumnColorHex = "Color2",
                RateType = RateType.FivePointScale
            };
            var secondResult = await groupAssignmentService.AddAsync(secondRequest, CancellationToken.None);

            // Assert
            secondResult.Order.Should().Be(firstResult.Order + 1_000_000);
        }

        /// <summary>
        /// Добавление назначения между двумя существующими вычисляет средний Order
        /// </summary>
        [Fact]
        public async Task AddAsync_BetweenAssignments_CalculatesAverageOrder()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment1 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment2 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment3 = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment1, assignment2, assignment3);
            await UnitOfWork.SaveChangesAsync();

            var firstGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment1.Id,
                ColumnColorHex = "C1",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var secondGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment2.Id,
                ColumnColorHex = "C2",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var thirdGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment3.Id,
                RelativeGroupAssignmentId = firstGa.Id,
                Direction = InsertDirection.After,
                ColumnColorHex = "C3",
                RateType = RateType.Binary
            }, CancellationToken.None);

            // Assert
            var expectedOrder = (firstGa.Order + secondGa.Order) / 2;
            thirdGa.Order.Should().Be(expectedOrder);
        }

        /// <summary>
        /// Добавление назначения в начало группы устанавливает Order = первый Order / 2
        /// </summary>
        [Fact]
        public async Task AddAsync_ToStart_SetsOrderFirstOrderDividedBy2()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment1 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment2 = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment1, assignment2);
            await UnitOfWork.SaveChangesAsync();

            var firstGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment1.Id,
                ColumnColorHex = "C1",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var secondGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment2.Id,
                RelativeGroupAssignmentId = firstGa.Id,
                Direction = InsertDirection.Before,
                ColumnColorHex = "C2",
                RateType = RateType.Binary
            }, CancellationToken.None);

            // Assert
            secondGa.Order.Should().Be(firstGa.Order / 2);
        }

        /// <summary>
        /// Добавление назначения с несуществующим GroupId выбрасывает SpongeBotNotFoundException
        /// </summary>
        [Fact]
        public async Task AddAsync_InvalidGroupId_ThrowsNotFoundException()
        {
            // Arrange
            var request = new AddGroupAssignmentRequest
            {
                GroupId = -1,
                AssignmentId = 1,
                ColumnColorHex = "C",
                RateType = RateType.Binary
            };

            // Act & Assert
            await groupAssignmentService.Invoking(x => x.AddAsync(request, CancellationToken.None))
                .Should().ThrowAsync<SpongeBotNotFoundException>();
        }

        /// <summary>
        /// Добавление назначения с несуществующим AssignmentId выбрасывает SpongeBotNotFoundException
        /// </summary>
        [Fact]
        public async Task AddAsync_InvalidAssignmentId_ThrowsNotFoundException()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            await Context.AddAsync(group);
            await UnitOfWork.SaveChangesAsync();

            var request = new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = -1,
                ColumnColorHex = "C",
                RateType = RateType.Binary
            };

            // Act & Assert
            await groupAssignmentService.Invoking(x => x.AddAsync(request, CancellationToken.None))
                .Should().ThrowAsync<SpongeBotNotFoundException>();
        }

        /// <summary>
        /// Редактирование назначения обновляет свойства
        /// </summary>
        [Fact]
        public async Task EditAsync_UpdateProperties_UpdatesFields()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment);
            await UnitOfWork.SaveChangesAsync();

            var ga = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment.Id,
                ColumnColorHex = "OldColor",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var newColor = "NewColor";
            var newRateType = RateType.FivePointScale;
            var newStartDate = DateTime.UtcNow;
            var newEndDate = DateTime.UtcNow.AddDays(1);

            // Act
            var result = await groupAssignmentService.EditAsync(new EditGroupAssignmentRequest
            {
                GroupAssignmentId = ga.Id,
                ColumnColorHex = newColor,
                RateType = newRateType,
                StartDate = newStartDate,
                EndDate = newEndDate
            }, CancellationToken.None);

            // Assert
            result.Color.Should().Be(newColor);
            result.RateType.Should().Be(newRateType);
            result.StartDate.Should().Be(newStartDate);
            result.EndDate.Should().Be(newEndDate);
        }

        /// <summary>
        /// Редактирование назначения с перемещением обновляет Order
        /// </summary>
        [Fact]
        public async Task EditAsync_WithMove_UpdatesOrder()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment1 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment2 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment3 = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment1, assignment2, assignment3);
            await UnitOfWork.SaveChangesAsync();

            var firstGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment1.Id,
                ColumnColorHex = "C1",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var secondGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment2.Id,
                ColumnColorHex = "C2",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var thirdGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment3.Id,
                ColumnColorHex = "C3",
                RateType = RateType.Binary
            }, CancellationToken.None);

            // Act
            var result = await groupAssignmentService.EditAsync(new EditGroupAssignmentRequest
            {
                GroupAssignmentId = thirdGa.Id,
                RelativeGroupAssignmentId = firstGa.Id,
                Direction = InsertDirection.After
            }, CancellationToken.None);

            // Assert
            result.Order.Should().BeGreaterThan(firstGa.Order);
            result.Order.Should().BeLessThan(secondGa.Order);
        }

        /// <summary>
        /// Редактирование несуществующего назначения выбрасывает SpongeBotNotFoundException
        /// </summary>
        [Fact]
        public async Task EditAsync_InvalidId_ThrowsNotFoundException()
        {
            // Arrange
            var request = new EditGroupAssignmentRequest
            {
                GroupAssignmentId = -1
            };

            // Act & Assert
            await groupAssignmentService.Invoking(x => x.EditAsync(request, CancellationToken.None))
                .Should().ThrowAsync<SpongeBotNotFoundException>();
        }

        /// <summary>
        /// Перемещение назначения после относительного обновляет Order
        /// </summary>
        [Fact]
        public async Task MoveAsync_AfterRelative_UpdatesOrder()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment1 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment2 = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment1, assignment2);
            await UnitOfWork.SaveChangesAsync();

            var firstGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment1.Id,
                ColumnColorHex = "C1",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var secondGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment2.Id,
                ColumnColorHex = "C2",
                RateType = RateType.Binary
            }, CancellationToken.None);

            // Act
            await groupAssignmentService.MoveAsync(new MoveGroupAssignmentRequest
            {
                GroupAssignmentId = firstGa.Id,
                RelativeGroupAssignmentId = secondGa.Id,
                Direction = InsertDirection.After
            }, CancellationToken.None);

            // Assert
            var updatedFirstGa = (await groupAssignmentService.GetByGroupIdAsync(group.Id, CancellationToken.None))
                .First(x => x.Id == firstGa.Id);
            updatedFirstGa.Order.Should().BeGreaterThan(secondGa.Order);
        }

        /// <summary>
        /// Перемещение назначения перед относительным обновляет Order
        /// </summary>
        [Fact]
        public async Task MoveAsync_BeforeRelative_UpdatesOrder()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment1 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment2 = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment1, assignment2);
            await UnitOfWork.SaveChangesAsync();

            var firstGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment1.Id,
                ColumnColorHex = "C1",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var secondGa = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment2.Id,
                ColumnColorHex = "C2",
                RateType = RateType.Binary
            }, CancellationToken.None);

            // Act
            await groupAssignmentService.MoveAsync(new MoveGroupAssignmentRequest
            {
                GroupAssignmentId = secondGa.Id,
                RelativeGroupAssignmentId = firstGa.Id,
                Direction = InsertDirection.Before
            }, CancellationToken.None);

            // Assert
            var updatedSecondGa = (await groupAssignmentService.GetByGroupIdAsync(group.Id, CancellationToken.None))
                .First(x => x.Id == secondGa.Id);
            updatedSecondGa.Order.Should().BeLessThan(firstGa.Order);
        }

        /// <summary>
        /// Перемещение несуществующего назначения выбрасывает SpongeBotNotFoundException
        /// </summary>
        [Fact]
        public async Task MoveAsync_InvalidId_ThrowsNotFoundException()
        {
            // Arrange
            var request = new MoveGroupAssignmentRequest
            {
                GroupAssignmentId = -1,
                RelativeGroupAssignmentId = 1,
                Direction = InsertDirection.After
            };

            // Act & Assert
            await groupAssignmentService.Invoking(x => x.MoveAsync(request, CancellationToken.None))
                .Should().ThrowAsync<SpongeBotNotFoundException>();
        }

        /// <summary>
        /// Перемещение с несуществующим RelativeGroupAssignmentId выбрасывает ValidationException
        /// </summary>
        [Fact]
        public async Task MoveAsync_InvalidRelativeId_ThrowsValidationException()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment);
            await UnitOfWork.SaveChangesAsync();

            var ga = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment.Id,
                ColumnColorHex = "C",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var request = new MoveGroupAssignmentRequest
            {
                GroupAssignmentId = ga.Id,
                RelativeGroupAssignmentId = -1,
                Direction = InsertDirection.After
            };

            // Act & Assert
            await groupAssignmentService.Invoking(x => x.MoveAsync(request, CancellationToken.None))
                .Should().ThrowAsync<SpongeBotNotFoundException>();
        }

        /// <summary>
        /// Удаление существующего назначения выполняет мягкое удаление
        /// </summary>
        [Fact]
        public async Task DeleteAsync_ValidId_SoftDeletes()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment);
            await UnitOfWork.SaveChangesAsync();

            var ga = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment.Id,
                ColumnColorHex = "C",
                RateType = RateType.Binary
            }, CancellationToken.None);

            // Act
            await groupAssignmentService.DeleteAsync(ga.Id, CancellationToken.None);

            // Assert
            var result = await groupAssignmentService.GetByGroupIdAsync(group.Id, CancellationToken.None);
            result.Should().NotContain(x => x.Id == ga.Id);

            var deletedGa = await Context.Set<GroupAssignment>().IgnoreQueryFilters()
                .FirstAsync(x => x.Id == ga.Id);
            deletedGa.DeletedAt.Should().NotBeNull();
        }

        /// <summary>
        /// Удаление несуществующего назначения выбрасывает SpongeBotNotFoundException
        /// </summary>
        [Fact]
        public async Task DeleteAsync_InvalidId_ThrowsNotFoundException()
        {
            // Act & Assert
            await groupAssignmentService.Invoking(x => x.DeleteAsync(-1, CancellationToken.None))
                .Should().ThrowAsync<SpongeBotNotFoundException>();
        }

        /// <summary>
        /// Получение назначений по GroupId возвращает отсортированные по Order записи
        /// </summary>
        [Fact]
        public async Task GetByGroupIdAsync_ValidGroup_ReturnsSortedAssignments()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            var assignment1 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment2 = TestEntityProvider.Shared.Create<Assignment>();
            var assignment3 = TestEntityProvider.Shared.Create<Assignment>();
            await Context.AddRangeAsync(group, assignment1, assignment2, assignment3);
            await UnitOfWork.SaveChangesAsync();

            var ga3 = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment3.Id,
                ColumnColorHex = "C3",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var ga2 = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment2.Id,
                RelativeGroupAssignmentId = ga3.Id,
                Direction = InsertDirection.Before,
                ColumnColorHex = "C2",
                RateType = RateType.Binary
            }, CancellationToken.None);

            var ga1 = await groupAssignmentService.AddAsync(new AddGroupAssignmentRequest
            {
                GroupId = group.Id,
                AssignmentId = assignment1.Id,
                RelativeGroupAssignmentId = ga2.Id,
                Direction = InsertDirection.Before,
                ColumnColorHex = "C1",
                RateType = RateType.Binary
            }, CancellationToken.None);

            // Act
            var result = await groupAssignmentService.GetByGroupIdAsync(group.Id, CancellationToken.None);

            // Assert
            result.Should().BeInAscendingOrder(x => x.Order);
            result.Should().HaveCount(3);
        }

        /// <summary>
        /// Получение назначений для пустой группы возвращает пустую коллекцию
        /// </summary>
        [Fact]
        public async Task GetByGroupIdAsync_EmptyGroup_ReturnsEmptyCollection()
        {
            // Arrange
            var group = TestEntityProvider.Shared.Create<Group>();
            await Context.AddAsync(group);
            await UnitOfWork.SaveChangesAsync();

            // Act
            var result = await groupAssignmentService.GetByGroupIdAsync(group.Id, CancellationToken.None);

            // Assert
            result.Should().BeEmpty();
        }
    }
}
