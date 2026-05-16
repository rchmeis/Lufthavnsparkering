using System;
using System.ComponentModel;
using System.Globalization;

namespace Lufthavnsparkering
{
    internal class Program
    {
        static void Main(string[] args)
        {

            /*Console.Write("Har du en gyldig parkeringslicens? Tast ja/nej: ");
            string input_licence = Console.ReadLine().ToLower();
            Console.Write("Er din parkeringstilladelse aktiv? Tast ja/nej: ");
            string input_permit = Console.ReadLine().ToLower();
            Console.Write("Er du medarbejder på lufthavnen? Tast ja/nej; ");
            string input_employee = Console.ReadLine().ToLower();

            bool licencePermitOK = input_licence == "ja" && input_permit == "ja";

            TimeSpan nonEmployeeStart = new TimeSpan(8, 0, 0); //08:00
            TimeSpan nonEmployeeEnd = new TimeSpan(18, 0, 0); //18:00
            TimeSpan currentTime = DateTime.Now.TimeOfDay;     //hent klokkeslet fra systemet

            
            if (licencePermitOK && input_employee == "ja")
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("ja, du må gerne parkere.");
                Console.ResetColor();
            }
            else if (licencePermitOK && (currentTime >= nonEmployeeStart && currentTime< nonEmployeeEnd))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Ja, du må gerne parkere");
                Console.ResetColor();
            }
            else {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.WriteLine("Du må ikke parkere");
                Console.ResetColor();
            }*/
               

            Console.Write("Har du en gyldig parkeringslicens? Tast ja/nej: ");
            string input_license = Console.ReadLine().ToLower();
            bool licence = (input_license == "ja");
            
            Console.Write("Er din parkeringstilladelse aktiv? Tast ja/nej: ");
            string input_permission = Console.ReadLine().ToLower();
            bool permission = (input_permission == "ja");
               
            Console.Write("Er du medarbejder på lufthavnen? Tast ja/nej: ");
            string input_employed = Console.ReadLine().ToLower();
            bool employee = (input_employed == "ja");

            TimeSpan parkingstart = new TimeSpan(8, 0, 0);
            TimeSpan parkingEnd = new TimeSpan(18, 0, 0);
            TimeSpan currentTime = DateTime.Now.TimeOfDay;

            if (licence && permission && employee)
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Du må gerne parkere");
                Console.ResetColor();
            }
            else if(licence && permission && (currentTime >= parkingstart && currentTime < parkingEnd))
            {
                Console.ForegroundColor = ConsoleColor.Green;
                Console.WriteLine("Du må gerne parkere");
                Console.ResetColor();
            }
            else
            {
                Console.ForegroundColor = ConsoleColor.Red;
                Console.Beep();
                Console.WriteLine("Du må ikke parkere");
                Console.ResetColor();
            }

                                   
             //TimeSpan → represents a time interval or time-of-day             
     
        }
    }
}
