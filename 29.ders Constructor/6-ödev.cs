using System;
using System.Collections.Generic;
using System.Text;

namespace _29.ders_Constructor
{
    public class Question
    {
        public string questionText;
        public string optionA;
        public string optionB;
        public string optionC;
        public string optionD;
        public char correctAnswerLetter;
        private static char defaultCorrectAnswerLetter = 'X';

        public Question()
        {

            correctAnswerLetter = defaultCorrectAnswerLetter;
            
        }

        public bool AreOptionsValid()  
        {
            int count = 0;
            if (optionA != null)
            {
                count++;
            }
            if (optionB != null)
            {
                count++;
            }
            if (optionC != null)
            {
                count++;
            }
            if (optionD != null)
            {
                count++;
            }
            if (count >= 2)
            {
                return true;
            }
            return false;

        }
        public Question(string questionText)
        {
            this.questionText = questionText;
            correctAnswerLetter= defaultCorrectAnswerLetter;
        }

        public Question(string questionText, string optionA, string optionB, string optionC, string optionD, char correctAnswerLetter)
        {
            this.questionText = questionText;
            this.optionA = optionA;
            this.optionB = optionB;
            this.optionC = optionC;
            this.optionD = optionD;
            if (correctAnswerLetter == 'A' ||
                 correctAnswerLetter == 'B' ||
                correctAnswerLetter == 'C' ||
                correctAnswerLetter == 'D')
            {
                this.correctAnswerLetter = correctAnswerLetter;
            }
            else
            {
                this.correctAnswerLetter = defaultCorrectAnswerLetter;
            }

        }


    }
}
