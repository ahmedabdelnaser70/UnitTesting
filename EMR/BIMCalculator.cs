namespace EMR
{
    public class BIMCalculator
    {
        // height in meter, weight in kg
        public double CalculateBIM(double height, double weight)
        {
            if (height <= 0 || weight <= 0)
            {
                return 0;
            }

            return weight / (height * height); ;
        }

    }
}
