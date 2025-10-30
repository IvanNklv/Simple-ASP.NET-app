using API.Domain;

namespace API.Application
{
    public interface IUserService
    {
        User GetNewRandomUser();
    }
}
