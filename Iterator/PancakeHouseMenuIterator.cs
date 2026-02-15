using Iterator;

public class PancakeHouseMenuIterator : IIterator<MenuItem>
{
    private List<MenuItem> _items;
    private int position = 0;

    public PancakeHouseMenuIterator(List<MenuItem> items)
    {
        _items = items;
    }

    public bool HasNext() => position < _items.Count;

    public MenuItem Next() => _items[position++];
}