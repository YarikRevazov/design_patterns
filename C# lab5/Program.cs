using System;
//новый тип данных .КОНТЕЙНЕР 
struct Prices
{
    public int drink;   // цена за 1 единицу
    public int first;  
    public int second;  
}

struct Choices
{
    public int drink;   // заказанное кол-во
    public int first;  
    public int second; 
}

class Program
{
    static void Main()
    {
        Prices prices = new Prices { drink = 10, first = 20, second = 30 };

        // Клиент 1 -отдельный блок видимости
        {
            Choices order = new Choices { drink = 3, first = 0,  second = 4 };
            ProcessCustomer(1, prices, order);
        }

        // Клиент 2 
        {
            Choices order = new Choices { drink = 0,   first = 3, second = 2 };
            ProcessCustomer(2, prices, order);
        }
    }

    // Функция
    static int CustomerTotal(Prices p, Choices c)
    {
        p.drink = 9;
        int cost = c.drink * p.drink + c.first * p.first + c.second * p.second;
        return cost;
    }

    static void ProcessCustomer(int clientNumber, Prices prices, Choices order)
{
    int total = CustomerTotal(prices, order);
    Console.WriteLine($"Клиент {clientNumber}: {total} лей.");
}



}