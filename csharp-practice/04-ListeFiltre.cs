// List<int> + foreach: count and sum of numbers greater than 50.
// Output: 2, 140

List<int> sayilar = new List<int> { 45, 80, 12, 60, 30 };
int sayac = 0;
int toplam = 0;

foreach (int s in sayilar)
{
    if (s > 50)
    {
        sayac = sayac + 1;
        toplam = toplam + s;
    }
}

Console.WriteLine(sayac);
Console.WriteLine(toplam);
