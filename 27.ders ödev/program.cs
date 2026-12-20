using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

namespace _27.ders_ödev
{
    internal class Program
    {
        
        static void Main()
        {
            Patient patient = new Patient();
            MedicalBot bot=new MedicalBot();
            System.Console.WriteLine("Bir isim giriniz");
            string name=System.Console.ReadLine();
            string errorMessage;
            bool isNameValid = patient.SetName(name, out errorMessage);
            if (isNameValid == false)
            {
                System.Console.WriteLine(errorMessage);
            }

            System.Console.WriteLine("Bir yaş giriniz");
            int age = Convert.ToInt32(System.Console.ReadLine());
            

            bool isSetAgeValid=patient.SetAge(age, out errorMessage);
            if (isSetAgeValid == false)
            {
                System.Console.WriteLine(errorMessage);
            }

            System.Console.WriteLine("Bir cinsiyet giriniz");
            string gender=System.Console.ReadLine();
            

            bool isSetGenderValid=patient.SetGender(gender, out errorMessage);

            if(isSetGenderValid == false)
            {
                System.Console.WriteLine(errorMessage);
            }

            System.Console.WriteLine("Hastalık Geçmişi varsa girin");
            string MedicalHistory = System.Console.ReadLine();
            patient.SetMedicalHistory(MedicalHistory);

            System.Console.WriteLine("Bir semptom girin S1,S2,S3");
            string symptomCode=System.Console.ReadLine();
            

            bool isSymptomCodeValid= patient.SetSymptomCode(symptomCode, out errorMessage);
            if (isSymptomCodeValid == false)
            {
                System.Console.WriteLine(errorMessage);
            }



            bot.PrescribeMedication(patient);   // medicalcs deki methoda eriştik patient yazdık   SetPresrpitionu güncelliyo artık


            System.Console.WriteLine(patient.GetPrescription());


        }
    
    }

}
