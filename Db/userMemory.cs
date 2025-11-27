using users_api.Model;

namespace users_api.Db
{
    public class UserMemory
    {
        private readonly List<User> _users = new();

        public User CreateUser(User newUser)
        {
            var emailExists = _users.Any(u => u.Email == newUser.Email);

            if (emailExists)
                throw new Exception("Já existe um usuário com esse email");

            newUser.Id = Guid.NewGuid();
            _users.Add(newUser);

            return newUser;
        }

        public User? GetUserById(Guid id)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }

        public List<User> GetUsers()
        {
            return _users;
        }

        public void UpdateUser(Guid id, User userUpdate)
        {
            var user = GetUserById(id);

            if (user == null)
                throw new Exception("Usuario não encontrado");

            user.Name = userUpdate.Name;
            user.Age = userUpdate.Age;
        }

        public void DeleteUser(Guid id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);

            if (user == null)
                throw new Exception("Usuario nao encontrado");

            _users.Remove(user);
        }

    }
}
