using EBBM.ClickClack;
using EBBM.Move;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EBBM
{
    internal class MainMenu
    {

        public static async Task Show()
        {
            Console.WriteLine("Welcome to EBBM!");
            Console.WriteLine("1. Look around");
            Console.WriteLine("2. Start working as a developer");            
            Console.WriteLine("3. Input inspection");
            Console.WriteLine("4. Complex console");
            Console.WriteLine("Q. Exit");

            var input = Console.ReadLine();
            switch (input.ToLower())
            {
                case "1":
                    await LookingAround.LookAbount(new CancellationToken());
                    break;
                case "2":
                    Worker.Developer.WorkAsDeveloper().Wait();
                    break;
                case "3":
                    ClickClackListener.Listen();
                    break;
                case "4":
                    throw new NotImplementedException("Complex console is not implemented yet.");
                    break;
                case "q":
                    Environment.Exit(0);
                    break;
                default:
                    Console.WriteLine("Invalid option, please try again.");
                    await Show();
                    break;
            }
        }

    }
}
