// One loop, two running values: count and sum of odd numbers from 1 to 10.
// Output: 5, 25

int sayac = 0;
int toplam = 0;

for (int i = 1; i <= 10; i = i + 2)
{
    sayac = sayac + 1;
    toplam = toplam + i;
}

Console.WriteLine(sayac);
Console.WriteLine(toplam);
