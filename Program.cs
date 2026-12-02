using Spectre.Console;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;

        // Создание трёх товаров
        Product p1 = new Product("Ноутбук Lenovo", "Электроника", 55000m, 8);
        Product p2 = new Product("Футболка", "Одежда", 1200m, 50);
        Product p3 = new Product("Кофе в зёрнах", "Продукты", 650m, 120);

        // Заказ: товар и количество единиц
        var order = new List<(Product Item, int Quantity)> { (p1, 2), (p2, 12), (p3, 25) };

        AnsiConsole.MarkupLine("[bold yellow]=== ИНФОРМАЦИЯ О ТОВАРАХ ===[/]");
        foreach (var (item, qty) in order)
            item.DisplayInfo(qty);

        AnsiConsole.MarkupLine("\n[bold yellow]=== ПРОДАЖА ТОВАРА ===[/]");
        p1.Sell(3);
        p1.Sell(10);

        AnsiConsole.MarkupLine("\n[bold yellow]=== ПОПОЛНЕНИЕ СКЛАДА ===[/]");
        p3.Restock(30);

        AnsiConsole.MarkupLine("\n[bold yellow]=== ИТОГОВАЯ ЗАДАЧА ===[/]");
        var cheapest = order.OrderBy(o => o.Item.CalculateTotal(o.Quantity)).First();
        var priciest = order.OrderByDescending(o => o.Item.CalculateTotal(o.Quantity)).First();
        Console.WriteLine($"  Самая дешёвая позиция: {cheapest.Item.Name} ({cheapest.Item.CalculateTotal(cheapest.Quantity):F2} руб.)");
        Console.WriteLine($"  Самая дорогая позиция: {priciest.Item.Name} ({priciest.Item.CalculateTotal(priciest.Quantity):F2} руб.)");

        decimal totalOrder = order.Sum(o => o.Item.CalculateTotal(o.Quantity));
        Console.WriteLine($"\n  Общая сумма заказа с НДС и скидками: {totalOrder:F2} руб.");

        AnsiConsole.MarkupLine("\n[bold yellow]=== ПРОВЕРКА ИНВАРИАНТОВ ===[/]");
        try
        {
            Product bad = new Product("Тест", "", 100m, 5);   // пустая категория
        }
        catch (ArgumentException e)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка: {Markup.Escape(e.Message)}[/]");
        }

        try
        {
            p1.Price = -100m;   // отрицательная цена
        }
        catch (ArgumentException e)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка: {Markup.Escape(e.Message)}[/]");
        }

        try
        {
            p1.Stock = -5;      // отрицательный остаток
        }
        catch (ArgumentException e)
        {
            AnsiConsole.MarkupLine($"[red]Ошибка: {Markup.Escape(e.Message)}[/]");
        }
    }
}
