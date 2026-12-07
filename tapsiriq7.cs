int[] reqemler = { 1, 2, 3, 2, 4, 2 };
int axtar = 2;
int say = 0;

for (int i = 0; i < reqemler.Length; i++)
{
    if (reqemler[i] == axtar)
    {
        say++;
    }
}

Console.WriteLine(say);

// Cavab: 3