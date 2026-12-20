using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
     class Person4      // hybrid Birden fazla inheritance türünün birleşimidir. 
    {
    }
    class Tailor : Person4     // hiyerarşik var mesela aynı parent birden fazla kez kullanılmış
    {

    }
    class Professor4 : Person4
    {

    }
    class MedicalProfessor4 : Professor4  // zincir var mesela 
    {

    }
}
