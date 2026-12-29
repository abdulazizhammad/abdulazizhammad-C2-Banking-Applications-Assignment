bool isLogined = false;
string PIN = "1234";
byte attemptes = 3;

for (int attempte=1; attempte <=3; attempte++)
{
    Console.Write("Enter PIN: ");

   string ReadPIN= Console.ReadLine();

    if(ReadPIN==PIN)
    {
        isLogined = true;
        break;
    }
    else
    {
        attemptes--;
        Console.Write("Wrong PIN. Attempts left: "+attemptes);
        Console.WriteLine();
    }

}