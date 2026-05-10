namespace UniversityRegistry.Forms
{
    public class Master : Student
    {
        public double StudyDuration { get; set; } = 1.5; // Тривалість навчання
        public string StateCertification { get; set; } = "Захист дипломної роботи"; // Атестація

        public override string ToString()
        {
            return base.ToString() + $", Термін: {StudyDuration} р., Атестація: {StateCertification}";
        }
    }
}