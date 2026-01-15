namespace ConsoleApp.Handlers.ContextMenuHandlers;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using StoreBLL.Interfaces;
using StoreBLL.Models;

public class AdminContextMenuHandler : ContextMenuHandler
{
    public AdminContextMenuHandler(ICrud service, Func<AbstractModel> readModel)
        : base(service, readModel)
    {
    }

    public override (ConsoleKey id, string caption, Action action)[] GenerateMenuItems()
    {
        (ConsoleKey id, string caption, Action action)[] array =
        {
            (ConsoleKey.A, "Add Item", this.AddItem),
            (ConsoleKey.R, "Remove Item", this.RemoveItem),
            (ConsoleKey.E, "Edit Item", this.EditItem),
        };
        return array;
    }

    private void AddItem()
    {
        try
        {
            var model = this.readModel();

            this.service.Add(model);
            Console.WriteLine("Item added.");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
        catch (KeyNotFoundException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private void RemoveItem()
        {
            Console.WriteLine("Input record ID that will be removed");
            var input = Console.ReadLine();

            if (!int.TryParse(input, NumberStyles.Integer, CultureInfo.InvariantCulture, out var id))
            {
                Console.WriteLine("ID must be a valid integer. Operation cancelled.");
                return;
            }

            try
            {
                this.service.Delete(id);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }

    private void EditItem()
        {
            try
            {
                Console.WriteLine("Input record ID that will be edited");
                var input = Console.ReadLine();
                int id = int.Parse(input!, CultureInfo.InvariantCulture);

                var existing = this.service.GetById(id);
                if (existing == null)
                {
                    throw new KeyNotFoundException($"Record with Id {id} does not exist.");
                }

                var record = this.readModel();
                record.Id = id;

                this.service.Update(record);

                Console.WriteLine("Record updated.");
            }
            catch (FormatException)
            {
                Console.WriteLine("ID must be a number.");
            }
            catch (KeyNotFoundException ex)
            {
                Console.WriteLine(ex.Message);
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
}
