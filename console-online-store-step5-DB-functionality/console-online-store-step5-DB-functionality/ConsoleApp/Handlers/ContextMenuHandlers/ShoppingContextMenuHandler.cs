using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1;
using StoreBLL.Interfaces;
using StoreBLL.Models;
using StoreBLL.Services;

namespace ConsoleApp.Handlers.ContextMenuHandlers;

public class ShoppingContextMenuHandler : ContextMenuHandler
{
    public ShoppingContextMenuHandler(ICrud service, Func<AbstractModel> readModel)
        : base(service, readModel)
    {
    }

    public static void CreateOrder()
    {
        var context = UserMenuController.Context;

        if (UserMenuController.UserId == 0)
        {
            Console.WriteLine("Only logged in user can create an order.");
            Console.ReadKey(true);
            return;
        }

        var orderService = new CustomerOrderService(context);
        var orderDetailService = new OrderDetailService(context);
        var productService = new ProductService(context);

        CustomerOrderModel createdOrder;
        try
        {
            createdOrder = orderService.CreateNewOrderForUser(UserMenuController.UserId);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
        {
            Console.WriteLine(ex.Message);
            Console.ReadKey(true);
            return;
        }

        Console.WriteLine($"New order #{createdOrder.Id} created. Let's add products.");
        Console.WriteLine("Press Enter on empty line to finish adding items.");

        while (true)
        {
            Console.WriteLine();
            Console.Write("Input product ID to add to order (or empty to finish): ");
            var productIdRaw = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(productIdRaw))
            {
                break;
            }

            if (!int.TryParse(productIdRaw, out var productId))
            {
                Console.WriteLine("Invalid product ID.");
                continue;
            }

            ProductModel product;
            try
            {
                product = (ProductModel)productService.GetById(productId);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                Console.WriteLine(ex.Message);
                continue;
            }

            Console.WriteLine(
                $"Selected: {product.TitleName} [{product.ManufacturerName}] Price: {product.UnitPrice}");

            Console.Write("Enter quantity: ");
            if (!int.TryParse(Console.ReadLine(), out var quantity) || quantity <= 0)
            {
                Console.WriteLine("Invalid quantity.");
                continue;
            }

            try
            {
                orderDetailService.AddItemToOrder(createdOrder.Id, product.Id, quantity);
                Console.WriteLine($"{quantity} x {product.TitleName} added to order #{createdOrder.Id}.");
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                Console.WriteLine(ex.Message);
            }
        }

        Console.WriteLine();
        Console.WriteLine($"Order #{createdOrder.Id} creation finished.");
        Console.ReadKey(true);
    }

    public override (ConsoleKey id, string caption, Action action)[] GenerateMenuItems()
    {
        (ConsoleKey id, string caption, Action action)[] array =
        {
            (ConsoleKey.A, "Add item to chart and create order", CreateOrder),
        };
        return array;
    }
}