namespace StoreBLL.Services;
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

public class ManufacturerService : ICrud
{
    private readonly IManufacturerRepository repository;

    public ManufacturerService(StoreDbContext context)
    {
        this.repository = new ManufacturerRepository(context);
    }

    public void Add(AbstractModel model)
    {
        if (model is not ManufacturerModel x)
        {
            throw new ArgumentException("Model must be ManufacturerModel.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Name))
        {
            throw new ArgumentException("Manufacturer name cannot be empty.", nameof(model));
        }

        var entity = new Manufacturer(x.Id, x.Name);
        this.repository.Add(entity);
    }

    public void Delete(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("Manufacturer Id must be greater than zero.", nameof(modelId));
        }

        var entity = this.repository.GetById(modelId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Manufacturer with Id {modelId} not found.");
        }

        this.repository.DeleteById(modelId);
    }

    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository
            .GetAll()
            .Select(x => new ManufacturerModel(x.Id, x.Name));
    }

    public AbstractModel GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Manufacturer Id must be greater than zero.", nameof(id));
        }

        var x = this.repository.GetById(id);
        if (x == null)
        {
            throw new KeyNotFoundException($"Manufacturer with Id {id} not found.");
        }

        return new ManufacturerModel(x.Id, x.Name);
    }

    public void Update(AbstractModel model)
    {
        if (model is not ManufacturerModel x)
        {
            throw new ArgumentException("Model must be ManufacturerModel.", nameof(model));
        }

        if (x.Id <= 0)
        {
            throw new ArgumentException("Manufacturer Id must be greater than zero.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Name))
        {
            throw new ArgumentException("Manufacturer name cannot be empty.", nameof(model));
        }

        var entity = this.repository.GetById(x.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Manufacturer with Id {x.Id} not found.");
        }

        entity.Name = x.Name;
        this.repository.Update(entity);
    }
}