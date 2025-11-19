/**
Create a new class Player and perform following tasks:
Create instance fields playerName, level, health.
Create a default constructor which will only print "Default constructor has been called".
Create a parameterized constructor which will set the value of all three fields. (⚠️ Reminder: you set the value while creating constructor)
Now in Program.cs:
Create one object using default constructor.
Create another object using parameterized constructor.
Print the values of the fields using both objects one after another.

 **/
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace week4Workshop
{
    internal class Player
    {
        public string playerName;
        public int level;
        public int health;
        public Player()
        {
            Console.WriteLine("Default constructor has been called");
        }

        public Player(string playerName, int level, int health)
        {
            this.playerName = playerName;
            this.level = level;
            this.health = health;
        }
    }


}

