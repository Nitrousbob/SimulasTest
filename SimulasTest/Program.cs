namespace SimulasTest
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Title = "Simulas Test";
            Chest chestState = Chest.locked;  //declares a variable chest of type ChestState and assigns it the value of Locked
            while (true)
            {
                Console.WriteLine($"The chest is {chestState}. What do you want to do? (open, close, unlock, lock)");
                string action = Console.ReadLine() ?? ""; //if the users input is null, it will be replaced with an empty string.
                BoxAction(action);
            }

            void BoxAction(string action)
            {
                switch (action)
                {
                    case "open":
                        if (chestState == Chest.closed)
                        {
                            Console.ForegroundColor = ConsoleColor.Green;
                            Console.WriteLine("You open the chest and find a treasure inside!");
                            chestState = Chest.open;
                        }
                        else if (chestState == Chest.locked)
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("The chest is locked. You can't open it.");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("The chest is already open.");
                        }
                        break;
                    case "close":
                        if (chestState == Chest.open)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("You close the chest.");
                            chestState = Chest.closed;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("The chest is not open, so you can't close it.");
                        }
                        break;
                    case "unlock":
                        if (chestState == Chest.locked)
                        {
                            Console.ForegroundColor= ConsoleColor.Blue;
                            Console.WriteLine("You unlock the chest.");
                            chestState = Chest.closed;
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("The chest is not locked, so you can't unlock it.");
                        }
                        break;
                    case "lock":
                        if (chestState == Chest.closed)
                        {
                            Console.ForegroundColor = ConsoleColor.Blue;
                            Console.WriteLine("You lock the chest.");
                            chestState = Chest.locked;
                        }
                        else if (chestState == Chest.locked)
                        {
                            Console.ForegroundColor = ConsoleColor.Yellow;
                            Console.WriteLine("The chest is already locked.");
                        }
                        else
                        {
                            Console.ForegroundColor = ConsoleColor.Red;
                            Console.WriteLine("The chest is open, so you can't lock it. Close it first.");
                        }
                        break;
                    default:
                        Console.ForegroundColor = ConsoleColor.Red;
                        Console.WriteLine("Be careful of your input, it must be either 'open', 'close', 'unlock', or 'lock'.");
                        break;
                }
                Console.ResetColor();
            }
        }

        enum Chest { open, closed, locked }
    }
}
