using ConsoleApp.Controllers;
using ConsoleApp.Services;
using ConsoleApp1;
using StoreDAL.Data;
using StoreDAL.Entities;

namespace ConsoleMenu.Builder;

public class UserMainMenu : AbstractMenuCreator
{
    public override (ConsoleKey id, string caption, Action action)[] GetMenuItems(StoreDbContext context)
    {
        (ConsoleKey id, string caption, Action action)[] array =
            {
                (ConsoleKey.F1, "Logout", UserMenuController.Logout),
                (ConsoleKey.F2, "Show product list", ProductController.ShowAllProductsByUser),
                (ConsoleKey.F3, "Show order list", ShopController.ShowAllOrders),
                (ConsoleKey.F4, "Cancel order", ShopController.CancelOrderByUser),
                (ConsoleKey.F5, "Confirm order delivery", ShopController.OrderReceived),
                (ConsoleKey.F6, "Change personal information", UserController.ChangeUserPersonalInformation),
            };
        return array;
    }
}