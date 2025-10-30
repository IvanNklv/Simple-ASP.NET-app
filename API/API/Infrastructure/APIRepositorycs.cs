using API.Application;
using API.Domain;
using Bogus; 


namespace API.Infrastructure
{
   
    // Реалізація репозиторію за допомогою Bogus
    public class BogusUserRepository : IUserRepository
    {
        private readonly Faker<User> _userFaker;

        public BogusUserRepository()
        {
            _userFaker = new Faker<User>()
                .RuleFor(u => u.Id, f => f.Random.Guid())
                .RuleFor(u => u.FirstName, f => f.Name.FirstName())
                .RuleFor(u => u.LastName, f => f.Name.LastName())
                .RuleFor(u => u.Email, (f, u) => f.Internet.Email(u.FirstName, u.LastName))
                .RuleFor(u => u.PhoneNumber, f => f.Phone.PhoneNumber("##-###-####"))
                .RuleFor(u => u.Address, f => f.Address.FullAddress());
        }

        public User GetRandomUser()
        {
            return _userFaker.Generate();
        }
    }
}  