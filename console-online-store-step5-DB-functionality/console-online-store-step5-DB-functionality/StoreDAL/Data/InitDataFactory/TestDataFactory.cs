namespace StoreDAL.Data.InitDataFactory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreDAL.Entities;

public class TestDataFactory : AbstractDataFactory
{
    public override Category[] GetCategoryData()
    {
        return new[]
        {
            new Category(1, "fruits"),
            new Category(2, "water"),
            new Category(3, "vegetables"),
            new Category(4, "seafood"),
            new Category(5, "meet"),
            new Category(6, "grocery"),
            new Category(7, "milk food"),
            new Category(8, "smartphones"),
            new Category(9, "laptop"),
            new Category(10, "photocameras"),
            new Category(11, "kitchen accesories"),
            new Category(12, "spices"),
            new Category(13, "Juice"),
            new Category(14, "alcohol drinks"),
        };
    }

    public override CustomerOrder[] GetCustomerOrderData()
    {
        return new[]
        {
            new CustomerOrder(1, "2024-01-10 10:10:10", 2, 8),
            new CustomerOrder(2, "2023-05-20 16:11:50", 3, 4),
            new CustomerOrder(3, "2024-02-05 18:45:00", 2, 1),
        };
    }

    public override Manufacturer[] GetManufacturerData()
    {
        return new[]
        {
            new Manufacturer(1, "Fresh Fruit Ltd."),
            new Manufacturer(2, "OceanSeafood"),
            new Manufacturer(3, "TechCorp"),
            new Manufacturer(4, "DairyFarm"),
        };
    }

    public override OrderDetail[] GetOrderDetailData()
    {
        return new[]
        {
            new OrderDetail(1, 1, 1, 1.50m, 2),
            new OrderDetail(2, 1, 3, 0.99m, 3),

            new OrderDetail(3, 2, 4, 499.00m, 1),
            new OrderDetail(4, 2, 5, 899.00m, 1),

            new OrderDetail(5, 3, 2, 1.20m, 5),
        };
    }

    public override OrderState[] GetOrderStateData()
    {
        return new[]
        {
            new OrderState(1, "New Order"),
            new OrderState(2, "Cancelled by user"),
            new OrderState(3, "Cancelled by administrator"),
            new OrderState(4, "Confirmed"),
            new OrderState(5, "Moved to delivery company"),
            new OrderState(6, "In delivery"),
            new OrderState(7, "Delivered to client"),
            new OrderState(8, "Delivery confirmed by client"),
        };
    }

    public override Product[] GetProductData()
    {
        return new[]
        {
            new Product(1, 1,        1,              "Fresh apples",        1.50m),
            new Product(2, 2,        1,              "Sweet bananas",       1.20m),
            new Product(3, 3,        4,              "Whole milk 1L",       0.99m),
            new Product(4, 4,        3,              "Mid-range smartphone", 499.00m),
            new Product(5, 5,        3,              "Lightweight laptop",  899.00m),
        };
    }

    public override ProductTitle[] GetProductTitleData()
    {
        return new[]
        {
            new ProductTitle(1, "Apple Golden", 1),
            new ProductTitle(2, "Banana Cavendish", 1),
            new ProductTitle(3, "Whole Milk 1L", 7),
            new ProductTitle(4, "Smartphone X100", 8),
            new ProductTitle(5, "Ultrabook 14", 9),
        };
    }

    public override User[] GetUserData()
    {
        return new[]
        {
            new User(1, "John", "Smith", "admin", "admin", 1),
            new User(2, "Alice", "Brown", "alice", "alice123", 2),
            new User(3, "Bob", "Green", "bob", "bob123", 2),
        };
    }

    public override UserRole[] GetUserRoleData()
    {
        return new[]
        {
            new UserRole(1, "Admin"),
            new UserRole(2, "Registered"),
            new UserRole(3, "Guest"),
        };
    }
}
