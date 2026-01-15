using ConsoleApp.Controllers;
using ConsoleApp.Services;
using ConsoleApp1;
using StoreDAL.Data;
using StoreDAL.Entities;

namespace ConsoleMenu.Builder;

public class AdminMainMenu : AbstractMenuCreator
{
    public override (ConsoleKey id, string caption, Action action)[] GetMenuItems(StoreDbContext context)
    {
        (ConsoleKey id, string caption, Action action)[] array =
            {
                (ConsoleKey.F1, "Logout", UserMenuController.Logout),
                (ConsoleKey.F2, "Show product list", ProductController.ShowAllProductsByAdmin),
                (ConsoleKey.F3, "Add products", ProductController.AddProduct),
                (ConsoleKey.F4, "Show order list", ShopController.ShowAllOrders),
                (ConsoleKey.F5, "Change order status", ShopController.ChangeOrderStatus),
                (ConsoleKey.F6, "Show and change list users", UserController.ShowAllUsers),
                (ConsoleKey.F7, "Show category list", ProductController.ShowAllProductsByUser),
                (ConsoleKey.F8, "Show product titles list", ProductController.ShowAllProductTitles),
                (ConsoleKey.F9, "Show manufacturers list ", ProductController.ShowAllManufacturers),
                (ConsoleKey.F10, "Show users list", UserController.ShowAllUsers),
            };
        return array;
    }
}