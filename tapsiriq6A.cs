int[] reqemler = { 10, 20, 30, 40, 50, 60 };
int axtar = 50;
int netice = -1;

for (int i = 0; i < reqemler.Length; i++)
{
    if (reqemler[i] == axtar)
    {
        netice = i;
        break;
    }
}

Console.WriteLine(netice);

// Cavab: 4