namespace differenza
{
    internal class Program
    {
        static int SommaQuadrati(int a, int b)
        {
            int sq = 0;

            for(int i=a; i<=b; i++)
            {
                sq = sq + (i * i);
            }

            return sq;
        }

        static int QuadratoSomma(int a, int b)
        {
            int qs = 0;

            for(int i=a; i<=b; ++i)
            {
                qs = qs + i;
            }

            qs = qs * qs;

            return qs;
        }

        static int Diff(int sq, int qs)
        {
            int diff;

            diff = sq - qs;

            return diff;
        }
        static void Main(string[] args)
        {
            int n1, n2;

            Console.WriteLine("Inserisci il primo numero");
            n1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Inserisci il secondo numero");
            n2 = Convert.ToInt32(Console.ReadLine());

            int SommaQ = SommaQuadrati(n1, n2), QuadS = QuadratoSomma(n1, n2);
            
            Console.WriteLine(Diff(SommaQ, QuadS));
        }   
    }   
}
