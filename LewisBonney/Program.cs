using System.Diagnostics.SymbolStore;

namespace LewisBonney
{
    internal class Program
    {
        private static Contestants[] c = new Contestants[39];
        private static bool loaded = false;
        static void Main(string[] args)
        {
            string input;
            do
            {
                //What is this? basically the entire console would not clear! A solution found on stackoverflow told me that this combo clears it (and it does)
                //here is the link: https://stackoverflow.com/questions/75471607/console-clear-doesnt-clean-up-the-whole-console
                Console.Clear();
                Console.WriteLine("\x1b[3J");
                //this combo will get used a lot :/
                
                
                Console.WriteLine(" _________________________________________ ");
                Console.WriteLine("|                                         |");
                Console.WriteLine("|      Welcome to Deal or No Deal!!       |");
                Console.WriteLine("|                                         |");
                Console.WriteLine("|   *+*+*+*+*+*+*+*+*+*+*+*+*+*+*+*+*+    |");
                Console.WriteLine("|_________________________________________|");


                Console.WriteLine("\nMenu options:\n");

                Console.WriteLine("  1 - Load the deal or no deal file ");
                Console.WriteLine("  2 - Update player interest   ");
                Console.WriteLine("  3 - Generate finalists       ");
                Console.WriteLine("  4 - Select player            ");
                Console.WriteLine("  5 - Play game                ");
                Console.WriteLine("  0 - Exit game                ");

                input = Console.ReadLine();
                Console.WriteLine();
                switch (input)
                {
                    case "1":
                        LoadFile();
                        break;
                    case "2":
                        Update();
                        break;
                    case "3":
                        Finalists();
                        break;
                    case "4":
                        Player();
                        break;
                    case "5":
                        Game();
                        break;
                    case "0":
                        break;
                    default:
                        Console.WriteLine("Invalid input! Please press any button if you understand your mistake");
                        Console.ReadLine();
                        break;
                }


                Console.Clear();
                Console.WriteLine("\x1b[3J");
            } while (input != "0");
        }

        public struct Contestants
        {
            public string lName;
            public string fName;
            public string interest;
        }

        /*
         * This is a data entry field
         */
        public static void LoadFile()
        {

            Console.Clear();
            Console.WriteLine("\x1b[3J");
            
            StreamReader sr = new StreamReader(@"DealOrNoDeal.txt");
            
            int i = 0;
            while (!sr.EndOfStream)
            {
                c[i].lName = sr.ReadLine();
                c[i].fName = sr.ReadLine();
                c[i].interest = sr.ReadLine();
                i++;
            }
            string input;
            do
            {

                Console.WriteLine("The file has been loaded! Do you want to see the list of contestants?\n[Y]es\n[N]o");
                input = Console.ReadLine();

            } while (input != "Y" && input != "y" && input != "N" && input != "n");

            if (input == "Y" || input == "y") {
                Console.Clear();
                Console.WriteLine("\x1b[3J");

                Console.Write("First name".PadRight(15));
                Console.Write("Last name".PadRight(15));
                Console.WriteLine("Interest");
                Console.WriteLine("===============================================");
                for (i = 0; i < c.Length; i++)
                {
                    Console.Write(c[i].fName.PadRight(15));
                    Console.Write(c[i].lName.PadRight(15));
                    Console.WriteLine(c[i].interest);
                    Thread.Sleep(500);
                }
            }
            loaded = true;
            Console.WriteLine("Press [ENTER] to exit this menu");
            Console.ReadLine();
        }


        public static void Update()
        {
            Console.Clear();
            if (loaded == true)
            {
                
                string input;
                do
                {
                    Console.Clear();
                    Console.WriteLine("\x1b[3J");

                    Console.Write("First name".PadRight(15));
                    Console.Write("Last name".PadRight(15));
                    Console.WriteLine("Interest");
                    Console.WriteLine("===============================================");
                    for (int i = 0; i < c.Length; i++)
                    {
                        Console.Write(c[i].fName.PadRight(15));
                        Console.Write(c[i].lName.PadRight(15));
                        Console.WriteLine(c[i].interest);
                    }
                    //first name as two people have the same last name!
                    Console.WriteLine("\nWhat player's interest would you like to change? Please enter their first name:\n");
                    string player = Console.ReadLine();

                    //this is to make it not case sensitive, people are lazy and might not want cases (me)
                    //getting first digit to be upper case
                    //adding in player from the first position (not the first character that has already been added)
                    //make player = player2. we do it seperately in case of evil
                    string player2 = player.Substring(0, 1).ToUpper();
                    player2 = player2 + player.Substring(1);
                    player = player2;
                    
                    bool found = false;

                    for(int j = 0; j < c.Length; j++)
                    {
                        if (c[j].fName == player)
                        {
                            Console.WriteLine("What would you like to change their interest to (will change the file)?");
                            c[j].interest = Console.ReadLine();
                            found = true;
                        }
                    }
                    if(found == false)
                    {
                        Console.WriteLine("That last name does not exist!");
                    }

                    do
                    {
                        
                        Console.WriteLine("\nDo you want to change another players interest?\n[Y]es\n[N]o");
                        input = Console.ReadLine();

                    } while (input != "Y" && input != "y" && input != "N" && input != "n");
                } while (input != "N" && input != "n");
            }
            else
            {
                Console.WriteLine("You must load the contestant file first!");
            }
                Console.WriteLine("Press [ENTER] to exit this menu");
            Console.ReadLine();
        }


        public static void Finalists()
        {
            Console.Clear();
            Console.WriteLine("Finalists");
            Console.WriteLine("press enter or something");
            Console.ReadLine();
        }

        public static void Player()
        {
            Console.Clear();
            Console.WriteLine("choose player");
            Console.WriteLine("Press [ENTER] to exit this menu");
            Console.ReadLine();
        }
        public static void Game()
        {
            Console.Clear();
            Console.WriteLine("start game");
            Console.WriteLine("Press [ENTER] to exit this menu");
            Console.ReadLine();
        }
    }
}
