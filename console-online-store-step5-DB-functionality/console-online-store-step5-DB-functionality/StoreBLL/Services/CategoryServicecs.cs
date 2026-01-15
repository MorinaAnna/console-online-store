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

public class CategoryService : ICrud
{
    private readonly ICategoryRepository repository;

    public CategoryService(StoreDbContext context)
    {
        this.repository = new CategoryRepository(context);
    }

    public void Add(AbstractModel model)
    {
        if (model is not CategoryModel x)
        {
            throw new ArgumentException("Model must be CategoryModel.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Name))
        {
            throw new ArgumentException("Category name cannot be empty.", nameof(model));
        }

        var entity = new Category(x.Id, x.Name);
        this.repository.Add(entity);
    }

    public void Delete(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("Category Id must be greater than zero.", nameof(modelId));
        }

        var entity = this.repository.GetById(modelId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Category with Id {modelId} not found.");
        }

        this.repository.DeleteById(modelId);
    }

    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository
            .GetAll()
            .Select(x => new CategoryModel(x.Id, x.Name));
    }

    public AbstractModel GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("Category Id must be greater than zero.", nameof(id));
        }

        var res = this.repository.GetById(id);
        if (res == null)
        {
            throw new KeyNotFoundException($"Category with Id {id} not found.");
        }

        return new CategoryModel(res.Id, res.Name);
    }

    public void Update(AbstractModel model)
    {
        if (model is not CategoryModel x)
        {
            throw new ArgumentException("Model must be CategoryModel.", nameof(model));
        }

        if (x.Id <= 0)
        {
            throw new ArgumentException("Category Id must be greater than zero.", nameof(model));
        }

        if (string.IsNullOrWhiteSpace(x.Name))
        {
            throw new ArgumentException("Category name cannot be empty.", nameof(model));
        }

        var entity = this.repository.GetById(x.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Category with Id {x.Id} not found.");
        }

        entity.Name = x.Name;
        this.repository.Update(entity);
    }
}
