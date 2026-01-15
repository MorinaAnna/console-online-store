namespace StoreBLL.Services;
using System.Text;
using StoreBLL.Models;
using StoreDAL.Data;
using StoreDAL.Entities;
public class AuthService
{
    private readonly StoreDbContext context;

    public AuthService(StoreDbContext context)
    {
        this.context = context;
    }

    public UserModel Login(string login, string password)
    {
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            ArgumentNullException.ThrowIfNull(login, nameof(login));
            ArgumentNullException.ThrowIfNull(password, nameof(password));
        }

        var hashBytes = System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(password));
        var hash = Convert.ToHexString(hashBytes);

        var entity = this.context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);
        if (entity == null)
        {
            throw new ArgumentException("Invalid login or password");
        }

        return new UserModel(entity.Id, entity.Name, entity.LastName, entity.Login, entity.Password, entity.RoleId);
    }

    public UserModel Register(string login, string password, string name, string lastName)
    {
        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            ArgumentNullException.ThrowIfNull(login, nameof(login));
            ArgumentNullException.ThrowIfNull(password, nameof(password));
        }

        if (this.context.Users.Any(u => u.Login == login))
        {
            throw new ArgumentException("Login is already taken");
        }

        var bytes = Encoding.UTF8.GetBytes(password);
        var hashBytes = System.Security.Cryptography.SHA256.HashData(bytes);
        var hash = Convert.ToHexString(hashBytes);

        var entity = new User
        {
            Login = login,
            LastName = lastName,
            Name = name,
            Password = password,
            RoleId = 2,
        };
        this.context.Users.Add(entity);
        this.context.SaveChanges();

        return new UserModel(entity.Id, entity.Name, entity.LastName, entity.Login, entity.Password, entity.RoleId);
    }
}