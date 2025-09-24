using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace video_25_28_summer
{
    class Player : Character
    {
        public Player(string name, int health, ConsoleColor color)
           : base(name, health, color, ArtAssets.Player)
        {

        }

        private void ThrowDirtAt(Character otherCharacter)
        {
            Write(" You have thrown a clup of dirt   ");
            int randPercent = RandGenerator.Next(1, 101);
            if (randPercent <= 90) 
            {
                WriteLine(" and it hits");
                otherCharacter.TakeDamage(2);
            }
            else
            {
                WriteLine(" and it misses...");
            }
        }

        private void SwingAt(Character otherCharacter)
        {

            Write(" You take a mighty swing   ");
            int randPercent = RandGenerator.Next(1, 101);
            if (randPercent <= 50)
            {
                WriteLine(" and it hits");
                otherCharacter.TakeDamage(4);
            }
            else
            {
                WriteLine(" and it misses...");
            }
        }

        private void TitanPunch(Character otherCharacter)
        {
            Write("you try and harness the power of a titan and punch   ");
            int randPercent = RandGenerator.Next(1, 101);
            if (randPercent <= 2)
            {
                WriteLine("and it HITS");
                otherCharacter.TakeDamage(100);
            }
            else
            {
                WriteLine("and it misses");
            }
        }


        public override void Fight(Character otherCharacter)
        {
            ForegroundColor = Color;
            //WriteLine($"Player{Name} attacks {otherCharacter.Name}.");

            WriteLine($@"You are facing {otherCharacter.Name} . what would you like to do? 
1)pick up a clump of dirt and throw it (90% chance to do 2 damage).
2)Take a mighty swing with a twig (50% chance to do 4 damage).
3)harness the powers of the titans and punch (2% to do 100 damage).

");
            ConsoleKeyInfo keyInfo = ReadKey(true);
            if (keyInfo.Key == ConsoleKey.D1)
            {
                ThrowDirtAt(otherCharacter);

            }

            else if (keyInfo.Key == ConsoleKey.D2)
            {
                SwingAt(otherCharacter);
            }
            else if(keyInfo.Key == ConsoleKey.D3)
            {
                TitanPunch(otherCharacter);
            }
            else
            {
                WriteLine("thats not a valid move. try again");
                Fight(otherCharacter);
                return;
            }
                ResetColor();
        }
    }
    
}
