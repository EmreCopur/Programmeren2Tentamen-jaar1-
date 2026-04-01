using System;
using System.Collections.Generic;
using System.Text;

namespace MyScheduler
{
    internal class Log
    {
        public void Succues(string foutMelding)
        {
            string _filePath = "../../../success.txt";
            try
            {
                using (StreamWriter sw = new StreamWriter(_filePath, true))
                {
                    sw.WriteLine(foutMelding);
                    
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
        public void Error(string foutMelding)
        {
            string _filePath = "../../../error.txt";
            try
            {
                using (StreamWriter sw = new StreamWriter(_filePath,true))
                {
                    sw.WriteLine(foutMelding);
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
