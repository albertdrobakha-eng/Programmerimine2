using Microsoft.EntityFrameworkCore;
namespace KooliProjekt.Application.Data.Repositories
{
    public interface IUserRepository : IBaseRepository<User> { }
    public class UserRepository : BaseRepository<User>, IUserRepository
    {
        public UserRepository(ApplicationDbContext dbContext) : base(dbContext) { }

    }
}
