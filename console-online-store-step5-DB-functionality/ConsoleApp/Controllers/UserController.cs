using System.Globalization;

namespace ConsoleApp.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp1;
using ConsoleApp.Controllers;
using ConsoleApp.Handlers.ContextMenuHandlers;
using ConsoleApp.Helpers;
using ConsoleMenu;
using StoreDAL.Data;
using StoreBLL.Models;
using StoreBLL.Services;

public static class UserController
{
    private static StoreDbContext context = UserMenuController.Context;

    public static void AddUser()
    {
        var service = new UserService(context);
        var model = InputHelper.ReadUserModel();
        if (context.Users.Any(u => u.Id == model.Id))
        {
            Console.WriteLine("User with this Id already exists");
        }

        if (string.IsNullOrWhiteSpace(model.Login) || string.IsNullOrWhiteSpace(model.Password))
        {
            Console.WriteLine("Invalid login or password.");
            Console.ReadKey(true);
            return;
        }

        if (context.Users.Any(u => u.Login == model.Login))
        {
            Console.WriteLine("User with this login already exists!");
            Console.ReadKey(true);
            return;
        }

        service.Add(model);
    }

    public static void ChangeUserPersonalInformation()
    {
        if (UserMenuController.UserId == 0)
        {
            Console.WriteLine("You must be logged in to change personal information.");
            Console.ReadKey(true);
            return;
        }

        var userService = new UserService(context);

        UserModel model;
        try
        {
            model = (UserModel)userService.GetById(UserMenuController.UserId);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            Console.ReadKey(true);
            return;
        }

        Console.Clear();
        Console.WriteLine("=== Change personal information ===");
        Console.WriteLine($"Current First Name: {model.Name}");
        Console.WriteLine($"Current Last Name:  {model.LastName}");
        Console.WriteLine($"Current Login:      {model.Login}");
        Console.WriteLine();

        Console.Write("New First Name (leave empty to keep current): ");
        var newFirstName = Console.ReadLine();

        Console.Write("New Last Name (leave empty to keep current): ");
        var newLastName = Console.ReadLine();

        Console.Write("New Login (leave empty to keep current): ");
        var newLogin = Console.ReadLine();

        Console.Write("New Password (leave empty to keep current): ");
        var newPassword = Console.ReadLine();

        try
        {
            userService.UpdatePersonalInfo(
                UserMenuController.UserId,
                newFirstName,
                newLastName,
                newLogin,
                newPassword);

            Console.WriteLine("Personal information updated.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadKey(true);
    }

    public static void UpdateUser()
    {
        var service = new UserService(context);
        var model = InputHelper.ReadUserModel();
        service.Update(model);
    }

    public static void DeleteUser()
    {
        var service = new UserService(context);
        Console.WriteLine("Input User Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        service.Delete(id);
    }

    public static void ShowUser()
    {
        var service = new UserService(context);
        Console.WriteLine("Input User Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        var user = service.GetById(id);
        Console.WriteLine(user?.ToString());
    }

    public static void ShowAllUsers()
    {
        var service = new UserService(context);
        var menu = new ContextMenu(
            new AdminContextMenuHandler(service, InputHelper.ReadUserModel),
            service.GetAll);
        menu.Run();
    }

    public static void AddUserRole()
    {
        var service = new UserRoleService(context);
        var model = InputHelper.ReadUserRoleModel();
        service.Add(model);
    }

    public static void UpdateUserRole()
    {
        var service = new UserRoleService(context);
        var model = InputHelper.ReadUserRoleModel();
        service.Update(model);
    }

    public static void DeleteUserRole()
    {
        var service = new UserRoleService(context);
        Console.WriteLine("Input User Role Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        service.Delete(id);
    }

    public static void ShowAllUserRoles()
    {
        var service = new UserRoleService(context);
        var menu = new ContextMenu(
            new AdminContextMenuHandler(service, InputHelper.ReadUserRoleModel),
            service.GetAll);
        menu.Run();
    }

    public static void AddProductTitle()
    {
        var service = new ProductTitleService(context);
        var model = InputHelper.ReadProductTitleModel();
        service.Add(model);
    }

    public static void UpdateProductTitle()
    {
        var service = new ProductTitleService(context);
        var model = InputHelper.ReadProductTitleModel();
        service.Update(model);
    }

    public static void DeleteProductTitle()
    {
        var service = new ProductTitleService(context);
        Console.WriteLine("Input Product Title Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        service.Delete(id);
    }

    public static void ShowAllProductTitles()
    {
        var service = new ProductTitleService(context);
        var menu = new ContextMenu(
            new AdminContextMenuHandler(service, InputHelper.ReadProductTitleModel),
            service.GetAll);
        menu.Run();
    }

    public static void AddManufacturer()
    {
        var service = new ManufacturerService(context);
        var model = InputHelper.ReadManufacturerModel();
        service.Add(model);
    }

    public static void UpdateManufacturer()
    {
        var service = new ManufacturerService(context);
        var model = InputHelper.ReadManufacturerModel();
        service.Update(model);
    }

    public static void DeleteManufacturer()
    {
        var service = new ManufacturerService(context);
        Console.WriteLine("Input Manufacturer Id");
        var id = int.Parse(Console.ReadLine() !, CultureInfo.InvariantCulture);
        service.Delete(id);
    }

    public static void ShowAllManufacturers()
    {
        var service = new ManufacturerService(context);
        var menu = new ContextMenu(
            new AdminContextMenuHandler(service, InputHelper.ReadManufacturerModel),
            service.GetAll);
        menu.Run();
    }
}
