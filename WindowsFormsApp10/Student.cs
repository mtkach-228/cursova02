using System;

namespace UniversityRegistry.Forms
{
    public abstract class Student
    {
        public string Surname { get; set; }
        public string Name { get; set; }
        public string Patronymic { get; set; }
        public DateTime BirthDate { get; set; }
        public int AdmissionYear { get; set; }
        public int GraduationYear { get; set; }
        public string Group { get; set; }
        public int Course { get; set; }
        public decimal CostPerYear { get; set; }

        public decimal GetMonthlyCost() => CostPerYear / 12;

        // Метод для виводу інформації в ListBox
        public override string ToString()
        {
            return $"[{this.GetType().Name}] {Surname} {Name[0]}.{Patronymic[0]}., Група: {Group}, Курс: {Course}, Рік вступу: {AdmissionYear}, Вартість: {CostPerYear} грн/рік";
        }
    }
}