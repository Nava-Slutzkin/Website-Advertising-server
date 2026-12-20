using DAL.data;
using DAL.Repositories;
using Microsoft.EntityFrameworkCore;
using Tests.Builders;

namespace Tests.Repositories
{
   
    public class UserRepositoryTests
    {
        private static AdvertisingContext CreateContext()
        {
            var options = new DbContextOptionsBuilder<AdvertisingContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;
            return new AdvertisingContext(options);
        }

        [Fact]
        public async Task AddAsync_SavesUserAndAssignsId()
        {
            using var context = CreateContext();
            var repository = new UserRepository(context);
            var user = new UserBuilder().WithId(0).Build();

            var result = await repository.AddAsync(user);

            Assert.True(result.Id > 0);
            Assert.Equal(1, context.Users.Count());
        }

        [Fact]
        public async Task GetByEmailAsync_ReturnsUser_WhenEmailExists()
        {
            using var context = CreateContext();
            context.Users.Add(new UserBuilder().WithId(1).WithEmail("dana@mail.com").Build());
            context.Users.Add(new UserBuilder().WithId(2).WithEmail("rivka@mail.com").Build());
            await context.SaveChangesAsync();
            var repository = new UserRepository(context);

            var result = await repository.GetByEmailAsync("rivka@mail.com");
            Assert.NotNull(result);
            Assert.Equal(2, result!.Id);
        }

        [Fact]
        public async Task GetByEmailAsync_ReturnsNull_WhenEmailDoesNotExist()
        {
            using var context = CreateContext();
            context.Users.Add(new UserBuilder().WithId(1).WithEmail("dana@mail.com").Build());
            context.Users.Add(new UserBuilder().WithId(2).WithEmail("rivka@mail.com").Build());
            await context.SaveChangesAsync();
            var repository = new UserRepository(context);

            var result = await repository.GetByEmailAsync("yael@mail.com");

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenUserDoesNotExist()
        {
            using var context = CreateContext();
            var repository = new UserRepository(context);

            var result = await repository.GetByIdAsync(999);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_ChangesUserName()
        {
            using var context = CreateContext();
            context.Users.Add(new UserBuilder().WithId(1).WithName("Dana").Build());
            await context.SaveChangesAsync();
            var repository = new UserRepository(context);
            var changed = new UserBuilder().WithId(1).WithName("Dana Cohen").Build();

            var result = await repository.UpdateAsync(changed);
            Assert.NotNull(result);
            Assert.Equal("Dana Cohen", result!.Name);
            Assert.Equal("Dana Cohen", context.Users.Single().Name);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsNull_WhenUserDoesNotExist()
        {
            using var context = CreateContext();
            var repository = new UserRepository(context);

            var result = await repository.UpdateAsync(new UserBuilder().WithId(50).Build());

            Assert.Null(result);
        }

        [Fact]
        public async Task DeleteAsync_RemovesUser_AndReturnsTrue()
        {
            using var context = CreateContext();
            context.Users.Add(new UserBuilder().WithId(1).Build());
            await context.SaveChangesAsync();
            var repository = new UserRepository(context);

            var deleted = await repository.DeleteAsync(1);

            Assert.True(deleted);
            Assert.Empty(context.Users);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalse_WhenUserDoesNotExist()
        {
            using var context = CreateContext();
            var repository = new UserRepository(context);

            var deleted = await repository.DeleteAsync(123);

            Assert.False(deleted);
        }
    }
}