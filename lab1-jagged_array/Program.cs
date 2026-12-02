//Write a c# program using jagged array to store marks of 3 students. Each student has a different number of subject. Calculate and display total marks of each student and average marks of each student.

namespace lab1_jagged_array;

class Program
{
    // Function to calculate total marks for a single student
    static int Total_marks(int[] student_marks)
    {
        int total = 0;
        for (int j = 0; j < student_marks.Length; j++)
        {
            total += student_marks[j];
        }
        return total;
    }

    // Function to display total marks of each student
    static void Display_total_marks(int[][] student_marks)
    {
        for (int i = 0; i < student_marks.Length; i++)
        {
            int total = Total_marks(student_marks[i]);
            Console.WriteLine($"Total marks of student {i + 1} is: {total}");
        }
    }

    // Function to calculate average marks of each student
    static void Average_marks(int[][] student_marks)
    {
        for (int i = 0; i < student_marks.Length; i++)
        {
            float average = (float)Total_marks(student_marks[i]) / student_marks[i].Length;
            Console.WriteLine($"Average marks of student {i + 1} is: {average}");
        }
    }


    static void Main(string[] args)
    {
        int[][] student_marks = new int[3][];
        student_marks[0] = new int[] { 81, 75, 90 }; //maarks of student 1
        student_marks[1] = new int[] { 75, 98, 92, 90 }; //marks of student 2
        student_marks[2] = new int[] { 45, 70 }; //marks of student 3
        Console.WriteLine("Marks of students are:");
        Console.WriteLine("Student 1: " + string.Join(", ", student_marks[0]));
        Console.WriteLine("Student 2: " + string.Join(", ", student_marks[1]));
        Console.WriteLine("Student 3: " + string.Join(", ", student_marks[2]));
        Display_total_marks(student_marks);
        Average_marks(student_marks);


    }
}
