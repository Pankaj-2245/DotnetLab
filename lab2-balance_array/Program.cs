namespace lab2_balance_array;

class Program
{
    static bool IsBalanced(int[] arr)
    {
        if (arr.Length % 2 == 0)
            return false;

        int mid = arr.Length / 2;
        int leftsum = 0;
        int rightsum = 0;

        for (int i = 0; i < mid; i++)
        {
            leftsum = leftsum + arr[i];
        }
        for (int i = mid + 1; i < arr.Length; i++)
        {
            rightsum = rightsum + arr[i];
        }
        return leftsum == rightsum;


    }
    static void Main(string[] args)
    {
        Console.WriteLine("Enter the number of elements: ");
        int n = Convert.ToInt32(Console.ReadLine());

        int[] arr = new int[n];
        Console.WriteLine("Enter the elements: ");
        for (int i = 0; i < n; i++)
        {
            Console.Write($"Enter element {i}: ");
            arr[i] = Convert.ToInt32(Console.ReadLine());
        }

        if (IsBalanced(arr))
            Console.WriteLine("Balanced Array");
        else
            Console.WriteLine("Unbalanced Array");

    }
}
