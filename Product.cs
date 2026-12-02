/// <summary>Класс товара магазина для расчёта стоимости.</summary>
class Product
{
    public string Name;                  // public
    protected string _category = "";     // protected
    private decimal _price;              // private
    private int _stock;                  // private

    public Product(string name, string category, decimal price, int stock)
    {
        Name = name;

        // Валидация через свойства (инварианты)
        Category = category;
        Price = price;
        Stock = stock;
    }

    // === ГЕТТЕРЫ И СЕТТЕРЫ С ИНВАРИАНТАМИ ===

    public string Category
    {
        get { return _category; }
        set
        {
            // Инвариант: категория — непустая строка
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Категория не может быть пустой!");
            _category = value.Trim();
        }
    }

    public decimal Price
    {
        get { return _price; }
        set
        {
            // Инвариант: цена > 0
            if (value <= 0)
                throw new ArgumentException($"Цена должна быть положительной! Получено: {value}");
            _price = value;
        }
    }

    public int Stock
    {
        get { return _stock; }
        set
        {
            // Инвариант: остаток на складе >= 0
            if (value < 0)
                throw new ArgumentException($"Остаток на складе не может быть отрицательным! Получено: {value}");
            _stock = value;
        }
    }
}
