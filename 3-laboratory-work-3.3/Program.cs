using System;

namespace lab03_03
{
    class Currency
    {
        protected double Value;
    }

    class CurrencyRUB : Currency
    {
        public CurrencyRUB(double val) => Value = val;
        public static double MultUSD = 1.0 / 90;
        public static double MultEUR = 1.0 / 100;
        public static implicit operator CurrencyUSD(CurrencyRUB rub) { return new CurrencyUSD(rub.Value * MultUSD); }
        public static implicit operator CurrencyEUR(CurrencyRUB rub) { return new CurrencyEUR(rub.Value * MultEUR); }
        public override string ToString()
        {
            return $"{Value}";
        }
    }

    class CurrencyUSD : Currency
    {
        public CurrencyUSD(double val) => Value = val;
        public static double MultRUB = 90;
        public static double MultEUR = 0.9;
        public static implicit operator CurrencyRUB(CurrencyUSD usd) { return new CurrencyRUB(usd.Value * MultRUB); }
        public static implicit operator CurrencyEUR(CurrencyUSD usd) { return new CurrencyEUR(usd.Value * MultEUR); }
        public override string ToString()
        {
            return $"{Value}";
        }
    }

    class CurrencyEUR : Currency
    {
        public CurrencyEUR(double val) => Value = val;
        public static double MultRUB = 100;
        public static double MultUSD = 1.1;
        public static implicit operator CurrencyRUB(CurrencyEUR eur) { return new CurrencyRUB(eur.Value * MultRUB); }
        public static implicit operator CurrencyUSD(CurrencyEUR eur) { return new CurrencyUSD(eur.Value * MultUSD); }
        public override string ToString()
        {
            return $"{Value}";
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            CurrencyUSD usd = new CurrencyUSD(15.5);
            CurrencyRUB rub = usd;
            CurrencyEUR eur = usd;
            Console.WriteLine(rub.ToString());
            Console.WriteLine(eur.ToString());
        }
    }
}