int[] reqemler = { 11, 22, 33, 44, 55 };
int axtar = 44;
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

// Cavab: 3