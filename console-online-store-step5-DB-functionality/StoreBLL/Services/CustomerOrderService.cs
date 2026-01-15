namespace StoreBLL.Services;
using System.Globalization;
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
public class CustomerOrderService : ICrud
{
    private readonly ICustomerOrderRepository repository;
    private readonly StoreDbContext context;

    public CustomerOrderService(StoreDbContext context)
    {
        this.repository = new CustomerOrderRepository(context);
        this.context = context;
    }

    public void Add(AbstractModel model)
    {
        if (model is not CustomerOrderModel x)
        {
            throw new ArgumentException("Model must be CustomerOrderModel.", nameof(model));
        }

        if (x.UserId <= 0)
        {
            throw new ArgumentException("UserId must be greater than zero.", nameof(model));
        }

        if (x.OrderStateId <= 0)
        {
            throw new ArgumentException("OrderStateId must be greater than zero.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.OperationTime))
        {
            throw new ArgumentException("OperationTime cannot be empty.", nameof(model));
        }

        var user = this.context.Users.FirstOrDefault(u => u.Id == x.UserId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with Id {x.UserId} does not exist.");
        }

        var state = this.context.OrderStates.FirstOrDefault(s => s.Id == x.OrderStateId);
        if (state == null)
        {
            throw new KeyNotFoundException($"Order state with Id {x.OrderStateId} does not exist.");
        }

        var entity = new CustomerOrder(
            x.Id,
            x.OperationTime,
            x.UserId,
            x.OrderStateId);

        this.repository.Add(entity);
    }

    public void Delete(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("Order Id must be greater than zero.", nameof(modelId));
        }

        var entity = this.repository.GetById(modelId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"CustomerOrder with Id {modelId} not found.");
        }

        this.repository.DeleteById(modelId);
    }

    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository
            .GetAll()
            .Select(x => new CustomerOrderModel(
                x.Id,
                x.OperationTime,
                x.UserId,
                x.OrderStateId,
                $"{x.User.Name} {x.User.LastName}",
                x.State.StateName));
    }

    public AbstractModel GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Order Id must be greater than zero.", nameof(id));
        }

        var x = this.repository.GetById(id);
        if (x == null)
        {
            throw new KeyNotFoundException($"CustomerOrder with Id {id} not found.");
        }

        return new CustomerOrderModel(
            x.Id,
            x.OperationTime,
            x.UserId,
            x.OrderStateId,
            $"{x.User.Name} {x.User.LastName}",
            x.State.StateName);
    }

    public void Update(AbstractModel model)
    {
        if (model is not CustomerOrderModel x)
        {
            throw new ArgumentException("Model must be CustomerOrderModel.", nameof(model));
        }

        if (x.Id <= 0)
        {
            throw new ArgumentException("Order Id must be greater than zero.", nameof(model));
        }

        if (x.UserId <= 0)
        {
            throw new ArgumentException("UserId must be greater than zero.", nameof(model));
        }

        if (x.OrderStateId <= 0)
        {
            throw new ArgumentException("OrderStateId must be greater than zero.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.OperationTime))
        {
            throw new ArgumentException("OperationTime cannot be empty.", nameof(model));
        }

        var entity = this.repository.GetById(x.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"CustomerOrder with Id {x.Id} not found.");
        }

        var user = this.context.Users.FirstOrDefault(u => u.Id == x.UserId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with Id {x.UserId} does not exist.");
        }

        var state = this.context.OrderStates.FirstOrDefault(s => s.Id == x.OrderStateId);
        if (state == null)
        {
            throw new KeyNotFoundException($"Order state with Id {x.OrderStateId} does not exist.");
        }

        entity.OperationTime = x.OperationTime;
        entity.UserId = x.UserId;
        entity.OrderStateId = x.OrderStateId;

        this.repository.Update(entity);
    }

    public IEnumerable<AbstractModel> GetAllByCustomerId(int customerId)
    {
        return this.repository.GetAll()
            .Where(x => x.UserId == customerId)
            .Select(x => new CustomerOrderModel(x.Id, x.OperationTime, x.UserId, x.OrderStateId, $"{x.User.Name} {x.User.LastName}", x.State.StateName));
    }

    public CustomerOrderModel CreateNewOrderForUser(int userId)
    {
        if (userId <= 0)
        {
            throw new ArgumentException("User Id must be greater than zero.", nameof(userId));
        }

        var user = this.context.Users.FirstOrDefault(u => u.Id == userId);
        if (user == null)
        {
            throw new KeyNotFoundException($"User with Id {userId} not found.");
        }

        var state = this.context.OrderStates.FirstOrDefault(o => o.Id == 1);
        if (state == null)
        {
            throw new KeyNotFoundException("Order state 'New Order' not found.");
        }

        var entity = new CustomerOrder(
            id: 0,
            operationTime: DateTime.Now.ToString(CultureInfo.InvariantCulture),
            userId: user.Id,
            orderStateId: state.Id);

        this.repository.Add(entity);

        return new CustomerOrderModel(
            id: entity.Id,
            operationTime: entity.OperationTime,
            userId: entity.UserId,
            orderStateId: entity.OrderStateId,
            customerName: $"{user.Name} {user.LastName}",
            orderStateName: state.StateName);
    }
}