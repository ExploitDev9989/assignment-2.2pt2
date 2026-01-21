namespace Office_assignment   // MUST match Program.cs
{
    public class Maths
    {
        // a. Add two integers
        public static int Add(int num1, int num2)
        {
            return num1 + num2;
        }

        // add decimals overloaded
        public static decimal Add(decimal num1, decimal num2, decimal num3)
        {
            return num1 + num2 + num3;
        }

        // multiply floats overload
        public static float Multiply(float num1, float num2)
        {
            return num1 * num2;
        }

        // multiply three floats overloaded 
        public static float Multiply(float num1, float num2, float num3)
        {
            return num1 * num2 * num3;
        }
    }
}
