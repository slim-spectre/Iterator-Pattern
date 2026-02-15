namespace Iterator;

public class MenuItem
{
    private readonly string _name;
    private readonly string _description;
    private readonly bool _isVegetarian;
    private readonly double _price;

    public MenuItem(string name, string description, bool isVegetarian,double price)
    {
        _name = name;
        _description = description;
        _isVegetarian = isVegetarian;
        _price = price;
    }
    public string GetName() => _name;
    public string GetDescription() => _description;
    public double GetPrice() => _price;
    public bool IsVegetarianItem() => _isVegetarian;
    
    public override string ToString()
    {
        return $"{_name} - {_price}$ ({_description}) isVegetarian {_isVegetarian}";
    }

}