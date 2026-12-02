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

    // === РАСЧЁТЫ ===

    public const decimal VatRate = 0.20m;   // НДС 20%

    private static void CheckQuantity(int quantity)
    {
        if (quantity <= 0)
            throw new ArgumentException($"Количество должно быть положительным! Получено: {quantity}");
    }

    /// <summary>Сумма без скидки: цена × количество.</summary>
    public decimal CalculateSubtotal(int quantity)
    {
        CheckQuantity(quantity);
        return _price * quantity;
    }

    /// <summary>Ставка скидки: от 5 шт. — 5%, от 10 шт. — 10%, от 20 шт. — 15%.</summary>
    public decimal CalculateDiscountRate(int quantity)
    {
        if (quantity >= 20) return 0.15m;
        if (quantity >= 10) return 0.10m;
        if (quantity >= 5) return 0.05m;
        return 0m;
    }

    /// <summary>Размер скидки в рублях.</summary>
    public decimal CalculateDiscount(int quantity)
    {
        return CalculateSubtotal(quantity) * CalculateDiscountRate(quantity);
    }

    /// <summary>НДС, начисляемый на сумму после скидки.</summary>
    public decimal CalculateVat(int quantity)
    {
        return (CalculateSubtotal(quantity) - CalculateDiscount(quantity)) * VatRate;
    }

    /// <summary>Итоговая стоимость = сумма − скидка + НДС.</summary>
    public decimal CalculateTotal(int quantity)
    {
        return CalculateSubtotal(quantity) - CalculateDiscount(quantity) + CalculateVat(quantity);
    }

    // === ИЗМЕНЕНИЕ СОСТОЯНИЯ ===

    public bool Sell(int quantity)
    {
        CheckQuantity(quantity);
        if (quantity > _stock)
        {
            Console.WriteLine($"  Недостаточно товара «{Name}»! В наличии: {_stock}, запрошено: {quantity}");
            return false;
        }
        _stock -= quantity;
        Console.WriteLine($"  Продано {quantity} шт. товара «{Name}». Остаток: {_stock}");
        return true;
    }

    public void Restock(int amount)
    {
        CheckQuantity(amount);
        _stock += amount;
        Console.WriteLine($"  Склад пополнен: «{Name}» +{amount} шт. Остаток: {_stock}");
    }

    // === ВЫВОД ИНФОРМАЦИИ ===

    public void DisplayInfo(int quantity)
    {
        Console.WriteLine($"\n{new string('=', 55)}");
        Console.WriteLine($"Товар: {Name}");
        Console.WriteLine($"  Категория: {_category}");
        Console.WriteLine($"  Цена за единицу: {_price:F2} руб.");
        Console.WriteLine($"  Остаток на складе: {_stock} шт.");
        Console.WriteLine($"  --- Расчёт для {quantity} шт. ---");
        Console.WriteLine($"  Сумма без скидки: {CalculateSubtotal(quantity):F2} руб.");
        Console.WriteLine($"  Скидка ({CalculateDiscountRate(quantity) * 100:F0}%): {CalculateDiscount(quantity):F2} руб.");
        Console.WriteLine($"  НДС ({VatRate * 100:F0}%): {CalculateVat(quantity):F2} руб.");
        Console.WriteLine($"  ИТОГО: {CalculateTotal(quantity):F2} руб.");
    }

    /// <summary>Уценка товара на заданный процент (от 0 до 100).</summary>
    public bool ApplyMarkdown(decimal percent)
    {
        if (percent <= 0 || percent >= 100)
        {
            Console.WriteLine("  Уценка должна быть больше 0 и меньше 100%!");
            return false;
        }
        _price = _price * (1 - percent / 100);
        Console.WriteLine($"  Применена уценка {percent}%. Новая цена: {_price:F2} руб.");
        return true;
    }
}
