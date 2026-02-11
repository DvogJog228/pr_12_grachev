using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace pr_12_grachev
{
    class Sportsman
    {
        public string FirstName { get; set; }
        public string MiddleName { get; set; }
        public string LastName { get; set; }
        public string Gender { get; set; } 
        public DateTime BirthDate { get; set; }
        public int Height { get; set; } 
        public double Weight { get; set; } 
        public string Sport { get; set; }

        
        public int Age
        {
            get
            {
                var today = DateTime.Today;
                var age = today.Year - BirthDate.Year;
                if (BirthDate.Date > today.AddYears(-age)) age--;
                return age;
            }
        }

       
        public Sportsman() { }

        
        public Sportsman(string firstName, string middleName, string lastName, string gender, DateTime birthDate, int height, double weight, string sport)
        {
            FirstName = firstName;
            MiddleName = middleName;
            LastName = lastName;
            Gender = gender;
            BirthDate = birthDate;
            Height = height;
            Weight = weight;
            Sport = sport;
        }

        
        public string GetInfo()
        {
            return $"{LastName} {FirstName} {MiddleName}, Пол: {Gender}, Возраст: {Age}, Рост: {Height} см, Вес: {Weight} кг, Вид спорта: {Sport}";
        }

        
        public double IdealWeightBroca()
        {
            if (Age >= 40)
                return Height - 100;
            else
                return Height - 110;
        }

        
        public double IdealWeightCooper()
        {
            if (Gender == "Мужской")
                return (Height * 4.0 / 2.54 - 128) * 0.453;
            else
                return (Height * 3.5 / 2.54 - 108) * 0.453;
        }

        
        public double BMI()
        {
            double heightInMeters = Height / 100.0;
            return Weight / (heightInMeters * heightInMeters);
        }

        
        public string BMICategory()
        {
            double bmi = BMI();
            if (bmi < 18.5) return "Недостаточный вес";
            if (bmi >= 18.5 && bmi < 25) return "Нормальный вес";
            if (bmi >= 25 && bmi < 30) return "Избыточный вес";
            return "Ожирение";
        }
    }
}
