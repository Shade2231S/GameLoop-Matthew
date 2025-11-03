using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameLoop_Matthew
{
    internal class Program
    {
        static bool isplaying = true;
        static int verticalinput;
        static int horizontalinput;
        static string player  = "O";
        static string shark = "^";
        static int verticalpos;
        static int horizontalpos;
        static int tickMs = 17;
        static void Main(string[] args)
        {
            while (isplaying)
            {
                processinput();
                Update();
                Draw();
            }
        }
        static void processinput()
        {
            horizontalinput = 0;
            verticalinput = 0;
            if (!Console.KeyAvailable)
            {
                return;
            }
            ConsoleKeyInfo inputKey = Console.ReadKey(true);
            if(inputKey.Key == ConsoleKey.A)horizontalinput -= 1;
            if(inputKey.Key == ConsoleKey.D)horizontalinput += 1;
            if(inputKey.Key == ConsoleKey.W)verticalinput += 1;
            if(inputKey.Key == ConsoleKey.S)verticalinput -= 1;
            if(inputKey.Key == ConsoleKey.Q)isplaying = false;
            
        }
        static void Update()
        {
            verticalpos += verticalinput;
            horizontalpos += horizontalinput;
        }
        static void Draw()
        {
            Console.SetCursorPosition(verticalpos, horizontalpos);
            Console.WriteLine(player);
        }
    }
}
