using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace _27.ders_ödev
{
    public class Patient
    {
        private string name;
        private int age;
        private string gender;
        private string medicalHistory;

        private string symptomCode;

        private string prescription;

        public string GetName()  // getterin görevi sadece veriyi çekmek 
        {
            return name;
        }

        public int GetAge()
        {
            return age;
        }

        public string GetGender()
        {
            return gender;
        }

        public string GetMedicalHistory()
        {
            return medicalHistory;
        }

        public string GetPrescription()
        {
            return prescription;
        }

        public bool SetName(string name, out string errorMessage)
        {
            if (string.IsNullOrEmpty(name))
            {
                errorMessage = "isim hatalı";
                return false;
            }

            if (name.Length < 2)
            {
                errorMessage = "İsim daha uzun olsun";
                return false;
            }


            this.name = name; // nesnenin ismini  methoddaki parametreye gelen değerle değiştir 

            errorMessage = "";
            return true;



        }

        public bool SetAge(int age, out string errormessage)
        {
            if (age < 0)
            {
                errormessage = "Yaş 0dan kucuk";
                return false;

            }
            if (age > 100)
            {
                errormessage = "Yaş 100den büyük";
                return false;
            }
            this.age = age;
            errormessage = "";
            return true;
        }

        public bool SetGender(string gender, out string errormessage)
        {
            if (gender == "Male" || gender == "Female" || gender == "Other")  
            {
                this.gender = gender;
                errormessage = "";
                return true;  // Burada bool seçtik çünkü method çağıran tarafa şunu söylemeli: doğru mu değil mi
            }
            else
            {
                errormessage = "geçerli cinsiyet değil";
                return false;
            }

        }
        public void SetMedicalHistory(string medicalHistory)
        {
            this.medicalHistory = medicalHistory;   // bunda bool yok bir şeyi doğrulamaya gerek yok 
        }

        public bool SetSymptomCode(string symptomCode,out string errorMessage)
        {
            if(symptomCode=="S1" || symptomCode == "S2" || symptomCode == "S3"||symptomCode=="s1" || symptomCode == "s2" || symptomCode == "s3")
            {
                this.symptomCode= symptomCode;
                errorMessage = "";
                return true;
            }
            else
            {
                errorMessage = "Geçerli değil";
                return false;
            }
        }
        public string GetSymptoms()
        {
            if (symptomCode == "S1" || symptomCode == "s1")
            {
                
                return "Headache";
            }
            if(symptomCode == "S2" || symptomCode == "s2")
            {
                
                return "Skin rashes";
            }
            if (symptomCode == "S3" || symptomCode == "s3")
            {
                
                return "Dizziness"; 
            }
            return "Unknown";
        }
        public void SetPrescription(string prescription)
        {
            this.prescription= prescription;
        }
    }

}