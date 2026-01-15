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

public class OrderDetailService : ICrud
{
    private readonly IOrderDetailRepository repository;
    private readonly StoreDbContext context;

    public OrderDetailService(StoreDbContext context)
    {
        this.context = context;
        this.repository = new OrderDetailRepository(context);
    }

    public void Add(AbstractModel model)
    {
        if (model is not OrderDetailModel x)
        {
            throw new ArgumentException("Model must be OrderDetailModel.", nameof(model));
        }

        if (x.OrderId <= 0)
        {
            throw new ArgumentException("OrderId must be greater than zero.", nameof(model));
        }

        if (x.ProductId <= 0)
        {
            throw new ArgumentException("ProductId must be greater than zero.", nameof(model));
        }

        if (x.ProductAmount <= 0)
        {
            throw new ArgumentException("ProductAmount must be greater than zero.", nameof(model));
        }

        if (x.Price < 0)
        {
            throw new ArgumentException("Price cannot be negative.", nameof(model));
        }

        var order = this.context.CustomerOrders.FirstOrDefault(o => o.Id == x.OrderId);
        if (order == null)
        {
            throw new KeyNotFoundException($"CustomerOrder with Id {x.OrderId} not found.");
        }

        var product = this.context.Products.FirstOrDefault(p => p.Id == x.ProductId);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with Id {x.ProductId} not found.");
        }

        var entity = new OrderDetail(x.Id, x.OrderId, x.ProductId, x.Price, x.ProductAmount);
        this.repository.Add(entity);
    }

    public void Delete(int modelId)
    {
        if (modelId <= 0)
        {
            throw new ArgumentException("OrderDetail Id must be greater than zero.", nameof(modelId));
        }

        var entity = this.repository.GetById(modelId);
        if (entity == null)
        {
            throw new KeyNotFoundException($"OrderDetail with Id {modelId} not found.");
        }

        this.repository.DeleteById(modelId);
    }

    public IEnumerable<AbstractModel> GetAll()
    {
        return this.repository
            .GetAll()
            .Select(x => new OrderDetailModel(x.Id, x.OrderId, x.ProductId, x.Price, x.ProductAmount));
    }

    public AbstractModel GetById(int id)
    {
        if (id <= 0)
        {
            throw new ArgumentException("OrderDetail Id must be greater than zero.", nameof(id));
        }

        var x = this.repository.GetById(id);
        if (x == null)
        {
            throw new KeyNotFoundException($"OrderDetail with Id {id} not found.");
        }

        return new OrderDetailModel(
            x.Id,
            x.OrderId,
            x.ProductId,
            x.Price,
            x.ProductAmount);
    }

    public void Update(AbstractModel model)
    {
        if (model is not OrderDetailModel x)
        {
            throw new ArgumentException("Model must be OrderDetailModel.", nameof(model));
        }

        if (x.Id <= 0)
        {
            throw new ArgumentException("OrderDetail Id must be greater than zero.", nameof(model));
        }

        if (x.OrderId <= 0)
        {
            throw new ArgumentException("OrderId must be greater than zero.", nameof(model));
        }

        if (x.ProductId <= 0)
        {
            throw new ArgumentException("ProductId must be greater than zero.", nameof(model));
        }

        if (x.ProductAmount <= 0)
        {
            throw new ArgumentException("ProductAmount must be greater than zero.", nameof(model));
        }

        if (x.Price < 0)
        {
            throw new ArgumentException("Price cannot be negative.", nameof(model));
        }

        var entity = this.repository.GetById(x.Id);
        if (entity == null)
        {
            throw new KeyNotFoundException($"OrderDetail with Id {x.Id} not found.");
        }

        var order = this.context.CustomerOrders.FirstOrDefault(o => o.Id == x.OrderId);
        if (order == null)
        {
            throw new KeyNotFoundException($"CustomerOrder with Id {x.OrderId} not found.");
        }

        var product = this.context.Products.FirstOrDefault(p => p.Id == x.ProductId);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with Id {x.ProductId} not found.");
        }

        entity.OrderId = x.OrderId;
        entity.ProductId = x.ProductId;
        entity.Price = x.Price;
        entity.ProductAmount = x.ProductAmount;

        this.repository.Update(entity);
    }

    public IEnumerable<AbstractModel> GetAllByOrderId(int orderId)
    {
        if (orderId <= 0)
        {
            throw new ArgumentException("OrderId must be greater than zero.", nameof(orderId));
        }

        var orderExists = this.context.CustomerOrders.Any(o => o.Id == orderId);
        if (!orderExists)
        {
            throw new KeyNotFoundException($"CustomerOrder with Id {orderId} not found.");
        }

        return this.repository
            .GetAll()
            .Where(x => x.OrderId == orderId)
            .Select(x => new OrderDetailModel(
                x.Id,
                x.OrderId,
                x.ProductId,
                x.Price,
                x.ProductAmount));
    }

    public OrderDetailModel AddItemToOrder(int orderId, int productId, int quantity)
    {
        if (orderId <= 0)
        {
            throw new ArgumentException("Order Id must be greater than zero.", nameof(orderId));
        }

        if (productId <= 0)
        {
            throw new ArgumentException("Product Id must be greater than zero.", nameof(productId));
        }

        if (quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.", nameof(quantity));
        }

        var order = this.context.CustomerOrders.FirstOrDefault(o => o.Id == orderId);
        if (order == null)
        {
            throw new KeyNotFoundException($"CustomerOrder with Id {orderId} not found.");
        }

        var product = this.context.Products.FirstOrDefault(p => p.Id == productId);
        if (product == null)
        {
            throw new KeyNotFoundException($"Product with Id {productId} not found.");
        }

        var entity = new OrderDetail(
            id: 0,
            orderId: orderId,
            productId: productId,
            price: product.UnitPrice,
            amount: quantity);

        this.repository.Add(entity);

        return new OrderDetailModel(
            entity.Id,
            entity.OrderId,
            entity.ProductId,
            entity.Price,
            entity.ProductAmount);
    }
}