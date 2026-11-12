namespace Task1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PrintBookLabe("Hello", "Dmitri.J");
            CreateBookLabel("the wolfs", "Michel.D");
            PrintOrderTotal(2, 3);
            CalculateTotal(2, 3);
            PrintSavingsPlan(5, 4);
            CreateSavingsPlan(5, 6);
            PrintPasswordResult("kjhddekjhj");
            IsValidPassword("12345678");
            PrintReceipt(new int[] { 10, 20, 30, 40 });
            CalculateGroupTotal(new int[] { 10, 20, });
        }
        #region Task 1 Void
        public static void PrintBookLabe(string a, string b)
        {
            Console.WriteLine(a); Console.WriteLine(b);
        }
        #endregion
        #region Task 1 Return
        public static string CreateBookLabel(string c, string d)
        {
            return c + "\n" + d;

        }
        #endregion
        #region Task 2 Void
        public static void PrintOrderTotal(decimal a, decimal b)
        {
            decimal c = a * b;
            Console.WriteLine(c);

        }
        #endregion
        #region Task 2 Return
        public static decimal CalculateTotal(decimal a, decimal b)
        {
            return a + b;
        }
        #endregion
        #region Task 3 Void
        public static void PrintSavingsPlan(int a, double b)
        {
            double sum = 0;
            for (int i = 1; i <= a; i++)
            {
                sum += b;
                Console.WriteLine($"Gun-{i}:{sum}");
            }
        }
        #endregion

        #region Task 3 Return
        public static string CreateSavingsPlan(int c, double d)
        {
            double sum = 0;
            string result = "";
            for (int i = 1; i <= c; i++)
            {
                sum += d;

                result += $"Gun-{i};{sum}\n";
            }
            return result;
        }


        #endregion
        #region Task 4 Void
        public static void PrintPasswordResult(string x)
        {
            if (x.Length < 8)
            {
                Console.WriteLine("Sifre Uygun deyil");
            }
            else
            {
                foreach (char a in x)
                {
                    if (char.IsDigit(a)) { Console.WriteLine("Sifre Uygundur"); break; }

                } Console.WriteLine("Sifre Uygun deyil"); 


            }
        }
        #endregion
        #region Task 4 Return
        public static bool IsValidPassword(string password)
        {
            if (password.Length < 8)
            {
                return false;
            }
            else
            {
                foreach (char a in password)
                {
                    if (char.IsDigit(a)) { return true; }

                }
                    return false;

            }
        }

    #endregion
#region     Task 4 Return

public static void PrintReceipt(int[] tickets)
{
    int sum = 0;
 for (int i=0;i<tickets.Length; i++)
    {
        if (tickets[i] < 12)
        {
            sum += 4;
        }
        else if (tickets[i] >= 12 && tickets[i] < 65)
        {
            sum += 8;
        }
        else
        {
            sum += 6;
        }

    }
    Console.WriteLine("Biletlerin sayi:" + tickets.Length);
    Console.WriteLine("Toplam tutar:" + sum);
   
}
        public static decimal GetTicketPrice(int age)
        {
            if (age < 12)
            {
                return 4;
            }
            else if ( age >= 12&& age<65) { return 8; }
            else
            {
                return 6;
                
            }


        }
        public static decimal CalculateGroupTotal(int[] ages)
        {
            decimal sum = 0;
            for(int i = 0; i < ages.Length; i++)
            {
                sum+=GetTicketPrice(ages[i]);
            }
            
            Console.WriteLine(ages.Length);
            Console.WriteLine(sum);

            return sum;
        }



        }
    
}

        #endregion