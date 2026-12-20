using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public interface Iperson3
    {
        System.DateTime DateOfBirth { get; set; }

        // method
        int GetAge();  // bunun aynısını employee interfacesinede koycaz sonrasında managere 2 interfaceyide miras vercez aynı isimli türde methodda kafası karışmasını engellemek için taktik yapcaz

    }
}
