// int[] points = { 10, 20, 5, 15, 30, 8 };

// int sum = 0;

// foreach (int point in points)
// {
//     sum += point;
// }

// Console.WriteLine($"Общая сумма баллов: {sum}");

// int[] points = { 60, 80, 90, 70, 100 };
// int sum = 0;

// foreach (int point in points)
// {
//     sum += point;
// }

// double average = sum / points.Length;;

// Console.WriteLine($"Сумма: {sum}");
// Console.WriteLine($"Количество: {points.Length}");
// Console.WriteLine($"Среднее значение: {average:F2}");

// int[] temperatures = { 18, 7, 23, 4, 15, 9 };

// int min = temperatures[0];
// int max = temperatures[0];

// for (int i = 1; i < temperatures.Length ; i++)
// {
//     if (temperatures[i] < min)
//     {
//         min = temperatures[i];
//     }

//     if (temperatures[i] > max)
//     {
//         max = temperatures[i];
//     }
// }

// Console.WriteLine($"Минимум: {min}");
// Console.WriteLine($"Максимум: {max}");

// int[] numbers = { -3, 5, 0, 8, -2, 11, 0,1,5 };

// int positiveCount = 0;
// int negativeCount = 0;
// int zeroCount = 0;

// foreach (int number in numbers)
// {
//     if (number > 0)
//     {
//         positiveCount++;
//     }
//     else if (number < 0)
//     {
//         negativeCount++;
//     }
//     else
//     {
//         zeroCount++;
//     }
// }

// Console.WriteLine($"Положительных: {positiveCount}");
// Console.WriteLine($"Отрицательных: {negativeCount}");
// Console.WriteLine($"Нулей: {zeroCount}");

// int[] numbers = { -7, 4, 12, -3, 0, 9, -2, 5 };

// int sum = 0;

// foreach (int number in numbers)
// {
//     if (number > 0)
//     {
//         sum += number;
//     }
// }

// Console.WriteLine($"Сумма чётных чисел: {sum}");

//задача A
// int[] numbes = { -7, 4, 12, -3, 0, 9, -2, 5 };

// int su = 0;

// foreach (int number in numbes)
// {
//     if (number < 0)
//     {
//         su += number;
//     }
// }

// Console.WriteLine($"Сумма отрицательных чисел: {su}");

//индивидаул  4
// int[] numbers = { 7, -4, 12, -9, 0, 3, -2, 15 };
// int count = 0;

// foreach(int i in numbers)
// {
//     if (i < 0){count++;}
// }
// Console.WriteLine(count);