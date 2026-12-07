int n = int.Parse(Console.ReadLine());
int say = 0;

while (n > 0)
{
    n = n / 10;
    say++;
}

Console.WriteLine(say);

// Input: 23452, Output: 5