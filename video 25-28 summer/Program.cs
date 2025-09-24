using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.DesignerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static System.Console;

namespace video_25_28_summer
{
    class Game
    {
        private Player CurrentPlayer;
        private Character CurrentEnemy;
        private List<Character> Enemies;

        public Game()
        {
            Item LeafNinjaStar = new Item("Leaf Ninja Star", 10);

            Ant FireAuntie = new Ant("Fire Auntie", 5, ConsoleColor.Red, 3);
            Ant Hades = new Ant("Hades", 10, ConsoleColor.Blue, 6);
            Hades.PickUpItem(LeafNinjaStar);
            Bee BuzzBee = new Bee("BuzzBee", 15, ConsoleColor.Yellow, true);

            // polymorphism in action
            Enemies = new List<Character>() { FireAuntie, Hades, BuzzBee };
        }

        public void Run()
        {
            RunIntro();

            for (int i = 0; i < Enemies.Count; i++)
            {
                CurrentEnemy = Enemies[i];

                IntroCurrentEnemy();
                BattleCurrentEnemy();

                if (CurrentPlayer.isDead)
                {
                    WriteLine("You died.");
                    WaitForKey();
                    break;
                }

                if (CurrentEnemy.isDead)
                {
                    WriteLine($"You defeated {CurrentEnemy.Name}!");
                    WaitForKey();
                }

                WriteLine("Combat is over.");
                WaitForKey();
            }

            RunGameOver();

            
        }

        private void RunIntro()
        {
            WriteLine("##### Micro RPG #####\n");

            Write("what is your name?");
            string name = ReadLine();
            CurrentPlayer = new Player("dan", 20, ConsoleColor.Green);
            

            ForegroundColor = ConsoleColor.Green;
            WriteLine(@" you wake up outiside and look around at a field of grass lades towering over you
     /  /          \
/   /   \          /   \
\   \   /          \   /  /
/   /  /     o   \  \  \  \
\  /  /  /  /|\  /  /  /  /
 \ \  \ /   / \  \ /   \ / 

");
            ResetColor();
            WaitForKey();

            WriteLine($@"your memeory is hazy, you 
dont remember well what happened or how you are now the size of a penny.
you lok at your surroundings and see that insects of all types have taken a like to you. 
get ready soldier, youre gona have to fight them

            Are you ready?? You've got {Enemies.Count} opponents to face...
 ./- ");
            CurrentPlayer.DisplayInfo();
            WaitForKey();

            
        }

        private void RunGameOver()
        {
            Clear();
            if (CurrentPlayer.isDead)
            {
                WriteLine("You lose!!!!");
            }
            else
            {
                WriteLine("You win!");
            }

            WriteLine("thanks for playing <3");

            WaitForKey();
        }

        private void IntroCurrentEnemy()
        {
            Clear();
            ForegroundColor = CurrentEnemy.Color;

            WriteLine("a new enemy approaches");
            ResetColor();
            CurrentEnemy.DisplayInfo();
            WriteLine();
            WaitForKey();
        }

        private void BattleCurrentEnemy()
        {
            while (CurrentPlayer.isAlive && CurrentEnemy.isAlive)
            {
                Clear();
                CurrentPlayer.DisplayHealthBar();
                CurrentEnemy.DisplayHealthBar();
                WriteLine();

                CurrentPlayer.Fight(CurrentEnemy);

                if (CurrentPlayer.isDead || CurrentEnemy.isDead)
                    break;

                WaitForKey();
                Clear();

                CurrentPlayer.DisplayHealthBar();
                CurrentEnemy.DisplayHealthBar();
                WriteLine();

                CurrentEnemy.Fight(CurrentPlayer);
                WaitForKey();
            }
        }

        private void WaitForKey()
        {
            WriteLine("Press any key to continue...\n");
            ReadKey(true);
        }
    }

}