bool isLogined = false;
string PIN = "1234";
byte attemptes = 3;

for (int attempte=1; attempte <=3; attempte++)
{
    Console.Write("Enter PIN: ");

   string ReadPIN= Console.ReadLine()!;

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


if (!isLogined)
{
    Environment.Exit(0);
}

decimal balance = 15000;

while(true)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance   2. Withdraw Cash   3. Deposit Cash   4. Exit");
    Console.Write("Choose: ");
    string choice = Console.ReadLine()!;

    if(choice == "1")
    {
        
    }
    else if (choice == "2")
    {
    }
    else if (choice == "3")
    {
       
    }
    else if (choice == "4")
    {
        Environment.Exit(0);
    }
    else
    {
       Console.WriteLine();
       Console.WriteLine("A Wrong choice!");

    }




}