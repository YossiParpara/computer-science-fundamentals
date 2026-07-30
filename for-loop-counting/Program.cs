using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
  internal class Program
  {
    static void Main(string[] args)
    {
      int twoAssignment = 0;
      int oneAssignment = 0;
      int noAssignment = 0;

      for (int i = 1; i <= 20; i++)
      {
        Console.WriteLine("Submitted the first assignment");
        int first = int.Parse(Console.ReadLine());
        Console.WriteLine("Submitted the second assignment");
        int second = int.Parse(Console.ReadLine());
        if (first != -1 && second != -1)
          twoAssignment++;
        else if (first == -1 && second == -1)
          noAssignment++;
        else
          oneAssignment++;
      }
      Console.WriteLine("Submitted two assignments: " + twoAssignment);
      Console.WriteLine("Submitted one assignments: " + oneAssignment);
      Console.WriteLine("Not submitted assignments: " + noAssignment);
    }
  }
}
