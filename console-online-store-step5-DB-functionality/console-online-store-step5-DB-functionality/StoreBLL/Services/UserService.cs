namespace StoreBLL.Services;
using System.Security.Cryptography;
using StoreDAL.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreBLL.Interfaces;
using StoreBLL.Models;
using StoreDAL.Data;
using StoreDAL.Entities;
using StoreDAL.Interfaces;

public class UserService : ICrud
{
    private readonly IUserRepository repository;
    private readonly StoreDbContext context;

    public UserService(StoreDbContext context)
    {
        this.repository = new UserRepository(context);
        this.context = context;
    }

    public void Add(AbstractModel model)
    {
        if (model is not UserModel x)
        {
            throw new ArgumentException("Model must be UserModel.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Name))
        {
            throw new ArgumentException("First name cannot be empty.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.LastName))
        {
            throw new ArgumentException("Last name cannot be empty.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Login))
        {
            throw new ArgumentException("Login cannot be empty.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Password))
        {
            throw new ArgumentException("Password cannot be empty.", nameof(model));
        }

        if (x.RoleId <= 0)
        {
            throw new ArgumentException("RoleId must be greater than zero.", nameof(model));
        }

        bool roleExists = this.context.UserRoles.Any(r => r.Id == x.RoleId);
        if (!roleExists)
        {
            throw new KeyNotFoundException($"UserRole with Id {x.RoleId} not found.");
        }

        if (this.context.Users.Any(u => u.Login == x.Login))
        {
            throw new ArgumentException("Login is already taken.", nameof(model));
        }

        var bytes = Encoding.UTF8.GetBytes(x.Password);
        var hashBytes = SHA256.HashData(bytes);
        var hashed = Convert.ToHexString(hashBytes);

        var entity = new User(x.Id, x.Name, x.LastName, x.Login, x.Password, x.RoleId);
        this.repository.Add(entity);
    }

    public void Delete(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("User Id must be greater than zero.", nameof(modelId));
        }

        var entity = this.repository.GetById(modelId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"User with Id {modelId} not found.");
        }

        this.repository.DeleteById(modelId);
    }

    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository.GetAll().Select(x => new UserModel(x.Id, x.Name, x.LastName, x.Login, x.Password, x.RoleId));
    }

    public AbstractModel GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("User Id must be greater than zero.", nameof(id));
        }

        var x = this.repository.GetById(id);
        if (x == null)
        {
            throw new KeyNotFoundException($"User with Id {id} not found.");
        }

        return new UserModel(
            x.Id,
            x.Name,
            x.LastName,
            x.Login,
            x.Password,
            x.RoleId);
    }

    public void Update(AbstractModel model)
    {
        if (model is not UserModel x)
        {
            throw new ArgumentException("Model must be UserModel.", nameof(model));
        }

        if (x.Id <= 0)
        {
            throw new ArgumentException("User Id must be greater than zero.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Name))
        {
            throw new ArgumentException("First name cannot be empty.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.LastName))
        {
            throw new ArgumentException("Last name cannot be empty.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Login))
        {
            throw new ArgumentException("Login cannot be empty.", nameof(model));
        }

        if (x.RoleId <= 0)
        {
            throw new ArgumentException("RoleId must be greater than zero.", nameof(model));
        }

        var entity = this.repository.GetById(x.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"User with Id {x.Id} not found.");
        }

        if (this.context.Users.Any(u => u.Login == x.Login && u.Id != x.Id))
        {
            throw new ArgumentException("Login is already taken.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Password))
        {
            throw new ArgumentException("Password cannot be empty.", nameof(model));
        }

        bool roleExists = this.context.UserRoles.Any(r => r.Id == x.RoleId);
        if (!roleExists)
        {
            throw new KeyNotFoundException($"UserRole with Id {x.RoleId} not found.");
        }

        entity.Name = x.Name;
        entity.LastName = x.LastName;
        entity.Login = x.Login;
        entity.Password = x.Password;

        entity.RoleId = x.RoleId;

        this.repository.Update(entity);
    }

    public void UpdatePersonalInfo(
        int userId,
        string? newFirstName,
        string? newLastName,
        string? newLogin,
        string? newPassword)
    {
        if (userId <= 0)
        {
            throw new ArgumentException("User Id must be greater than zero.", nameof(userId));
        }

        var entity = this.repository.GetById(userId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"User with Id {userId} not found.");
        }

        if (!string.IsNullOrWhiteSpace(newFirstName))
        {
            entity.Name = newFirstName;
        }

        if (!string.IsNullOrWhiteSpace(newLastName))
        {
            entity.LastName = newLastName;
        }

        if (!string.IsNullOrWhiteSpace(newLogin) && newLogin != entity.Login)
        {
            if (this.context.Users.Any(u => u.Login == newLogin && u.Id != userId))
            {
                throw new ArgumentException("Login is already taken.");
            }

            entity.Login = newLogin;
        }

        if (!string.IsNullOrWhiteSpace(newPassword))
        {
            var bytes = Encoding.UTF8.GetBytes(newPassword);
            var hashBytes = SHA256.HashData(bytes);
            entity.Password = Convert.ToHexString(hashBytes);
            entity.Password = newPassword;
        }

        this.repository.Update(entity);
    }
}
