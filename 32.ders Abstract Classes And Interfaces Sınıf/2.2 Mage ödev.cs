using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public class Mage:Character
    {
    
    public Mage(string name,int health,int attack,int defense):base(name,health,attack,defense)
        {

        }

        public void CastSpell(Character target)
        {
           int  damage = Attack * 3 - target.Defense;
        

        if(damage > 0)
            {
                target.Health -=damage;
                System.Console.WriteLine(Name + " casts a spell on " + target.Name + " for " + damage + " damage! ");
                
            }
         else
            {
                System.Console.WriteLine(Name + " s spell has no effect on " + target.Name);
            }
        }
        public sealed override void Defendd() // Mage bu methodu override edecek ama ondan türeyen başka bir class artık tekrar override edemeyecek.
        {
            System.Console.WriteLine(Name + " savunma yapamaz!");
        }

        // Ödevde bunun kullanılma sebebi de şu: Mage için savunma davranışı kesin şekilde "savunma yapamaz" olarak belirlenmiş. Daha alt bir Mage türü gelip bunu değiştirip:

        // "Ben savunabiliyorum"






































    }
}
