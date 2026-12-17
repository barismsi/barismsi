// Class whose void methods change a field, plus one method that returns it.
// Output: 80

Kitap k = new Kitap(120);
k.OduncVer(30);
k.KitapGeldi(15);
k.OduncVer(25);
Console.WriteLine(k.KitapGoster());

class Kitap
{
    public int Stok;

    public Kitap(int miktar)
    {
        Stok = miktar;
    }

    public void KitapGeldi(int miktar)
    {
        Stok = Stok + miktar;
    }

    public void OduncVer(int miktar)
    {
        Stok = Stok - miktar;
    }

    public int KitapGoster()
    {
        return Stok;
    }
}
