using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ConsoleApp.Handlers.ContextMenuHandlers;
using ConsoleApp.Helpers;
using ConsoleApp1;
using ConsoleMenu;
using StoreBLL.Models;
using StoreBLL.Services;
using StoreDAL.Data;

namespace ConsoleApp.Controllers
{
    public static class ProductController
    {
        private static StoreDbContext context = UserMenuController.Context;

        public static void AddProduct()
        {
            var service = new ProductService(context);

            Console.Clear();
            Console.WriteLine("=== Add new product ===");

            var model = InputHelper.ReadProductModel(context);

            try
            {
                service.Add(model);
                Console.WriteLine("Product successfully added.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while adding product: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void UpdateProduct()
        {
            var service = new ProductService(context);

            Console.Clear();
            Console.WriteLine("=== Update product ===");
            Console.Write("Input product Id: ");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid product Id.");
                Console.ReadKey(true);
                return;
            }

            var abstractModel = service.GetById(id);
            var existing = abstractModel as ProductModel;
            if (existing == null)
            {
                Console.WriteLine("Product not found.");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Current title:      {existing.TitleName}");
            Console.WriteLine($"Current Product Manufacture:  {existing.ManufacturerName}");
            Console.WriteLine($"Current price:     {existing.UnitPrice.ToString(CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Current desc:      {existing.Description}");
            Console.WriteLine();

            var newModel = InputHelper.ReadProductModel(context);
            newModel.Id = existing.Id;

            try
            {
                service.Update(newModel);
                Console.WriteLine("Product successfully updated.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while updating product: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void DeleteProduct()
        {
            var service = new ProductService(context);

            Console.Clear();
            Console.WriteLine("=== Delete product ===");
            Console.Write("Input product Id: ");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid product Id.");
                Console.ReadKey(true);
                return;
            }

            try
            {
                service.Delete(id);
                Console.WriteLine("Product successfully deleted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while deleting product: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void ShowProduct()
        {
            var service = new ProductService(context);

            Console.Clear();
            Console.WriteLine("=== Show product ===");
            Console.Write("Input product Id: ");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid product Id.");
                Console.ReadKey(true);
                return;
            }

            var abstractModel = service.GetById(id);
            var product = abstractModel as ProductModel;
            if (product == null)
            {
                Console.WriteLine("Product not found.");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Id:          {product.Id}");
            Console.WriteLine($"Title:        {product.TitleName}");
            Console.WriteLine($"Manufacture Id: {product.ManufacturerName}");
            Console.WriteLine($"Price:       {product.UnitPrice.ToString(CultureInfo.InvariantCulture)}");
            Console.WriteLine($"Description: {product.Description}");
            Console.ReadKey(true);
        }

        public static void ShowAllProductsByUser()
        {
            var service = new ProductService(context);

            Func<AbstractModel> readModel = () => InputHelper.ReadProductModel(context);

            ContextMenu menu = UserMenuController.CurrentRole switch
            {
                UserRoles.RegistredCustomer => new ContextMenu(
                    new ShoppingContextMenuHandler(service, readModel).GenerateMenuItems,
                    service.GetAll),
                UserRoles.Administrator => new ContextMenu(
                    new ShoppingContextMenuHandler(service, readModel).GenerateMenuItems,
                    service.GetAll),

                _ => new ContextMenu(
                    new GuestContextMenuHandler(service, readModel).GenerateMenuItems,
                    service.GetAll)
            };
            menu.Run();
        }

        public static void ShowAllProductsByAdmin()
        {
            var service = new ProductService(context);

            Func<AbstractModel> readModel = () => InputHelper.ReadProductModel(context);

            ContextMenu menu = new ContextMenu(
                new AdminContextMenuHandler(service, readModel),
                service.GetAll);
            menu.Run();
        }

        public static void AddCategory()
        {
            var service = new CategoryService(context);

            Console.Clear();
            Console.WriteLine("=== Add new category ===");

            var model = InputHelper.ReadCategoryiModel();

            try
            {
                service.Add(model);
                Console.WriteLine("Category successfully added.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while adding category: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void UpdateCategory()
        {
            var service = new CategoryService(context);

            Console.Clear();
            Console.WriteLine("=== Update category ===");
            Console.Write("Input category Id: ");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid category Id.");
                Console.ReadKey(true);
                return;
            }

            var abstractModel = service.GetById(id);
            var existing = abstractModel as CategoryModel;
            if (existing == null)
            {
                Console.WriteLine("Category not found.");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Current name: {existing.Name}");
            Console.WriteLine();

            var newModel = InputHelper.ReadCategoryiModel();

            newModel.Id = existing.Id;

            try
            {
                service.Update(newModel);
                Console.WriteLine("Category successfully updated.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while updating category: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void DeleteCategory()
        {
            var service = new CategoryService(context);

            Console.Clear();
            Console.WriteLine("=== Delete Category ===");
            Console.Write("Input category Id: ");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid category Id.");
                Console.ReadKey(true);
                return;
            }

            try
            {
                service.Delete(id);
                Console.WriteLine("Category successfully deleted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while deleting category: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void ShowAllCategories()
        {
            var service = new CategoryService(context);
            var menu = new ContextMenu(
                new AdminContextMenuHandler(service, InputHelper.ReadUserModel),
                service.GetAll);
            menu.Run();
        }

        public static void AddProductTitle()
        {
            var service = new ProductTitleService(context);

            Console.Clear();
            Console.WriteLine("=== Add new product title ===");

            var model = InputHelper.ReadProductTitleModel();

            try
            {
                service.Add(model);
                Console.WriteLine("Product title successfully added.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while adding product title: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void UpdateProductTitle()
        {
            var service = new ProductTitleService(context);

            Console.Clear();
            Console.WriteLine("=== Update product title ===");
            Console.Write("Input title Id: ");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid title Id.");
                Console.ReadKey(true);
                return;
            }

            var abstractModel = service.GetById(id);
            var existing = abstractModel as ProductTitleModel;
            if (existing == null)
            {
                Console.WriteLine("Product title not found.");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Current title:      {existing.Title}");
            Console.WriteLine($"Current categoryId: {existing.CategoryId}");
            Console.WriteLine();

            var newModel = InputHelper.ReadProductTitleModel();
            newModel.Id = existing.Id;

            try
            {
                service.Update(newModel);
                Console.WriteLine("Product title successfully updated.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while updating product title: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void DeleteProductTitle()
        {
            var service = new ProductTitleService(context);

            Console.Clear();
            Console.WriteLine("=== Delete Product Title ===");
            Console.Write("Input title Id: ");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid title Id.");
                Console.ReadKey(true);
                return;
            }

            try
            {
                service.Delete(id);
                Console.WriteLine("Title successfully deleted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while deleting product title: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void ShowAllProductTitles()
        {
            var service = new ProductTitleService(context);
            var menu = new ContextMenu(
                new AdminContextMenuHandler(service, InputHelper.ReadUserModel),
                service.GetAll);
            menu.Run();
        }

        public static void AddManufacturer()
        {
            var service = new ManufacturerService(context);

            Console.Clear();
            Console.WriteLine("=== Add new manufacturer ===");

            var model = InputHelper.ReadManufacturerModel();

            try
            {
                service.Add(model);
                Console.WriteLine("Manufacturer successfully added.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while adding manufacturer: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void UpdateManufacturer()
        {
            var service = new ManufacturerService(context);

            Console.Clear();
            Console.WriteLine("=== Update manufacturer ===");
            Console.Write("Input manufacturer Id: ");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid manufacturer Id.");
                Console.ReadKey(true);
                return;
            }

            var abstractModel = service.GetById(id);
            var existing = abstractModel as ManufacturerModel;
            if (existing == null)
            {
                Console.WriteLine("Manufacturer not found.");
                Console.ReadKey(true);
                return;
            }

            Console.WriteLine();
            Console.WriteLine($"Current name: {existing.Name}");
            Console.WriteLine();

            var newModel = InputHelper.ReadManufacturerModel();
            newModel.Id = existing.Id;

            try
            {
                service.Update(newModel);
                Console.WriteLine("Manufacturer successfully updated.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while updating manufacturer: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void DeleteManufacturer()
        {
            var service = new ManufacturerService(context);

            Console.Clear();
            Console.WriteLine("=== Delete Manufacturer ===");
            Console.Write("Input manufacturer Id: ");

            if (!int.TryParse(Console.ReadLine(), out var id))
            {
                Console.WriteLine("Invalid manufacturer Id.");
                Console.ReadKey(true);
                return;
            }

            try
            {
                service.Delete(id);
                Console.WriteLine("Manufacturer successfully deleted.");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error while deleting category: {ex.Message}");
            }

            Console.ReadKey(true);
        }

        public static void ShowAllManufacturers()
        {
            var service = new ManufacturerService(context);
            var menu = new ContextMenu(
                new AdminContextMenuHandler(service, InputHelper.ReadUserModel),
                service.GetAll);
            menu.Run();
        }
    }
}