using API.Domain;

namespace API.Application
{

    public interface IUserRepository
    {
        User GetRandomUser();
    }
}