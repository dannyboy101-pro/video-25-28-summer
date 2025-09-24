using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace video_25_28_summer
{
    class Bee : Character
    {
        private bool Haspoisonsting;
        

        public Bee(string name, int health, ConsoleColor color, bool hasPoison)
            :base(name, health, color, ArtAssets.Bee)
        {
             Haspoisonsting = hasPoison;
            RandGenerator = new Random();
        }

        public void Fly()
        {
            BackgroundColor = Color;
            Write($" {Name}");
            ResetColor();
            WriteLine("takes to the sky");

        }


        public void Sting()
        {
            BackgroundColor = Color;
            Write($" {Name}");
            ResetColor();
            Write("lunges with their ");
            if (Haspoisonsting)
            {
                WriteLine("poison stinger");
            }
            else
            {
                WriteLine("sharp stinger");
            }
        }

        public override void Fight(Character otherCharacter)
        {
            ForegroundColor = Color;
            WriteLine($"Bee {Name} is fighting {otherCharacter.Name}");
            ResetColor();

            int randNum = RandGenerator.Next(1, 101);
            if (randNum <= 50)
            {
                Fly();

            }
            else
            {
                Sting();
            }
            ;
        }

    }
}
