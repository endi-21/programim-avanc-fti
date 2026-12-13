namespace Lab04_Endi_Brahja
{
    internal class Llogaritesi
    {
        public decimal Shto(decimal a, decimal b)
        {
            return a+b;
        }

        public decimal Zbrit(decimal a, decimal b)
        {
            return a-b;
        }

        public decimal Shumezo(decimal a, decimal b)
        {
            return a*b;
        }

        public decimal Pjesto(decimal a, decimal b)
        {
            if (b == 0)
                throw new DivideByZeroException("Nuk pjesetohet me 0");
            return a / b;
        }

        public decimal Perqindja(decimal a)
        {
            return a / 100;
        }

        public decimal NdryshoShenjen(decimal a)
        {
            return -a;
        }

        public decimal Rrenja(decimal a)
        {
            if (a < 0)
                throw new ArgumentException("Nuk ka rrenje per numer negativ");
            return (decimal)Math.Sqrt((double)a);
        }

        public decimal Katrori(decimal a)
        {
            return a*a;
        }

        public decimal Inversi(decimal a)
        {
            return Pjesto(1, a);
        }

        public decimal Llogarit(decimal a, string veprimi, decimal b)
        {
            switch (veprimi)
            {
                case "+": return Shto(a, b);
                case "-": return Zbrit(a, b);
                case "*": return Shumezo(a, b);
                case "/": return Pjesto(a, b);
                default: throw new ArgumentException("Veprim i panjohur");
            }
        }
    }
}
