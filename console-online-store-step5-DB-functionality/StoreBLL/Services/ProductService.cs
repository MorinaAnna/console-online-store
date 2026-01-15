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

public class ProductService : ICrud
{
    private readonly IProductRepository repository;
    private readonly StoreDbContext context;

    public ProductService(StoreDbContext context)
    {
        this.repository = new ProductRepository(context);
        this.context = context;
    }

    public void Add(AbstractModel model)
    {
        var x = (ProductModel)model;
        if (x.TitleId <= 0)
        {
            throw new ArgumentException("Product Title Id must be greater than zero.");
        }

        if (x.ManufacturerId <= 0)
        {
            throw new ArgumentException("Manufacturer Id must be greater than zero.");
        }

        var title = this.context.ProductTitles.FirstOrDefault(t => t.Id == x.TitleId);
        if (title == null)
        {
            throw new KeyNotFoundException($"ProductTitle with Id {x.TitleId} not found.");
        }

        var manufacturer = this.context.Manufacturers.FirstOrDefault(m => m.Id == x.ManufacturerId);
        if (manufacturer == null)
        {
            throw new KeyNotFoundException($"Manufacturer with Id {x.ManufacturerId} not found.");
        }

        this.repository.Add(new Product(x.Id, x.TitleId, x.ManufacturerId, x.Description, x.UnitPrice));
    }

    public void Delete(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("Product Id must be greater than zero.");
        }

        var entity = this.repository.GetById(modelId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Product with Id {modelId} not found.");
        }

        this.repository.DeleteById(modelId);
    }

    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository
            .GetAll()
            .Select(x => new ProductModel(x.Id, x.TitleId, x.ManufacturerId, x.Description, x.UnitPrice, x.Manufacturer.Name, x.Title.Title));
    }

    public AbstractModel GetById(int id)
    {
        var x = this.repository.GetById(id);
        if (x == null)
        {
            return null!;
        }

        return new ProductModel(x.Id, x.TitleId, x.ManufacturerId, x.Description, x.UnitPrice, x.Manufacturer.Name, x.Title.Title);
    }

    public void Update(AbstractModel model)
    {
        var x = (ProductModel)model;
        if (x.Id <= 0)
        {
            throw new ArgumentException("Product Id must be greater than zero.");
        }

        var entity = this.repository.GetById(x.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"Product with Id {x.Id} not found.");
        }

        var title = this.context.ProductTitles.FirstOrDefault(t => t.Id == x.TitleId);
        if (title == null)
        {
            throw new KeyNotFoundException($"ProductTitle with Id {x.TitleId} not found.");
        }

        var manufacturer = this.context.Manufacturers.FirstOrDefault(m => m.Id == x.ManufacturerId);
        if (manufacturer == null)
        {
            throw new KeyNotFoundException($"Manufacturer with Id {x.ManufacturerId} not found.");
        }

        entity.TitleId = x.TitleId;
        entity.ManufacturerId = x.ManufacturerId;
        entity.Description = x.Description;
        entity.UnitPrice = x.UnitPrice;

        this.repository.Update(entity);
    }
}
