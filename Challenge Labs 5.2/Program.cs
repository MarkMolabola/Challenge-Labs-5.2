namespace Challenge_Labs_5._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int [] testArray = {3,0,1,4,2};
            int result = 0;
            for (int i = 1; i <= testArray.Length; i++)
            {
                result += i;

            }
            int missingNumber = result-testArray.Sum();
            Console.WriteLine($"The missing number is: {missingNumber}");

        }
    }
}
