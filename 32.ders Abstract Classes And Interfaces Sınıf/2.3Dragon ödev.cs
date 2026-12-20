using System;
using System.Collections;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public class Dragon:Character
    {
        public Dragon(string name, int health, int attack, int defense) : base(name, health, attack, defense)
        {

        }
   
        public void BreatheFire(Character target)
        {
            int damage = Attack * 4 - target.Defense;

            if (damage > 0)
            {
                target.Health -= damage;
                System.Console.WriteLine(Name + " breathes fire on  " + target.Name + " for " + damage + " damage! ");

            }
            else
            {
                System.Console.WriteLine(Name + " s fire has no effect on  " + target.Name);
            }


            




        }
        public override void Attackk(Character target)
        {
            int damage = Attack * 2 - target.Defense;
            if(damage > 0)
            {
                target.Health -=damage;
                System.Console.WriteLine(Name + " attacks " + target.Name + " for " + damage + " damage! ");
            }
            else
            {
                System.Console.WriteLine(Name + " 's attack has no effect on " + target.Name);
            }
        }

        public override void Defendd()
        {
            Defense += 10;
            base.Defendd();
            System.Console.WriteLine("10 savunma puanı kazanıyor");

        }





































    }
}
