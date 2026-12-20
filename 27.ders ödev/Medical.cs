namespace _27.ders_ödev
{
    public class MedicalBot
    {
        public const string Botname = "Bob";

        public static string GetBotName()
        {
            return Botname;


        }
        public void PrescribeMedication(Patient patient)  // Burada ikisi de aynı namespace içinde: o yüzden algılıyo Namespace sadece bunları aynı grup altında topluyor. 2side farklı class
        {                                                       // Patient patient nesne oluşturmuyor, ama dışarıdan oluşturulmuş bir Patient nesnesini alabilecek bir değişken oluşturuyor o yüzden nesne gibi kullanabiliyoruz nesne oluşturmadan burada
            string medicineName = "";



            if (patient.GetSymptoms() == "Headache")
            {
                medicineName = "ibuprofen";
            }

            else if (patient.GetSymptoms() == "Skin rashes")
            {
                medicineName = "diphenhydramine";
            }
            else if (patient.GetSymptoms() == "Dizziness")
            {
                if (patient.GetMedicalHistory() == "Diabetes")
                {
                    medicineName = "metformin";
                }
                else
                {
                    medicineName = "dimenhydrinate";
                }

            }
            string dosage =GetDosage(medicineName);

            string GetDosage(string medicineName) // local fonksiyon
            {
                if (medicineName == "ibuprofen")
                {
                    if (patient.GetAge() < 18)  // kullanabiliyorsun. Çünkü GetDosage() normal bir local function ve dışarıdaki PrescribeMedication() metodunun patient parametresine erişebiliyor.
                    {
                        return "400mg";
                    }
                    else
                    {
                        return "800mg";
                    }
                }
                else if (medicineName == "diphenhydramine")
                {
                    if (patient.GetAge() < 18)
                    {
                        return "50mg";
                    }
                    else
                    {
                        return "300mg";
                    }


                }
                else if (medicineName == "dimenhydrinate")
                {
                    if (patient.GetAge() < 18)
                    {
                        return "50mg";
                    }
                    else
                    {
                        return "400 mg";
                    }
                }

                else if (medicineName == "metformin")
                {
                    
                    
                       return "500 mg";
                    
                }

                return "Unknown dosage";
                }
            patient.SetPrescription(medicineName + " " + dosage);   // reçeteyi sete aktardık setde de private prescriptiona atancak

        }
    }
}