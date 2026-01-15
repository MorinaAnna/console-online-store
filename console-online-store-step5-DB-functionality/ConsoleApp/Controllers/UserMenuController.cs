using ConsoleMenu;
using ConsoleMenu.Builder;
using StoreBLL.Services;
using StoreDAL.Data;
using StoreDAL.Data.InitDataFactory;

namespace ConsoleApp1;

public enum UserRoles
{
    Guest,
    Administrator,
    RegistredCustomer,
}

public static class UserMenuController
{
    private static readonly Dictionary<UserRoles, Menu> RolesToMenu;
    private static int userId;
    private static UserRoles userRole;
    private static StoreDbContext context;

    static UserMenuController()
    {
        userId = 0;
        userRole = UserRoles.Guest;
        RolesToMenu = new Dictionary<UserRoles, Menu>();
        var factory = new StoreDbFactory(new TestDataFactory());
        context = factory.CreateContext();
        RolesToMenu.Add(UserRoles.Guest, new GuestMainMenu().Create(context));
        RolesToMenu.Add(UserRoles.RegistredCustomer, new UserMainMenu().Create(context));
        RolesToMenu.Add(UserRoles.Administrator, new AdminMainMenu().Create(context));
    }

    public static UserRoles CurrentRole => userRole;

    public static int UserId => userId;

    public static StoreDbContext Context
    {
        get { return context; }
    }

    public static void Register()
    {
        Console.Write("Login: ");
        var login = Console.ReadLine();

        Console.Write("Password: ");
        var password = Console.ReadLine();

        Console.Write("Name: ");
        var name = Console.ReadLine();

        Console.Write("Last name: ");
        var lastName = Console.ReadLine();

        var authService = new AuthService(context);

        try
        {
            var user = authService.Register(login!, password!, name!, lastName!);
            Console.WriteLine($"User {user.Name} {user.LastName} successfully registered!");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Registration error: {ex.Message}");
        }

        Console.ReadKey(true);
    }

    public static void Login()
    {
        Console.Write("Login: ");
        var login = Console.ReadLine();
        Console.Write("Password: ");
        var password = Console.ReadLine();

        var authService = new AuthService(context);

        try
        {
            var user = authService.Login(login!, password!);

            userId = user.Id;
            userRole = user.RoleId switch
            {
                1 => UserRoles.Administrator,
                2 => UserRoles.RegistredCustomer,
                _ => UserRoles.Guest
            };

            Console.WriteLine($"User {user.Login} logged in as {userRole}.");
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.ReadKey(true);
    }

    public static void Logout()
    {
        userId = 0;
        userRole = UserRoles.Guest;
    }

    public static void Start()
    {
        ConsoleKey resKey;
        bool updateItems = true;
        do
        {
                resKey = RolesToMenu[userRole].RunOnce(ref updateItems);
        }
        while (resKey != ConsoleKey.Escape);
    }
}