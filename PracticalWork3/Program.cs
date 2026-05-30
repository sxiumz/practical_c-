using PracticalWork3;
using System;
using System.Text;

namespace PracticalWork3
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            Task1_FileAnalyzer.Run();
            Task2_DirectoryInspector.Run();
            Task3_LargestFile.Run();
            Task4_CacheCleaner.Run();

            if (args.Length > 0)
            {
                Task5_CLIAnalyzer.Run(args[0]);
            }
        }
    }
}