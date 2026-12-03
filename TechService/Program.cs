using Microsoft.EntityFrameworkCore;
using TechService.Data;

namespace TechService
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new TechServiceDbContext();

            

        }

        static void PrintCustomersAndDevices(TechServiceDbContext context)
        {

            var customers = context.Customers
                .Select(c => new
                {
                    Name = c.Name,
                    Devices = c.Devices.Select(d => new { d.Brand, d.Model })
                })
                .ToList();

            foreach (var customer in customers)
            {
                Console.WriteLine($"Клиент: {customer.Name}");

                foreach (var device in customer.Devices)
                {
                    Console.WriteLine($"  {device.Brand} {device.Model}");
                }
            }


        }
        static void PrintIncompleteOrders(TechServiceDbContext context)
        {
            var orders = context.RepairOrders
                .Include(r => r.Device)
                .ThenInclude(d => d.Customer)
                .Include(r => r.RepairTasks)
                .Where(r => !r.IsCompleted)
                .ToList();

            foreach (var order in orders)
            {
                Console.WriteLine($"Клиент: {order.Device.Customer.Name}");
                Console.WriteLine($"Устройство: {order.Device.Brand} {order.Device.Model}");
                Console.WriteLine($"Проблем: {order.ReportedProblem}");
                Console.WriteLine($"Дата: {order.CreatedOn:dd.MM.yyyy}");

                foreach (var task in order.RepairTasks)
                {
                    Console.WriteLine($"{task.Description} - {task.Price}");
                }

                Console.WriteLine($"Обща цена: {order.RepairTasks.Sum(t => t.Price)}");
            }
        }

        static void PrintRepairHistory(TechServiceDbContext context)
        {
            var orders = context.RepairOrders
                .Include(r => r.Device)
                .Where(r => r.Device.Brand == "Lenovo"
                    && r.Device.Model == "ThinkPad T480"
                    && r.Device.SerialNumber == "LT480-001")
                .OrderBy(r => r.CreatedOn)
                .ToList();

            foreach (var order in orders)
            {
                Console.WriteLine($"Проблем: {order.ReportedProblem}");
                Console.WriteLine($"Дата: {order.CreatedOn:dd.MM.yyyy}");
                Console.WriteLine($"Завършена: {order.IsCompleted}");
                Console.WriteLine();
            }
        }

    }
}