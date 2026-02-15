using Iterator;

public class PancakeHouseMenu : IMenu
{
    private List<MenuItem> _items = new();

    public PancakeHouseMenu()
    {
        _items.Add(new MenuItem("Pancake", "Sweet pancake", true,5.5));
        _items.Add(new MenuItem("Banana Pancake", "With banana", false, 6.5));
    }

    public List<MenuItem> GetItems() => _items;

    public IIterator<MenuItem> CreateIterator()
    {
        return new PancakeHouseMenuIterator(_items);
    }
}