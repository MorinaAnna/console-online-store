using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp.Controllers;
using ConsoleApp.Handlers.ContextMenuHandlers;
using ConsoleApp.Helpers;
using ConsoleApp1;
using ConsoleMenu;
using StoreBLL.Models;
using StoreBLL.Services;
using StoreDAL.Data;
using StoreDAL.Entities;

namespace ConsoleApp.Services
{
    public static class ShopController
    {
        private static StoreDbContext context = UserMenuController.Context;

        public static void UpdateOrder()
        {
            var service = new OrderDetailService(context);
            var model = InputHelper.ReadOrderDetailModel();
            service.Update(model);
        }

        public static void CancelOrderByAdmin()
        {
            var service = new CustomerOrderService(context);
            var workflow = new OrderWorkflowService(context);

            Console.WriteLine("Input Order Id:");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid Order Id");
                Console.ReadKey(true);
                return;
            }

            CustomerOrderModel model;
            try
            {
                model = (CustomerOrderModel)service.GetById(id);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey(true);
                return;
            }

            if (!workflow.TryChangeStatus(model.Id, 3, out var error))
            {
                Console.WriteLine($"Cannot cancel order: {error}");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine($"Order {model.Id} was cancelled by administrator.");
            Console.ReadKey(true);
        }

        public static void CancelOrderByUser()
        {
            var service = new CustomerOrderService(context);
            var workflow = new OrderWorkflowService(context);

            Console.WriteLine("Input Order Id:");
            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid Order Id");
                Console.ReadKey(true);
                return;
            }

            CustomerOrderModel model;
            try
            {
                model = (CustomerOrderModel)service.GetById(id);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey(true);
                return;
            }

            if (model.UserId != UserMenuController.UserId)
            {
                Console.WriteLine("This user cant cancel this order.");
                Console.ReadKey(true);
                return;
            }

            if (!workflow.TryChangeStatus(model.Id, 2, out var error))
            {
                Console.WriteLine($"Cannot cancel order: {error}");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine($"Order {model.Id} was cancelled by user.");
            Console.ReadKey(true);
        }

        public static void DeleteOrder()
        {
            var service = new CustomerOrderService(context);
            Console.WriteLine("Input Order Id");
            var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
            service.Delete(id);
        }

        public static void ShowOrder()
        {
            var service = new CustomerOrderService(context);
            Console.WriteLine("Input Order Id");
            var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
            var model = service.GetById(id);
            Console.WriteLine(model?.ToString());
        }

        public static void ShowAllOrders()
        {
            var service = new CustomerOrderService(context);

            ContextMenu menu = UserMenuController.CurrentRole switch
            {
                UserRoles.Administrator =>
                    new ContextMenu(
                        new OrderContextMenuHandler(service, () => InputHelper.ReadCustomerOrderModel()).GenerateMenuItems,
                        service.GetAll),

                UserRoles.RegistredCustomer =>
                    new ContextMenu(
                        new OrderContextMenuHandler(service, () => InputHelper.ReadCustomerOrderModel()).GenerateMenuItems,
                        () => service.GetAllByCustomerId(UserMenuController.UserId)),

                UserRoles.Guest =>
                    new ContextMenu(
                        new OrderContextMenuHandler(service, () => InputHelper.ReadCustomerOrderModel()).GenerateMenuItems,
                        () => service.GetAllByCustomerId(UserMenuController.UserId)),
                _ => throw new ArgumentOutOfRangeException()
            };

            menu.Run();
        }

        public static void OrderReceived()
        {
            var orderService = new CustomerOrderService(context);
            var workflow = new OrderWorkflowService(context);

            Console.WriteLine("Input Order Id:");
            if (!int.TryParse(Console.ReadLine(), out var orderId))
            {
                Console.WriteLine("Invalid Order Id");
                Console.ReadKey(true);
                return;
            }

            CustomerOrderModel model;
            try
            {
                model = (CustomerOrderModel)orderService.GetById(orderId);
            }
            catch (Exception ex) when (ex is ArgumentException || ex is KeyNotFoundException)
            {
                Console.WriteLine(ex.Message);
                Console.ReadKey(true);
                return;
            }

            if (model.UserId != UserMenuController.UserId)
            {
                Console.WriteLine("You can confirm only your own orders.");
                Console.ReadKey(true);
                return;
            }

            if (!workflow.TryChangeStatus(model.Id, 8, out var error))
            {
                Console.WriteLine($"Cannot confirm receiving: {error}");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine($"Order {model.Id} was received by user.");
            Console.WriteLine("Order status changed to 'Delivery confirmed'.");
            Console.ReadKey(true);
        }

        public static void ChangeOrderStatus()
        {
           var orderService = new CustomerOrderService(context);
           var workflowService = new OrderWorkflowService(context);

           Console.Clear();
           Console.WriteLine("=== Change order status ===");

           Console.Write("Input Order Id: ");
           if (!int.TryParse(Console.ReadLine(), out var orderId))
           {
               Console.WriteLine("Invalid Order Id.");
               Console.ReadKey(true);
               return;
           }

           CustomerOrderModel orderModel;
           try
           {
               orderModel = (CustomerOrderModel)orderService.GetById(orderId);
           }
           catch (Exception ex)
           {
               Console.WriteLine(ex.Message);
               Console.ReadKey(true);
               return;
           }

           Console.WriteLine();
           Console.WriteLine($"Order Id: {orderModel.Id} {orderModel.UserFullName}");
           Console.WriteLine($"Current status Id: {orderModel.OrderStateId} {orderModel.OrderStateName}");

           var allowedNextStatuses = workflowService.GetAllowedNextStatuses(orderModel.OrderStateId);

           if (allowedNextStatuses.Length == 0)
           {
               Console.WriteLine("No allowed status transitions for this order.");
               Console.ReadKey(true);
               return;
           }

           Console.WriteLine("Allowed next status Ids:");
           foreach (var statusId in allowedNextStatuses)
           {
               var state = context.OrderStates.FirstOrDefault(s => s.Id == statusId);
               var stateName = state?.StateName ?? "Unknown";

               Console.WriteLine($" - {statusId} {stateName}");
           }

           Console.WriteLine();
           Console.Write("Input new status Id from the list above: ");
           if (!int.TryParse(Console.ReadLine(), out var newStatusId))
           {
               Console.WriteLine("Invalid status Id.");
               Console.ReadKey(true);
               return;
           }

           if (!allowedNextStatuses.Contains(newStatusId))
           {
               Console.WriteLine($"Status {newStatusId} is not allowed for current state {orderModel.OrderStateId}.");
               Console.ReadKey(true);
               return;
           }

           if (!workflowService.TryChangeStatus(orderId, newStatusId, out var error))
           {
               Console.WriteLine($"Cannot change status: {error}");
               Console.ReadKey(true);
               return;
           }

           Console.WriteLine("Order status successfully changed.");
           Console.ReadKey(true);
        }

        public static void AddOrderDetails()
        {
            var service = new OrderDetailService(context);
            var model = InputHelper.ReadOrderDetailModel();
            service.Add(model);
        }

        public static void DeleteOrderDetails()
        {
            var service = new OrderDetailService(context);
            Console.WriteLine("Input Order Details Id");
            var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
            service.Delete(id);
        }

        public static void ShowAllOrderDetails()
        {
            var service = new CustomerOrderService(context);
            var menu = new ContextMenu(
                new AdminContextMenuHandler(service, InputHelper.ReadOrderDetailModel),
                service.GetAll);
            menu.Run();
        }

        public static void ShowAllOrderStates()
        {
            var service = new CustomerOrderService(context);
            var menu = new ContextMenu(
                new AdminContextMenuHandler(service, InputHelper.ReadOrderStateModel),
                service.GetAll);
            menu.Run();
        }
    }
}
