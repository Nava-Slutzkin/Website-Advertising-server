using DAL.data;

namespace Tests.Builders
{
  
    public class UserBuilder
    {
        private int _id = 1;
        private string _email = "dana@mail.com";
        private string _name = "Dana";
        private string _address = "Bnei Brak";
        private string _phone = "0501234567";
        private bool _role = false;
        private string _passwordHash = "hash123";

        public UserBuilder WithId(int id) { _id = id; return this; }
        public UserBuilder WithEmail(string email) { _email = email; return this; }
        public UserBuilder WithName(string name) { _name = name; return this; }
        public UserBuilder WithRole(bool role) { _role = role; return this; }

        public User Build()
        {
            return new User
            {
                Id = _id,
                Email = _email,
                Name = _name,
                Address = _address,
                PhoneNumber = _phone,
                Role = _role,
                PasswordHash = _passwordHash
            };
        }
    }
}