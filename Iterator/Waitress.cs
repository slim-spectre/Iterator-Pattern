using Iterator;

public class Waitress
{
    private IMenu _pancakeMenu;
    private IMenu _dinerMenu;

    public Waitress(IMenu pancakeMenu, IMenu dinerMenu)
    {
        _pancakeMenu = pancakeMenu;
        _dinerMenu = dinerMenu;
    }

    public void PrintMenu()
    {
        Print(_pancakeMenu.CreateIterator());
        Print(_dinerMenu.CreateIterator());
    }

    private void Print(IIterator<MenuItem> iterator)
    {
        while (iterator.HasNext())
        {
            Console.WriteLine(iterator.Next());
        }
    }
}