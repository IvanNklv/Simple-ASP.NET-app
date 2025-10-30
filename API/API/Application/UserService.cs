using API.Application;
using API.Domain;

namespace API.Application
{
    // Реалізація сервісу (BLL)
    public class UserService : IUserService
    {
        private readonly IUserRepository _userRepository;

        // BLL залежить від *інтерфейсу* IUserRepository (DAL)
        public UserService(IUserRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public User GetNewRandomUser()
        {
            // Тут може бути бізнес-логіка
            var user = _userRepository.GetRandomUser();

            // Наприклад: завжди повертати email у нижньому регістрі
            user.Email = user.Email.ToLowerInvariant();

            return user;
        }
    }
}
