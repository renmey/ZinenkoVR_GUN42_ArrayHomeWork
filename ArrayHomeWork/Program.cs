namespace ArrayHomeWork
{
    internal class Program
    {
        static void Main(string[] args)
        {

            // Здесь массивы заданий 1-4

            //1
            int[] array1 = new int[8];
            array1[0] = 0;
            array1[1] = 1;

            for (int i = 2; i < array1.Length; i++)
            {

                array1[i] = array1[i - 1] + array1[i - 2];

            }

            foreach (int a in array1)
            {

                Console.Write(a + " ");
            }

            Console.WriteLine();
            //2
            string[] months = { "January", "February", "March", "April", "May", "June",
                "July", "August", "September", "October", "November", "December" };

            foreach (string m  in months)
            {
                Console.Write(m + " ");
            }

            Console.WriteLine();

            //3

            // создаем базовый двумерный массив
            int[,] arr1 = {{ 2, 3, 4 },
                           { 2, 3, 4 },
                           { 2, 3, 4 } };

            // в цикле возводим числа в строке в определенную степень
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    arr1[i, j] = (int)Math.Pow(arr1[i, j], i + 1);
                }
                
            }

            // вывод обновленного двумерного массива
            for (int i = 0; i < 3; i++)
            {
                for (int j = 0; j < 3; j++)
                {
                    Console.Write(arr1[i,j] + " ");
                }
                Console.WriteLine();
            }


            Console.WriteLine();


            //4

            double[] arr2 = { 1, 2, 3, 4, 5 };
            double[] arr3 = { Math.E, Math.PI };
            double[] arr4 = { Math.Log10(1), Math.Log10(10), Math.Log10(100), Math.Log10(1000) } ;

            double[][] jAray = {arr2, arr3,  arr4};

            foreach (var a in jAray)
            {
                foreach (var b in a)
                {
                    Console.Write(b + " ");
                }
                Console.WriteLine();
            }

            Console.WriteLine();



            //5

            int[] array = { 1, 2, 3, 4, 5 };
            int[] array2 = { 7, 8, 9, 10, 11, 12, 13 };

            Array.Copy(array,  array2, 3);

            foreach(var a in array2)
            {
                Console.Write(a+ " ");
            }

            Console.WriteLine();

            //6

            Array.Resize(ref array, array.Length * 2);
            Console.WriteLine(array.Length);

           


        }
    }
}
