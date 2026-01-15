using ConsoleApp1;
using StoreBLL.Services;

namespace ConsoleApp.Handlers.ContextMenuHandlers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreBLL.Interfaces;
using StoreBLL.Models;

public class OrderContextMenuHandler : ContextMenuHandler
{
    public OrderContextMenuHandler(ICrud service, Func<AbstractModel> readModel)
        : base(service, readModel)
    {
    }

    public void GetItemDetails()
    {
        Console.WriteLine("Input Order ID to view details:");
        var text = Console.ReadLine();

        if (!int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var orderId))
        {
            Console.WriteLine("Invalid Order Id.");
            Console.ReadKey(true);
            return;
        }

        CustomerOrderModel order;
        try
        {
            order = (CustomerOrderModel)this.service.GetById(orderId);
        }
        catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
        {
            Console.WriteLine(ex.Message);
            Console.ReadKey(true);
            return;
        }

        if (UserMenuController.CurrentRole == UserRoles.RegistredCustomer
            && order.UserId != UserMenuController.UserId)
        {
            Console.WriteLine("You can view details only for your own orders.");
            Console.ReadKey(true);
            return;
        }

        var detailService = new OrderDetailService(UserMenuController.Context);
        List<OrderDetailModel> details;

        try
        {
            details = detailService
                .GetAllByOrderId(orderId)
                .Cast<OrderDetailModel>()
                .ToList();
        }
        catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
        {
            Console.WriteLine(ex.Message);
            Console.ReadKey(true);
            return;
        }

        Console.Clear();
        Console.WriteLine("===== ORDER INFO =====");
        Console.WriteLine($"Order Id:      {order.Id}");
        Console.WriteLine($"Customer:      {order.UserFullName}");
        Console.WriteLine($"State:         {order.OrderStateId} — {order.OrderStateName}");
        Console.WriteLine($"Operation time:{order.OperationTime}");
        Console.WriteLine();

        Console.WriteLine("===== ORDER DETAILS =====");
        if (details.Count == 0)
        {
            Console.WriteLine("This order has no details.");
        }
        else
        {
            foreach (var d in details)
            {
                Console.WriteLine(
                    $"Detail Id: {d.Id} | ProductId: {d.ProductId} | Amount: {d.ProductAmount} | Price: {d.Price}");
            }
        }

        Console.WriteLine();
        Console.WriteLine("Press any key to return...");
        Console.ReadKey(true);
    }

    public override (ConsoleKey id, string caption, Action action)[] GenerateMenuItems()
    {
        (ConsoleKey id, string caption, Action action)[] array =
            {
                 (ConsoleKey.V, "View Details", this.GetItemDetails),
            };
        return array;
    }
}
