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

public class ProductTitleService : ICrud
{
    private readonly IProductTitleRepository repository;
    private readonly StoreDbContext context;

    public ProductTitleService(StoreDbContext context)
    {
        this.context = context;
        this.repository = new ProductTitleRepository(context);
    }

    public void Add(AbstractModel model)
    {
        if (model is not ProductTitleModel x)
        {
            throw new ArgumentException("Model must be ProductTitleModel.");
        }

        if (string.IsNullOrWhiteSpace(x.Title))
        {
            throw new ArgumentException("Product title cannot be empty.");
        }

        if (x.CategoryId <= 0)
        {
            throw new ArgumentException("CategoryId must be greater than zero.");
        }

        var category = this.context.Categories.FirstOrDefault(c => c.Id == x.CategoryId);
        if (category == null)
        {
            throw new KeyNotFoundException($"Category with Id {x.CategoryId} does not exist.");
        }

        var entity = new ProductTitle(x.Id, x.Title, x.CategoryId);
        this.repository.Add(entity);
    }

    public void Delete(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("Id must be greater than zero.");
        }

        var entity = this.repository.GetById(modelId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"ProductTitle with Id {modelId} not found.");
        }

        this.repository.DeleteById(modelId);
    }

    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository
            .GetAll()
            .Select(x => new ProductTitleModel(x.Id, x.Title, x.CategoryId));
    }

    public AbstractModel GetById(int id)
    {
        var res = this.repository.GetById(id);
        return new ProductTitleModel(res.Id, res.Title, res.CategoryId);
    }

    public void Update(AbstractModel model)
    {
        if (model is not ProductTitleModel x)
        {
            throw new ArgumentException("Model must be ProductTitleModel.");
        }

        if (x.Id <= 0)
        {
            throw new ArgumentException("Id must be greater than zero.");
        }

        if (string.IsNullOrWhiteSpace(x.Title))
        {
            throw new ArgumentException("Product title cannot be empty.");
        }

        if (x.CategoryId <= 0)
        {
            throw new ArgumentException("CategoryId must be greater than zero.");
        }

        var category = this.context.Categories.FirstOrDefault(c => c.Id == x.CategoryId);
        if (category == null)
        {
            throw new KeyNotFoundException($"Category with Id {x.CategoryId} does not exist.");
        }

        var entity = this.repository.GetById(x.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"ProductTitle with Id {x.Id} not found.");
        }

        entity.Title = x.Title;
        entity.CategoryId = x.CategoryId;

        this.repository.Update(entity);
    }
}
