using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public class Warrior:Character
    {
    
       public Warrior(string name,int health,int attack,int defense):base(name,health,attack,defense)  // childe bunları yazmak zorundayız 
        {

        }
    
       public void  Charge(Character target)  // hedefe her türden girmesi için character dedik çünkü characterden miras alan herkesi dahil edebiliyoruz böylelikle
        {                                       // characterden türeyen herkesi dahil ediyor 
            int damage= Attack * 2 - target.Defense;
            

            if (damage > 0)
            {
                target.Health = target.Health - damage;
                System.Console.WriteLine(Name + " charges " + target.Name + " for " + damage + " damage!"); // propertieslere eriştik 
            }
            else
            {
                System.Console.WriteLine(Name + " s charge has no effect on "+ target.Name);
            }
        }
        public override void Defendd()
        {
            Defense = Defense + 5;
            base.Defendd();
            System.Console.WriteLine("5 savunma puanı kazanıyor");
            
        }
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    
    }
}
