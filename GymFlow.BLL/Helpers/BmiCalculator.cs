namespace GymFlow.BLL.Helpers
{
    public static class BmiCalculator
    {
        public static decimal Calculate(decimal weight_kg, decimal height_cm)
        {
            var height_m = height_cm / 100m;
            var bmi = weight_kg / (height_m * height_m);
            return Math.Round(bmi, 2);
        }

        public static string Categorize(decimal bmi)
        {
            if (bmi < 18.5m) return "Underweight";
            if (bmi < 25m) return "Normal";
            if (bmi < 30m) return "Overweight";
            return "Obese";
        }
    }
}
