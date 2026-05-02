using System;

namespace DLLMake1_1 {
   
        public class Info
    {
        public static void ShowMessage()
        {
            Console.WriteLine("это сообщ из DLL");
        }
    }
}

// 2.
//    public class mathvytile
//{
//    public static long faki(int n)
//    {
//        long resyl = 1;

//        for (int i = 1; i <= n; i++)
//            resyl *= i;

//        return resyl;
//    }

//    public static bool ronaldoprime(int n)
//    {
//        if (n < 2) return false;

//        for (int i = 2; i <= Math.Sqrt(n); i++)
//            if (n % i == 0)
//                return false;

//        return true;
//    }

//    public static bool isda(int n)
//    {
//        return n % 2 == 0;
//    }

//    public static bool isnet(int n)
//    {
//        return n % 2 != 0;
//    }
//}
//}

// 3.
//public class fraka
//{
//    public int neme { get; set; }
//    public int dema { get; set; }

//    public fraka(int nem, int den)
//    {
//        neme = nem;
//        dema = den == 0 ? 1 : den;
//    }

//    public double dvoiyna()
//    {
//        return (double)neme / dema;
//    }

//    public fraka Add(fraka drygie)
//    {
//        int num = neme * drygie.dema + drygie.neme * dema;
//        int den = dema * drygie.dema;
//        return new fraka(num, den);
//    }

//    public fraka sub5(fraka drygie)
//    {
//        int num = neme * drygie.dema - drygie.neme * dema;
//        int den = dema * drygie.dema;
//        return new fraka(num, den);
//    }

//    public override string ToString()
//    {
//        return $"{neme}/{dema}";
//    }
//}
