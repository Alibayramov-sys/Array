int[] reqemler = { 4, 9, 2, 7, 5 };
int enKicik = reqemler[0];

for (int i = 0; i < reqemler.Length; i++)
{
    if (reqemler[i] < enKicik)
    {
        enKicik = reqemler[i];
    }
}

Console.WriteLine(enKicik);

// Cavab: 2