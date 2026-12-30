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


if (!isLogined)
{
    Environment.Exit(0);
}

decimal balance = 15000;

byte BankNotes200 = 20;
byte BankNotes100 = 30;

short DailyLimit = 0;

while (true)
{
    Console.WriteLine();
    Console.WriteLine("1. Check Balance   2. Withdraw Cash   3. Deposit Cash   4. Exit");
    Console.Write("Choose: ");
    string choice = Console.ReadLine()!;

    if(choice == "1")
    {
        Console.WriteLine("Your balance is: " + balance);
    }
    else if (choice == "2")
    {
        byte notes100 = 0;
        byte notes200 = 0;

        Console.Write("Enter amount to withdraw: ");
        decimal amount;
        if (!decimal.TryParse(Console.ReadLine(), out amount))
        {
            Console.WriteLine("Invalid amount.");
            continue;
        }

        if (amount%100==0)
        {
            if(amount>=100 && amount<=5000)
            {

                if(amount+DailyLimit<=10000)
                {

                    if(amount<=balance)
                    {
                        notes200 = (byte)(amount / 200);
                        notes100 = (byte)((amount % 200) / 100);

                        if(notes200 > BankNotes200)
                        {
                            notes200 = BankNotes200;
                            notes100 = (byte)((amount - (notes200 * 200)) / 100);
                        }



                        if (notes200 <= BankNotes200 && notes100 <= BankNotes100)
                        {
                            balance -= amount;
                            DailyLimit += (short)amount;
                            BankNotes200 -= notes200;
                            BankNotes100 -= notes100;
                           
                            Console.WriteLine("Take: " + notes200 + " x 200 and " + notes100 + " x 100");
                        }
                        else
                        {
                            Console.WriteLine("ATM does not have enough banknotes to dispense this amount.");
                        }

                    }
                    else
                    {
                        Console.WriteLine("Insufficient balance.");
                    }

                }
                else
                {
                    Console.WriteLine("Daily limit exceeded. You can withdraw up to 10000 per day.");

                }




            }
            else
            {
                Console.WriteLine("The amount must be between 100 and 5000.");
            }

        }
        else
        {
            Console.WriteLine("The amount must be a multiple of 100.");
        }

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