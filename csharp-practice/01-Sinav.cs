// Class with a constructor and two methods that return a value.
// Output: 38, 48

Sinav s = new Sinav(40, 8);
Console.WriteLine(s.Net());
Console.WriteLine(s.Toplam());

class Sinav
{
    public int Dogru;
    public int Yanlis;

    public Sinav(int D, int Y)
    {
        Dogru = D;
        Yanlis = Y;
    }

    public int Net()
    {
        return Dogru - Yanlis / 4;
    }

    public int Toplam()
    {
        return Dogru + Yanlis;
    }
}
