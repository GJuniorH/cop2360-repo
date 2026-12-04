using System;
using System.Collections.Generic;

// Name: Gerson Henriquez and Devonte Pandohie
// Date: 12/03/2026

namespace ContractorApp
{
    ///Base class: holds general information about contractors.

    public class Contractor
    {
        //Member variables 
        private string name;
        private int number;
        private int startDate;

        //Constructors

        //Default constructor
        public Contractor()
        {
            name = "Unknown";
            number = 0;
            startDate = 00000000;
        }

        //Parameterized constructor
        public Contractor(string Name, int Number, int StartDate)
        {
            name = Name;
            number = Number;
            startDate = StartDate;
        }

        //Accessors and mutators

        public string Name
        {
            get { return name; }
            set { name = value.Trim(); }
        }

        public int Number
        {
            get { return number; }
            set { number = value;}
    
        }

        public int StartDate
        {
            get { return startDate; }
            set { startDate = value.Date; }
        }

    }

    ///Derived class: contractor who works a shift at an hourly rate
    public class Subcontractor : Contractor
    {
        public const int DayShift = 1;
        public const int NightShift = 2;
        public const float NightDifferential = 0.03f; // 3% shift differential

        //Member variables
        private int shift;
        private double hourlyPayRate;

        //Default constructor
        public Subcontractor() : base()
        {
            shift = DayShift;
            hourlyPayRate = 0.0;
        }

        // Parameterized constructor
        public Subcontractor(string name, int number, int startDate, int shift, double hourlyPayRate) : base(name, number, startDate)
        {
            this.shift = shift;
            this.hourlyPayRate = hourlyPayRate;
        }

        //Accessors
        public int Shift
        {
            get { return shift; }
        }

        public double HourlyPayRate
        {
            get { return hourlyPayRate; }
        }

        // Friendly text for the shift
        public string ShiftName
        {
            get { return shift == NightShift ? "Night" : "Day"; }
        }

        ///Computes gross pay for the hours worked. Night shift (2) receives a 3% shift differential; day shift (1) doesn't
        public float ComputePay(float hoursWorked)
        {
            float basePay = (float)hourlyPayRate * hoursWorked;

            if (shift == NightShift)
                return basePay * (1.0f + NightDifferential);

            return basePay;
        }

    }

    
    ///Demonstration program, lets user create Subcontractors
    public class Program
    {
        public static void Main(string[] args)
        {
            var subcontractors = new List<Subcontractor>();
            var hoursWorked = new List<float>();

            Console.WriteLine("=== Subcontractor Pay Calculator ===");

            do
            {
                Console.WriteLine();
                Console.WriteLine("--- New Subcontractor ---");

                string name = ReadNonEmptyString("Contractor name: ");
                int number = ReadInt("Contractor number: ", 0, int.MaxValue);
                int startDate = ReadDate("Start date: ");
                int shift = ReadInt("Shift (1 = Day, 2 = Night): ", 1, 2);
                double rate = ReadDouble("Hourly pay rate: ", 0.0, 10000.0);
                float hours = (float)ReadDouble("Hours worked: ", 0.0, 1000.0);

                Subcontractor sub = new Subcontractor(name, number, startDate, shift, rate);
                subcontractors.Add(sub);
                hoursWorked.Add(hours);

                Console.WriteLine();
                Console.WriteLine(sub);
                Console.WriteLine($"Pay for {hours} hours: {sub.ComputePay(hours)}");

            } while (AskYesNo("\nAdd another subcontractor? (Y/N): "));

            //Summary
            Console.WriteLine();
            Console.WriteLine("=== Summary ===");
            Console.WriteLine($"{"Name",-20}{"No.",-8}{"Start",-12}{"Shift",-7}{"Rate",-10}{"Hours",-8}{"Pay",10}");
            Console.WriteLine(new string('-', 75));

            float total = 0f;
            for (int i = 0; i < subcontractors.Count; i++)
            {
                Subcontractor s = subcontractors[i];
                float pay = s.ComputePay(hoursWorked[i]);
                total += pay;

                Console.WriteLine($"{s.Name,-20}{s.Number,-8}{s.StartDate:MM/dd/yyyy}  {s.ShiftName,-7}{s.HourlyPayRate,-10:C2}{hoursWorked[i],-8}{pay,10:C2}");
            }

            Console.WriteLine(new string('-', 75));
            Console.WriteLine($"{"Total payroll:",-65}{total,10:C2}");
        }

        // Input helpers (keep asking until the input is valid)

        private static string ReadNonEmptyString(string prompt)
        {
            while (true)
            {
               // Unfinished
            }
        }

        private static int ReadInt(string prompt, int min, int max)
        {
            while (true)
            {
                // Unfinished
            }
        }

        private static double ReadDouble(string prompt, double min, double max)
        {
            while (true)
            {
                // Unfinished
            }
        }

        private static int ReadDate(string prompt)
        {
            while (true)
            {
               // Unfinished
            }
        }

        private static bool AskYesNo(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string input = (Console.ReadLine() ?? "").Trim().ToUpper();
                if (input == "Y" || input == "YES") return true;
                if (input == "N" || input == "NO") return false;
                Console.WriteLine("  Please enter Y or N.");
            }
        }
    }
}
