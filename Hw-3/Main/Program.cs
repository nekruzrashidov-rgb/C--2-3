

//  Task1
//     void Print(int n)
// {
//     if(n == 0)
//     {
//         return;
//     }
//     Print(n-1);
//     System.Console.WriteLine(n);
// }
//     Print(10);


//  Task2
//     void Print2(int n)
// {
    
//     if(n == 11)
//     {
//         return;
//     }
//     Print2(n + 1);
//     System.Console.WriteLine(n);
// }
//     Print2(1);


//  Task3
//     int Sum(int num)
// {
//     if(num <= 1)
//     {
//         return 1;
//     }
//     else
//     {
//         return num + Sum(num - 1);
//     }
// }
// System.Console.WriteLine(Sum(10));





    //Task4
//      void Fact(int n)
// {
//    if(n == 0)
//    {
//        return;
//    }
 
      
//    Fact(n/10);
//    Console.Write(n%10 + " ");
// }
// int  n=Convert.ToInt32(Console.ReadLine());
//  Fact(n);


//task5
// int  cnt = 0;
// void Count(int n)
// {
//     if (n <= 0)
//     {
//         return;
//     }
//     Count(n / 10);
//     cnt ++;
// }
// int n = Convert.ToInt32(Console.ReadLine());
// Count(n);
// Console.WriteLine(cnt);




//Task6
// void Even(int a, int b)
// {
//     if(a > b) return;
//     if(a% 2 == 0)
//     Console.Write(a + " ");
//     Even(a+1, b);
// }

// void Odd(int a, int b)
// {
//     if(a > b) return;
//     if(a% 2 == 1)
//     Console.Write(a + " ");
//     Odd(a+1, b);
// }

//     int a = Convert.ToInt32(Console.ReadLine());
//     int b = Convert.ToInt32(Console.ReadLine());
    
//     Console.WriteLine($"All even numbers from {a} to {b} are :");
//     Even(a,b);
    
//     System.Console.WriteLine();
    
//     Console.WriteLine($"All odd numbers from {a} to {b} are :");
//     Odd(a,b);


