

namespace Users.Application.Exceptions
{
    public class UserNotFoundException : ApplicationException
    {
        public UserNotFoundException(string name, Object key) : base($"Entity \"{name}\" ({key}) was not found.")
        {
            
        }
    }
}
