namespace Session2
{

    internal class Program
    {
        static void Main(string[] args)
        {
            /*
             * 1-
            Console.WriteLine("Enter Your Number");
            int x = int.Parse(Console.ReadLine());
            Console.WriteLine(x);
            */
            /*
             * 2-
            String x = "Yahia Hany";
            int y = Convert.ToInt32(x);
            Console.WriteLine(x);
            ***Output:System.FormatException: 'The input string 'Yahia Hany' was not in a correct format.'***
            */
            /*
             * 3-
            float x = 9.66f;
            float y = 6.34f;
            Console.WriteLine(x + y);
            ***Output:16***
            */
            /*
            4-
            string x = "yahia hany";
            string y = x.Substring(0,4);
            Console.WriteLine(y);
            */
            /*
             *5-
            int x = 7;
            int y = x;

            y = 5;
            Console.WriteLine($"x = {x}");
            Console.WriteLine($"y = {y}");

            ***nothing happen x=7 & y=5 modifiyng one doesnt change other***
            */
            /*
             * 6-
            int[] x = { 1, 2, 3 };
            int[] y = x;  

            y[0] = 99;     

            Console.WriteLine(x[0]);
            Console.WriteLine(y[0]);
            
            ***x changed with y***
            */
            /*
            7-
            string x ="yahia" ;
            string y = "Hany";
            string z = x+" "+y ;
            Console.WriteLine(z);
            */
            /*
             * 8-  b)A value 1 will be assigned to d.
             * 9-  d)6 1
             * 10  d)7 7
             */
        }
    }
}
