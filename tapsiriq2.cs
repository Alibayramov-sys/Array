int[] reqemler = { 4, 9, 2, 7, 5 };
int enBoyuk = reqemler[0];

for (int i = 0; i < reqemler.Length; i++)
{

     if ( reqemler[i] > enBoyuk)
     {
      
          enBoyuk = reqemler[i];
 
      }
}

Console.WriteLine(enBoyuk);

// Cavab : 9