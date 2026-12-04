namespace Arrays
{
    public class Program
    {
       public static void Main(string[] args)
        {
            //1. Getting input
            Console.WriteLine("Enter the size of the array: ");
            int size = Convert.ToInt32(Console.ReadLine());// Getting total size input from the user
            int[] arr = new int[size]; // creating the user mentioned size array

            //3. Storing the values
            for (int i = 0; i < size; i++)
            {
                Console.WriteLine($"Enter the value of index{i}");
                arr[i] = Convert.ToInt32(Console.ReadLine());
            }

            //4. Printing bthe array values now.bs
            Console.WriteLine("This are the elements of the array:");
            for (int i = 0; i < arr.Length; i++)
            {

                Console.WriteLine(arr[i]);
            }

            // Lets check the largesh value in the array
            MaxNumberFromArray(arr);
            arr.Sort();

          

      
    }
        // Function based Array operations
        public static void MaxNumberFromArray(int[] arr)
        {
            int largest = arr[0];
            foreach (int num in arr)
            {
                if (largest < num)
                {
                    largest = num;
                }
            }
            Console.WriteLine($"Largest Element is: {largest}");
        }


    }
}
