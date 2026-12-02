class Product
{
    public string Name;
    protected string _category;
    private decimal _price;
    private int _stock;

    public Product(string name, string category, decimal price, int stock)
    {
        Name = name;
        _category = category;
        _price = price;
        _stock = stock;
    }
}
