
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
PrintAverage([2, 3, 4]);
PrintAvePrintWithNegativesReplacedrage([2, 3, 4, 5, -12, -13, -14]);
#region Task 1 Void
static void PrintBookLabe(string a, string b)
        {
            Console.WriteLine(a); Console.WriteLine(b);
        }
        #endregion
        #region Task 1 Return
         static string CreateBookLabel(string c, string d)
        {
            return c + "\n" + d;

        }
        #endregion
        #region Task 2 Void
         static void PrintOrderTotal(decimal a, decimal b)
        {
            decimal c = a * b;
            Console.WriteLine(c);

        }
        #endregion
        #region Task 2 Return
         static decimal CalculateTotal(decimal a, decimal b)
        {
            return a + b;
        }
        #endregion
        #region Task 3 Void
         static void PrintSavingsPlan(int a, double b)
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
         static string CreateSavingsPlan(int c, double d)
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
         static void PrintPasswordResult(string x)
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

                }
                Console.WriteLine("Sifre Uygun deyil");


            }
        }
        #endregion
        #region Task 4 Return
   static bool IsValidPassword(string password)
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
        #region     Task 5 Void

         static void PrintReceipt(int[] tickets)
        {
            int sum = 0;
            for (int i = 0; i < tickets.Length; i++)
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
#endregion
#region Task 5 Return
static decimal GetTicketPrice(int age)
        {
            if (age < 12)
            {
                return 4;
            }
            else if (age >= 12 && age < 65) { return 8; }
            else
            {
                return 6;

            }


        }
static decimal CalculateGroupTotal(int[] ages)
        {
            decimal sum = 0;
            for (int i = 0; i < ages.Length; i++)
            {
                sum += GetTicketPrice(ages[i]);
            }

            Console.WriteLine(ages.Length);
            Console.WriteLine(sum);

            return sum;
        }





#endregion

#region Task 6 Void
static void PrintAverage(int[] nums)
{
    int sum = 0;
    for (int i = 0; i < nums.Length; i++)
    {
        sum += nums[i];
    }
    Console.WriteLine(sum / nums.Length);
}
PrintAverage([2, 3, 4]);

#endregion
#region Task 6 Return
static double CalculateAverage(int[] nums)
{
    int sum = 0;
    for (int i = 0; i < nums.Length; ++i)
    {
        sum += nums[i];

    }
    return sum / nums.Length;
}
#endregion

#region Task 7 Void
static void PrintAvePrintWithNegativesReplacedrage(int[] nums)
{
    for (int i = 0; i < nums.Length; i++)
    {
        
        if (nums[i] < 0)
        {
            nums[i] = 0;
        }

    }
    Console.WriteLine(String.Join(",",nums));

}
#endregion
#region Task 7 Return
static int[] ReplaceNegativesWithZero(int[] nums)
{
    for (int i = 0; i < nums.Length; i++)
    {

        if (nums[i] < 0)
        {
            nums[i] = 0;
        }
    }
    return nums;


}

#endregion


