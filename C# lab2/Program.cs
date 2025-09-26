using System;
using System.Threading;

// ----- 1) Просто печать -----
// Console.WriteLine("Hello, Jerry");

// ----- 2) Функция печатает A B C -----
void PrintABC()
{
    Console.WriteLine("A");
    Console.WriteLine("B");
    Console.WriteLine("C");
}

// PrintABC();
// Thread.Sleep(500);
// PrintABC();
// Thread.Sleep(500);
// PrintABC();

// ----- 3) Три функции A, B, C -----
void B()
{
    Console.WriteLine("B");
}

void C()
{
    Console.WriteLine("C");
}

void A()
{
    Console.WriteLine("A (начало)");
    B();
    C();
    Console.WriteLine("A (конец)");
}

// A();
// A();