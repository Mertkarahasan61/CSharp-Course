using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public class Game
    {
        public void Battle(Character c1, Character c2) // bu program csde 2 nesne olucak parametre olarak buraya atancak   nesneler miras alınan warrior mage dragonda olabilir
        {  // Game class’ının miras almasına gerek yok çünkü methoduna doğrudan iki tane Character nesnesi veriyoruz o yüzden erişebiliyor
            System.Console.WriteLine("--- " + c1.Name + " and " + c2.Name + " ---");
            while(c1.Health>0 && c2.Health > 0)
            {
                c1.Attackk(c2);
                if(c2.Health > 0)
                {
                    c2.Attackk(c1);
                }
            }
            if (c1.Health > 0)
            {
                Console.WriteLine(c1.Name + " wins!");
            }
            else
            {
                Console.WriteLine(c2.Name + " wins!");
            }
        }
    }
}
/* Burada bir de öğrendiğin overriding devreye giriyor.

Mesela:

Dragon dragon = new Dragon(...);
Warrior warrior = new Warrior(...);

game.Battle(dragon, warrior);

Battle içindeki:

c1.Attackk(c2);

satırında c1in tipi Character görünmesine rağmen gerçek nesne Dragon olduğu için, Dragondaki:

public override void Attackk(Character target)   

 
 çalışır. İşte bu da tam polymorphism + overriding pratiği. 🔥
 
 
 
 
 
 
 
 
 
 
 
 
 
 */