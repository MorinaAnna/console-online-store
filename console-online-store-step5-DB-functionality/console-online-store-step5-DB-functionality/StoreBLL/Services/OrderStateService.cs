namespace StoreBLL.Services;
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
using StoreDAL.Repository;

public class OrderStateService : ICrud
{
    private readonly IOrderStateRepository repository;

    public OrderStateService(StoreDbContext context)
    {
        this.repository = new OrderStateRepository(context);
    }

    public void Add(AbstractModel model)
    {
        var x = (OrderStateModel)model;

        if (string.IsNullOrWhiteSpace(x.StateName))
        {
            throw new ArgumentException("State name cannot be empty.");
        }

        this.repository.Add(new OrderState(x.Id, x.StateName));
    }

    public void Delete(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("State Id must be greater than zero.");
        }

        var entity = this.repository.GetById(modelId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"OrderState with Id {modelId} not found.");
        }

        this.repository.DeleteById(modelId);
    }

    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository
            .GetAll()
            .Select(x => new OrderStateModel(x.Id, x.StateName));
    }

    public AbstractModel GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("State Id must be greater than zero.");
        }

        var x = this.repository.GetById(id);
        if (x == null)
        {
            throw new KeyNotFoundException($"OrderState with Id {id} not found.");
        }

        return new OrderStateModel(x.Id, x.StateName);
    }

    public void Update(AbstractModel model)
    {
        var x = (OrderStateModel)model;

        if (x.Id <= 0)
        {
            throw new ArgumentException("State Id must be greater than zero.");
        }

        var entity = this.repository.GetById(x.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"OrderState with Id {x.Id} not found.");
        }

        if (string.IsNullOrWhiteSpace(x.StateName))
        {
            throw new ArgumentException("State name cannot be empty.");
        }

        entity.StateName = x.StateName;

        this.repository.Update(entity);
    }
}