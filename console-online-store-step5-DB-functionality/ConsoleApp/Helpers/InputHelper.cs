namespace ConsoleApp.Helpers;
using StoreDAL.Data;
using System;
using System.Globalization;
using StoreBLL.Models;

internal static class InputHelper
{
    public static CategoryModel ReadCategoryiModel()
    {
        int id = 0;

        var name = ReadRequiredString("Input Category Name");

        return new CategoryModel(id, name);
    }

    public static OrderDetailModel ReadOrderDetailModel()
    {
        int id = 0;

        int orderId = ReadInt("Input Order Id");
        int productId = ReadInt("Input Product Id");
        int quantity = ReadInt("Input Quantity");
        decimal unitPrice = ReadDecimal("Input Unit Price");

        return new OrderDetailModel(id, orderId, productId, unitPrice, quantity);
    }

    public static ManufacturerModel ReadManufacturerModel()
    {
        int id = 0;

        var name = ReadRequiredString("Input Manufacturer Name");

        return new ManufacturerModel(id, name);
    }

    public static ProductTitleModel ReadProductTitleModel()
    {
        int id = 0;

        var title = ReadRequiredString("Input Product Title");
        int categoryId = ReadInt("Input Category Id");

        return new ProductTitleModel(id, title, categoryId);
    }

    public static UserModel ReadUserModel()
    {
        int id = 0;

        var firstName = ReadRequiredString("Input First Name");
        var lastName = ReadRequiredString("Input Last Name");
        var login = ReadRequiredString("Input Login");
        var password = ReadRequiredString("Input Password");
        int roleId = ReadInt("Input Role Id");

        return new UserModel(id, firstName, lastName, login, password, roleId);
    }

    public static OrderStateModel ReadOrderStateModel()
    {
        int id = 0;

        var name = ReadRequiredString("Input State Name");
        return new OrderStateModel(id, name);
    }

    public static UserRoleModel ReadUserRoleModel()
    {
        int id = 0;

        var name = ReadRequiredString("Input User Role Name");
        return new UserRoleModel(id, name);
    }

    public static ProductModel ReadProductModel(StoreDbContext context)
    {
        int id = 0;
        int titleId = ReadInt("Title Id:");
        int manufacturerId = ReadInt("Manufacturer Id:");
        string description = ReadRequiredString("Description:");
        decimal price = ReadDecimal("Unit Price:");

        return new ProductModel(id, titleId, manufacturerId, description, price, manufacturerName: string.Empty, titleName: string.Empty);
    }

    public static CustomerOrderModel ReadCustomerOrderModel()
    {
        int id = 0;

        int userId = ReadInt("Enter User Id:");
        int stateId = ReadInt("Enter Order State Id:");

        Console.WriteLine("Enter Operation Time (leave empty for Now):");
        string? timeInput = Console.ReadLine();

        string operationTime = string.IsNullOrWhiteSpace(timeInput)
            ? DateTime.Now.ToString(CultureInfo.InvariantCulture)
            : timeInput;

        return new CustomerOrderModel(
            id: id,
            operationTime: operationTime,
            userId: userId,
            orderStateId: stateId,
            customerName: string.Empty,
            orderStateName: string.Empty);
    }

    private static int ReadInt(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            var text = Console.ReadLine();

            if (int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            Console.WriteLine("Invalid number, try again.");
        }
    }

    private static decimal ReadDecimal(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            var text = Console.ReadLine();

            if (decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var value))
            {
                return value;
            }

            Console.WriteLine("Invalid decimal number, try again.");
        }
    }

    private static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            Console.WriteLine(prompt);
            var value = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }

            Console.WriteLine("Value cannot be empty, try again.");
        }
    }
}
