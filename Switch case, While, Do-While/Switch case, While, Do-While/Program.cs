// n ədədinin sadə və ya mürəkkəb olduğunu tap

//Console.Write("Enter a number: ");
//int n = Convert.ToInt32(Console.ReadLine());

//if (n <= 1)
//{
//    Console.WriteLine("Not a prime number");
//}
//else
//{
//    bool isPrime = true;
//    for (int i = 2; i <= Math.Sqrt(n); i++)
//    {
//        if (n % i == 0)
//        {
//            isPrime = false;
//            break;
//        }
//    }
//    Console.WriteLine(isPrime ? "Prime number" : "Composite number");
//}




// Verilmiş n tam ədədindəki rəqəmlərin sayını tapın

Console.Write("Enter a number: ");
int n = Convert.ToInt32(Console.ReadLine());

n = Math.Abs(n); 

int count = 0;
while (n > 0)
{
    n = n / 10;
    count++;
}

Console.WriteLine("Number of digits: " + count);


