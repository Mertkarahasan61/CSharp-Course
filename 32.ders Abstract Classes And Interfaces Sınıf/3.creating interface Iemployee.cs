using System;
using System.Collections.Generic;
using System.Text;

namespace _32.ders_Abstract_Classes_And_Interfaces_Sınıf
{
    // öncelikle interface içinde çalışacaklar propertyler ve methodlar ama methodlar abstract olarak çalışır başka fielddir constructordur çalışmaz abstract class gibi nesne oluşturulamaz childde oluşturulur 
    public interface IEmployee  // başka bir classtan miras alamaz interfaceden alabilir nesne oluşturamaz classlara miras verebilir claslar birden fazla interface alabilir aynı şekilde interfacede birden fazla interface miras alabilir verrebilir
    {
        // Interface içindeki klasik methodlarda public ve abstract yazmak zorunda değiliz. Method zaten dışarıya açık bir sözleşme üyesi ve gövdesiz olduğu için abstract mantığında kabul edilir.

        // abstract method         // public koymama gerek yok zaten public olarak  algılıyo mantıklı düşün bunlar sözleşme child classta yazılması isteniyo private olamaz 
        string GetHealthInsuranceAmount();  // method böle yazılır  bu method zaten public erişimli bir sözleşme üyesi gibi kabul edilir ve gövdesiz olduğu için abstract mantığında davranır.
                                            //   beni implement eden class’ta GetHealthInsuranceAmount() diye bir method olacak.” ve gövdemi yazıcak
       
        
        // auto property
         int EmpID { get; set; }   // field tutamıyo o yüzden auto property  
                                         // Anlamı:“Beni implement eden class’ta Name diye bir property olacak ve hem okunabilecek hem yazılabilecek.” Sonra class içinde bunu gerçekten uygularsın: 
                                         // burada sözleşme yapılıyo gibi düşün veri tutulmaz gerçek classta tutulur
         string EmpName {  get; set; }
        

        
         string Location {  get; set; }
        

    }
}





 
 
 
 
 
 
 
 