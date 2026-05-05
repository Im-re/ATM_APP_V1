using static Account;

while (true)
{
    Console.WriteLine("Insert the card into the ATM or go to work. for INSERT. \"I\" for go to JOB. \"J\"");
    string answer = Console.ReadLine();
    if (answer == "I" || answer == "i")
    {
        PINSystem atm = new PINSystem();
        atm.askpin();
    }
    else if (answer == "J" || answer == "j")
    {
        Console.WriteLine("You walk away from ATM ang go to work");
        Money.CashinPocket += 30;
    }
    else
    {
        Console.WriteLine("Invalid Answer. Please enter 'Y' for Yes or 'N' for No.");
    }
}
public class PINSystem
{
    int attemptsLeft = 3;
    private string pin = "3131";

    public bool askpin()
    {
        while (true)
        {
            Console.WriteLine("Please enter your PIN:");
            string inputPin = Console.ReadLine();
            if (inputPin == pin)
            { 
            Account act = new Account();
                act.atmMenu();
                return true;
            }
            else
            {
                attemptsLeft--;
                Console.WriteLine("Incorrect PIN. Access denied. You have " + attemptsLeft + " attempts left.");
            }
            if (attemptsLeft == 0)
            {
                Console.WriteLine("Card is blocked. Please contact your bank.");
                break ;
            }
           
        } 
        return false;
    }
}


public class Account
{
    public bool atmMenu()
    {
        while (true)
        {
            Console.WriteLine("Welcome To Your Account   ");
            Console.WriteLine("if you Want to check your Balance press \"1\"");
            Console.WriteLine("if you Want to Deposit press \"2\"");
            Console.WriteLine("and if you want to Get Cash press \"3\"");
           
            string Processo = Console.ReadLine();
            if (int.TryParse(Processo, out int Process))
            {
                if (Process == 1)
                {
                    Console.WriteLine("Your Balance is: " + Money.AccountBalance);
                    Console.WriteLine("");
                }
                else if (Process == 2)
                {
                    while (true)
                    {
                        Console.Write("How much do you want to deposit");
                        string deposits = Console.ReadLine();
                        if (int.TryParse(deposits, out int deposit))
                        {
                            if (deposit < 10 || deposit > 1000)
                            {
                                Console.WriteLine("Please deposit min 10 or max 1000 cash");
                            }
                            else if (deposit > Money.CashinPocket)
                            {
                                Console.WriteLine("You dont have money in your pocket");
                            }

                            else
                            {
                                Money.AccountBalance += deposit;
                                Money.CashinPocket -= deposit;
                                break;
                                
                            }
                        }
                    }
                }
                else if (Process == 3)
                {
                    Console.Write("Please specify how much money you wish to withdraw: ");
                    string getCashS = Console.ReadLine();
                    if (int.TryParse(getCashS, out int getCash))
                    {
                        if (getCash < 10 || getCash > 1000)
                        {
                            Console.WriteLine("Please withdraw min 10 max 1000 cash");
                        }
                        else if (getCash > Money.AccountBalance)
                        {
                            Console.WriteLine("You dont have that money at your Account");
                        }
                        else
                        {
                            Money.AccountBalance -= getCash;
                            Money.CashinPocket += getCash;
                            break;
                        }
                    }
                }
                else 
                {
                    Console.WriteLine("Invalid option.");
                }
            }
        }
        return false;
    }
    public static class Money
    {
        public static int AccountBalance = 100;
        public static int CashinPocket = 50;
    }


}