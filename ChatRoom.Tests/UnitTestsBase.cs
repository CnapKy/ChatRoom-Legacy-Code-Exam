using System.Threading.Tasks;
using ChatRoom.Data;
using ChatRoom.Tests.Common;
using NUnit.Framework;

namespace ChatRoom.Tests
{
    public abstract class UnitTestsBase
    {
        protected TestDb testDb = null!;
        protected ApplicationDbContext dbContext = null!;

        [SetUp]
        public async Task SetUpBase()
        {
            testDb = await TestDb.CreateAsync();
            dbContext = testDb.CreateDbContext();
        }

        [TearDown]
        public async Task TearDownBase()
        {
            if (dbContext != null)
            {
                await dbContext.DisposeAsync();
            }
        }
    }
}
