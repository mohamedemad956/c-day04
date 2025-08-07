using System;

namespace Day04
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region problem 1
            //int[] x=new int[3] ;
            //x[0] = 10 ;
            //x[1] = 20 ;
            //x[2] = 30 ;
            ////x[3] = 11;INDEXOUTOFRANGEEXCEPTION
            //Console.WriteLine(x[0]);
            //Console.WriteLine(x[1]);
            //Console.WriteLine(x[2]);

            //int[] y=new int[3] {40,50,60};
            //Console.WriteLine(y[0]);
            //Console.WriteLine(y[1]);
            //Console.WriteLine(y[2]);

            //int[] z = { 70, 80, 90 };
            //Console.WriteLine(z[0]);
            //Console.WriteLine(z[1]);
            //Console.WriteLine(z[2]); 
            #endregion

            #region problem 2
            //int[] arr1 = {123};
            //int[] arr2 = {456};
            //Console.WriteLine(arr1.GetHashCode());
            //Console.WriteLine(arr2.GetHashCode());
            //arr2 = arr1;
            //Console.WriteLine(arr1.GetHashCode());
            //Console.WriteLine(arr2.GetHashCode());
            //arr2 = (int[]) arr1.Clone();
            //Console.WriteLine(arr1.GetHashCode());
            //Console.WriteLine(arr2.GetHashCode()); 
            #endregion

            #region problem 3
            //int[,] x=new int[3,3];
            //for (int i = 0; i < x.GetLength(0); i++)
            //{
            //    Console.WriteLine($"for student num {i+1}");
            //    for (int j = 0; j < x.GetLength(1);)
            //    {
            //        Console.WriteLine($"for sbj num{j+1}");
            //        bool flag = int.TryParse(Console.ReadLine(),out x[i,j]);
            //        if (flag && x[i,j]>0)
            //        {
            //            j++;
            //        }
            //    }
            //}
            //Console.Clear();
            //for (int i = 0;i < x.GetLength(0);i++)
            //    for (int j = 0;j < x.GetLength(1);j++)
            //        Console.WriteLine(x[i,j]); 
            #endregion
            #region problem 4
            //int[] n = { 1, 6, 3};

            //foreach (int i in n)
            //{
            //    Console.WriteLine(i);
            //}
            //Array.Sort(n);
            //foreach (int i in n)
            //{
            //    Console.WriteLine(i);
            //}
            //Array.Reverse(n);
            //foreach (int i in n)
            //{
            //    Console.WriteLine(i);
            //}
            //int index= Array.IndexOf(n,6);

            //Console.WriteLine($"index of 6 is {index}");

            //Array.Clear(n, 1, 2);
            //Console.WriteLine("After Clear: " + string.Join(", ", n)); 
            #endregion
            #region problem 5
            //    int[] numbers = { 10, 20, 30, 40, 50 };

            //    //  for loop
            //    Console.WriteLine("Using for loop:");
            //    for (int i = 0; i < numbers.Length; i++)
            //    {
            //        Console.WriteLine(numbers[i]);
            //    }

            //    Console.WriteLine("----------------");

            //    //  foreach loop
            //    Console.WriteLine("Using foreach loop:");
            //    foreach (int num in numbers)
            //    {
            //        Console.WriteLine(num);
            //    }

            //    Console.WriteLine("----------------");

            //    //  while loop (in reverse)
            //    Console.WriteLine("Using while loop (reverse):");
            //    int index = numbers.Length - 1;
            //    while (index >= 0)
            //    {
            //        Console.WriteLine(numbers[index]);
            //        index--;
            //    } 
            #endregion
            #region problem 6
            //int num;
            //bool flag;

            //do
            //{
            //    Console.WriteLine("enter positive odd number.");
            //    flag = int.TryParse(Console.ReadLine(), out  num);
            //}
            //while (num <0||num%2==0||!flag); 
            #endregion


            #region problem 7
            //    int[,] matrix = {
            //    { 1, 2, 3 },
            //    { 4, 5, 6 },
            //    { 7, 8, 9 }
            //};
            //    Console.WriteLine("Matrix contents:");
            //    for (int row = 0; row < matrix.GetLength(0); row++) 
            //    {
            //        for (int col = 0; col < matrix.GetLength(1); col++) 
            //        {
            //            Console.Write(matrix[row, col] + "\t");
            //        }
            //        Console.WriteLine(); 
            //    } 
            #endregion

            #region problem 8
            //Console.Write("Enter month number (1-12): ");
            //int month = int.Parse(Console.ReadLine());


            //Console.WriteLine("\nUsing if-else:");
            //if (month == 1)
            //    Console.WriteLine("January");
            //else if (month == 2)
            //    Console.WriteLine("February");
            //else if (month == 3)
            //    Console.WriteLine("March");
            //else if (month == 4)
            //    Console.WriteLine("April");
            //else if (month == 5)
            //    Console.WriteLine("May");
            //else if (month == 6)
            //    Console.WriteLine("June");
            //else if (month == 7)
            //    Console.WriteLine("July");
            //else if (month == 8)
            //    Console.WriteLine("August");
            //else if (month == 9)
            //    Console.WriteLine("September");
            //else if (month == 10)
            //    Console.WriteLine("October");
            //else if (month == 11)
            //    Console.WriteLine("November");
            //else if (month == 12)
            //    Console.WriteLine("December");
            //else
            //    Console.WriteLine("Invalid month number!");


            //Console.WriteLine("\nUsing switch:");
            //switch (month)
            //{
            //    case 1: Console.WriteLine("January"); break;
            //    case 2: Console.WriteLine("February"); break;
            //    case 3: Console.WriteLine("March"); break;
            //    case 4: Console.WriteLine("April"); break;
            //    case 5: Console.WriteLine("May"); break;
            //    case 6: Console.WriteLine("June"); break;
            //    case 7: Console.WriteLine("July"); break;
            //    case 8: Console.WriteLine("August"); break;
            //    case 9: Console.WriteLine("September"); break;
            //    case 10: Console.WriteLine("October"); break;
            //    case 11: Console.WriteLine("November"); break;
            //    case 12: Console.WriteLine("December"); break;
            //    default: Console.WriteLine("Invalid month number!"); break;
            //} 
            #endregion

            #region problem 9
            //int[] numbers = { 7, 3, 9, 5, 3, 1, 9, 2 };

            //Console.WriteLine("Original array:");
            //Console.WriteLine(string.Join(", ", numbers));


            //Array.Sort(numbers);
            //Console.WriteLine("\nSorted array:");
            //Console.WriteLine(string.Join(", ", numbers));

            //Console.Write("\nEnter a number to search for: ");
            //int value = int.Parse(Console.ReadLine());

            //int firstIndex = Array.IndexOf(numbers, value);
            //int lastIndex = Array.LastIndexOf(numbers, value);

            //Console.WriteLine($"\nFirst occurrence of {value}: {firstIndex}");
            //Console.WriteLine($"Last occurrence of {value}: {lastIndex}"); 
            #endregion

            #region problem 10
            //int[] numbers = { 5, 10, 15, 20, 25 };
            //int sumFor = 0;
            //for (int i = 0; i < numbers.Length; i++)
            //{
            //    sumFor += numbers[i];
            //}
            //Console.WriteLine("Sum using for loop: " + sumFor);


            //int sumForeach = 0;
            //foreach (int number in numbers)
            //{
            //    sumForeach += number;
            //}
            //Console.WriteLine("Sum using foreach loop: " + sumForeach); 
            #endregion




        }
    
    }
}
