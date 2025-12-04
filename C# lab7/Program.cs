using System;

class Program
{
    // Функция с циклом for — выполняет только логику
    static void SumArraysFor(int[] first, int[] second, int[] result)
    {
        if (first.Length != second.Length || first.Length != result.Length)
        {
            throw new ArgumentException("Длины массивов должны быть одинаковыми!");
        }

        for (int i = 0; i < first.Length; i++)
        {
            result[i] = first[i] + second[i];
        }
    }

    // Функция с циклом while — выполняет только логику
    static void SumArraysWhile(int[] first, int[] second, int[] result)
    {
        if (first.Length != second.Length || first.Length != result.Length)
        {
            throw new ArgumentException("Длины массивов должны быть одинаковыми!");
        }

        int i = 0;
        while (i < first.Length)
        {
            result[i] = first[i] + second[i];
            i++;
        }
    }

    static void Main()
    {
        // Создание массивов в основной функции
        int[] first = { 2, 4, 6, 8 };
        int[] second = { 1, 3, 5, 7 };
        int[] result = new int[first.Length];

        // Вызов функции с циклом for
        SumArraysFor(first, second, result);

        // Печатает только основная функция
        Console.WriteLine("Результат (цикл for):");
        for (int i = 0; i < result.Length; i++)
        {
            Console.Write(result[i] + " ");
        }

        Console.WriteLine();

        // Вызов функции с циклом while
        SumArraysWhile(first, second, result);

        Console.WriteLine("Результат (цикл while):");
        for (int i = 0; i < result.Length; i++)
        {
            Console.Write(result[i] + " ");
        }

        Console.WriteLine();
    }
}


int count2 (int[] arr){
    int counter;
    counter = 0;

    for (int i = 0; i < arr.Length; i++){

        if (arr[i] == 2)
        {
            counter++;
        }
    }
    return counter;
}

int count3 (int[] a){
int Min = a[0];

for (int i = 0; i < arr.Length; i++){

    if (a[i] < Min){
        Min = a[i];
    }
}
return Min;

}
