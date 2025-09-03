namespace Assignment2._4._2
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // ask for the quantity of the array
            Console.WriteLine("How many items do you want in your array?");
            int arrayLentgh = Convert.ToInt32(Console.ReadLine());
            // build the array
            int[] userArray = new int[arrayLentgh];
            // get inputs for the array
            for (int i = 0; i < arrayLentgh; i++)
            {
                Console.WriteLine("Enter a number for the array: ");
                userArray[i] = Convert.ToInt32(Console.ReadLine());
            }
            // loop through and calculate the sum of the array the hard way
            int maxNum = 0;
            string index = null;
            for (int i = 0; i < arrayLentgh; i++)
            {
                if (userArray[i] > maxNum)
                    maxNum = userArray[i];
                    index = i.ToString();
            }
            Console.WriteLine($"The max number of the array is {maxNum} in index is {index}");
        }
    }
}
