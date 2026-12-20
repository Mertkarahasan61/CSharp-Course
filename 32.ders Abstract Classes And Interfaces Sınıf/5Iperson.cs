using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    public interface Iperson  // C#’ta bir class birden fazla class’tan miras alamaz:  Ama bir class birden fazla interface’i aynı anda implement edebilir:
    {
        System.DateTime DateOfBirth { get; set; }

        // method
        int GetAge();

    }
}
