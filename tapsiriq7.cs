int[] reqemler = { 5, 7, 5, 9, 5, 1, 5 };
int axtar = 5;
int say = 0;

for (int i = 0; i < reqemler.Length; i++)
{
    if (reqemler[i] == axtar)
    {
        say++;
    }
}

Console.WriteLine(say);

// Cavab: 4