namespace Iterator;

public class DinerMenuIterator : IIterator<MenuItem>
{
    MenuItem[] menuItems;
    
    int position = 0;

    public DinerMenuIterator(MenuItem[] items)
    {
        this.menuItems = items;
    }

    public MenuItem Next()
    {
        MenuItem item = menuItems[position];
        position++;
        return item;
    }
    public bool HasNext()
    {
        return position < menuItems.Length && menuItems[position] != null;

    }
}