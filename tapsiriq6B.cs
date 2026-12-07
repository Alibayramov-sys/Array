int[] reqemler = { 3, -5, 0, 7, -2 };

for (int i = 0; i < reqemler.Length; i++)
{
    if (reqemler[i] >= 0)
    {
        reqemler[i] = reqemler[i] + 2;
    }
    Console.WriteLine(reqemler[i]);
}

// Cavab: 5 -5 2 9 -2