using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public class Character
    {
        private string _name;
        private int _health;

        private int _attack;

        private int _defense;

        
        
        public Character(string name,int health,int attack,int defense)
        {
            _name = name;
            _health = health;
            _attack = attack;
            _defense = defense;
        }
        
        
        public string Name
        {
            get
            { 
                return _name;

            }
            set
            {
                _name = value;
            }
            }

        public int Attack
        {
            get
            {
                return _attack;
            }

            set
            {
                _attack = value;
            }
        }
        public int Health
        {
            get
            {
                return _health;
            }

            set
            {
                _health = value;
            }
        }

        public int Defense
        {
            get
            {
                return _defense;
            }
            set
            {
                _defense = value;
            }
        }

        public virtual void Attackk(Character target)  
        { // önemli bunu unutmuşuz Character target ilerde program csde oluşturulcak nesneleri Character c1 = new Character("Arthur", 100, 30, 10); ve  Character c2 = new Character("Merlin", 80, 20, 5);  c1.Attack(c2); yazmamızı sağlıyo c2 burda parametre olarak giriyor targete 

            int damage = _attack - target._defense;   

            if (damage > 0)
            {
                target._health = target._health - damage;
                System.Console.WriteLine( _name + " " + target._name + " karakterine saldırdı" + damage + " hasar verdi");
            }
            else 
            {
                System.Console.WriteLine(_name + " saldırısının  " + target._name + " üzerinde hicbir etkisi olmadı ");
            }
        }

        public virtual void Defendd()
        {
            System.Console.WriteLine(_name + " savunma yapıyor");
        }











        }


    }

