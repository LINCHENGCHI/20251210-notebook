using System;

namespace _20251210
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 一維陣列
            string[] names1 = { "陳會安", "江小魚", "陳允傑", "楊過", "小龍女" };
            int[] grades = { 98, 75, 56, 88, 67 };

            string myName = names1[2];
            int myGrade = grades[2];

            Console.WriteLine(myName);
            Console.WriteLine(myGrade);

            int sum = 0;
            foreach (int element in grades)
            {
                Console.WriteLine(element);
                sum += element;
            }
            Console.WriteLine("總分：" + sum);

            // 一維陣列輸出
            string output = "";
            for (int i = 0; i < grades.Length; i++)
            {
                output += names1[i] + "\t" + grades[i] + "\r\n";
            }
            Console.WriteLine("=== 名字與成績列表 ===");
            Console.WriteLine(output);

            // 二維陣列
            int[,] grades2 = new int[2, 3]
            {
                { 54, 68, 93 },
                { 67, 78, 89 }
            };

            Console.WriteLine("=== 二維陣列成績 ===");
            for (int r = 0; r < grades2.GetLength(0); r++)
            {
                for (int c = 0; c < grades2.GetLength(1); c++)
                {
                    Console.Write(grades2[r, c] + "\t");
                }
                Console.WriteLine();
            }

            // 使用 output2 輸出二維陣列
            string output2 = "";
            for (int i = 0; i < grades2.GetLength(0); i++)
            {
                for (int j = 0; j < grades2.GetLength(1); j++)
                    output2 += grades2[i, j] + "\t";
                output2 += "\r\n";
            }
            Console.WriteLine("=== 二維陣列成績 (用 output2) ===");
            Console.WriteLine(output2);

            //宣告不規則陣列的語法和之前的二維陣列有些不同，m一維是一個][ ]；二維是[][]
            string[][] classes = new string[3][];
            classes[0] = new string[2];
            classes[1] = new string[3];
            classes[2] = new string[2];

        }
    }
}
