using System;
using System.Collections.Generic;
using System.Text;

namespace _31.ders_Inheritance__Hiding_Overriding_Sınıf
{
    interface Teacher3
    {
    }
    interface Physician3
    {

    }
    class MedicalTeacher3 : Teacher3, Physician3  // bir class birden fazla miras alamaz ama interface olurlarsa alabilir  Bir class yalnızca bir class’tan miras alabilir.  Ama C#’ta bir class birden fazla interface implement edebilir. İleride interface konusunda göreceksin:
    {

    }
}
