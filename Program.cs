using System.Diagnostics;

namespace Files_Manage_Project
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Stopwatch sw = new Stopwatch();
            sw.Start();

            while (true)
            {

                Console.WriteLine("  Good morning '_' ");
                Console.Write("Please enter your Path:  ");
                string FoldarPath = Console.ReadLine();
                Console.Write("Please enter your word:  ");
                string searchword = Console.ReadLine();


                if (!Directory.Exists(FoldarPath))
                {
                    Console.WriteLine("your path invalid ");
                    return;
                }


                int counter = 0;
                string[] files = Directory.GetFiles(FoldarPath, "*.txt");



                List<string> list = new List<string>();



                foreach (string file in files)
                {
                    string[] lines = File.ReadAllLines(file);
                    foreach (string line in lines)
                    {
                        if (line.Contains(searchword))
                        {

                            counter++;
                            list.Add(line);

                        }
                    }
                }

                if (counter == 0)
                {
                    Console.WriteLine($"yoru word is : {searchword}");
                    Console.WriteLine("the word invalid");
                    Console.WriteLine("Good bye my frind '_'");
                    Console.WriteLine();
                    sw.Stop();
                    Console.WriteLine("(( Time taken in milliseconds ))  =  " + sw.ElapsedMilliseconds);
                    Console.WriteLine("(( Time taken in seconds    ))    =  " + sw.Elapsed.TotalSeconds);

                    return;
                }


                Console.WriteLine($" the word is : {searchword}");
                Console.WriteLine($" the sum of word is : {counter}");
                Console.WriteLine("=====================");


                for (int i = 0; i < list.Count; i++)
                { 
                    Console.WriteLine($" {i + 1} == {list[i]} ");
                }
                Console.WriteLine("========");
                Console.WriteLine("==============");
                sw.Stop();
                Console.WriteLine("(( Time taken in milliseconds ))  =  " + sw.ElapsedMilliseconds);
                Console.WriteLine("(( Time taken in seconds   ))    =  " + sw.Elapsed.TotalSeconds);
                Console.WriteLine("==================================");

            }

            

        }
    }
}   

