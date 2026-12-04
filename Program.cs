int[] scores = { 60, 80, 40, 80, 90 };
// int sum = 0;

// int SumArray(int[] scores)
// {
//     foreach (int score in scores)
//     {
//         sum += score;
//     }
//     return sum;
// }

// Console.WriteLine(SumArray(scores));

//Найдите ошибку: сумма элементов
// int SumArray(int[] numbers)
// {
//     int sum = 0;

//     foreach (int number in numbers)
//     {
//         sum += number;
//     }

//     return sum;
// }

// Console.WriteLine(SumArray(new int[] { 5, -2, 7 }));

// int CountAtLeast(int[] numbers , int limit)
// {
//     int count = 0;
//  foreach (int number in numbers)
//     {
//         if (number >= limit)
//         {
//             count++;
//         }
//     }

//     return count;
// }
// Console.WriteLine(CountAtLeast(scores, 50));

//Найдите ошибку: количество элементов
// int CountAtLeast(int[] numbers, int limit)
// {
//     int count = 0;

//     foreach (int number in numbers)
//     {
//         if (number >= limit)
//         {
//             count++;
//         }
//     }

//     return count;
// }
// Console.WriteLine(CountAtLeast(new int[] { 40, 50, 80 }, 50));
// 

//Найдите ошибку: минимум
int FindMin(int[] numbers)
{
    int min = 0;

    foreach (int number in numbers)
    {
        if (number < min)
        {
            min = number;
        }
    }

    return min;
}
Console.WriteLine(FindMin(new int[] { 12, 4, 9 }));