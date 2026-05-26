using System.Text.Json;
using System;
using ConsoleApp8.Controller;

namespace ConsoleApp8
{
    class Program
    {
        static void Main(string[] args)
        {
            ContactContoller contoller = new ContactContoller();
            while (true)
            {
                Console.WriteLine("\n1-Add, 2-Delete 3-Exit");
                
                    string vote = Console.ReadLine();
                    if (vote == "1") contoller.Add();
                    else if (vote == "2") contoller.Delete();
                    else if (vote == "3") contoller.ListAll();
                    else if (vote == "0") break;
                }
          
            }
        }

}
