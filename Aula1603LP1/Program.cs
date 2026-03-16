using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Aula1603LP1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //Faça um rpograma em C# que leia 2 valores inteiros a e b. Se os valores forem iguais deverá se
            //somar os dois, caso contrário, multiplique-os em em ambos os casos atribua o resultado a uma
            //variavel c. Ao final exiba a variavel c.

            int a, b, c;

            Console.Write("Valor 1:");
            a = int.Parse(Console.ReadLine());

            Console.Write("Valor 2:");
            b = int.Parse(Console.ReadLine());

            if (a == b)
                c = a + b;

            else
                c = a * b;

            Console.WriteLine(c);



        }
    }
}
