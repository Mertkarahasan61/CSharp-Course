using _32.ders_Abstract_Classes_And_Interfaces_Sınıf;
using System;
using System.Collections.Generic;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace _32.ders_Abstract_Classes_And_Interfaces_main
{
    public class Program1
    {
        static void Main()
        {
            Warrior w = new Warrior("Arthur", 100, 30, 10);  // constructor için değerleri atadık 
            Mage m = new Mage("Merlin", 90, 25, 5);
            Dragon d = new Dragon("Smaug", 150, 35, 20);

            w.Attackk(m);  // normal saldırı oluyor characterdeki methottu bu miras alınan nesne ile yaptık

            m.Defendd();  // magenin defenddi overrited di kendi özeldi
            d.Defendd();  // diğerlerininde öle
            w.Defendd();
            d.BreatheFire(w);  // dragonun methodunu character targetdi içerisi character classının childlerinin hepsi dahil oluyor w yi seçtik

            w.Charge(d);
            m.CastSpell(w);

            Game g = new Game();
            g.Battle(w, d);

















        }
    }
}
