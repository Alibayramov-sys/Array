int n = int.Parse(Console.ReadLine());

while (n > 1 && n % 2 == 0)
{

    n = n / 2;

}

if (n == 1)
{ 
    Console.WriteLine("Quvvetidir");
}
else
{
    Console.WriteLine("Quvveti deyil");
}

// Input: 8, Output:Quvvetidir
// Input: 6, Output:Quvveti deyil 
