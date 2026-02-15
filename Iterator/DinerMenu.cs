using Iterator;

public class DinerMenu : IMenu
{
    private const int MAX = 5;
    private MenuItem[] _items = new MenuItem[MAX];
    private int numberOfItems = 0;

    public DinerMenu()
    {
        AddItem("Soup", "Hot soup", true,4);
        AddItem("Steak", "Big steak", false,12);
    }

    public void AddItem(string name, string desc,bool isVeg, double price)
    {
        _items[numberOfItems++] = new MenuItem(name, desc,isVeg, price);
    }

    public MenuItem[] GetItems() => _items;

    public IIterator<MenuItem> CreateIterator()
    {
        return new DinerMenuIterator(_items);
    }
}