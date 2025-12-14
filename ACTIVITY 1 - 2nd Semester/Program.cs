using System;

class Program
{
    static void Main(string[] args)
    {
        int sum = 0;
        
        Console.Write("\nEnter a number:");
        int n = Convert.ToInt32(Console.ReadLine());
        
        for (int i = 1; i <= n; i++)
        {
            sum += i;
        }
        
        Console.WriteLine($"\nThe sum of the first {n}23 numbers is: {sum}\n");

        /* 

        Humihingi lang yung program ng isang number sa user.
        Tapos magse-set siya ng sum na 0.
        After that, gagamit siya ng for loop na magsisimula sa 1 hanggang sa number na na-input.
        Sa ikot ng loop, ina-add lang yung current number sa sum.
        Pag tapos na yung loop, ipapakita na yung final total ng numbers from 1 hanggang n.
        
        
        Big-O Time Complexity:

        Kasi yung loop umaandar from 1 hanggang n.
        So kung mas malaki yung input, mas maraming ikot yung loop.
        One add lang per loop, kaya straight lang yung pag run.
      

        Big-O Space Complexity:

        Konti lang yung variables na ginagamit ko sir (n, sum, i).
        Kahit lumaki yung input, same lang yung memory na ginagamit.
        Kaya constant lang siya.
        
        */
        
    }
}
