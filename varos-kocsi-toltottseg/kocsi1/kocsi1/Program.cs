using System.Collections.Generic;

namespace kocsi1
{
    public class  Jarmu
    {
        public int toltottseg;

        public Jarmu(int toltottseg)
        {
            this.toltottseg = toltottseg;
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {

            StreamReader sr = new StreamReader("adatok.csv");

            string lineHead = sr.ReadLine();

            string line;

            List<Varos> varosok = new List<Varos>();

            while ((line = sr.ReadLine()) != null)
            {
                string[] varos = line.Split(';');
                Varos v = new Varos(varos[0], int.Parse(varos[1]), varos[2] == "1" ? true : false, int.Parse(varos[3]), int.Parse(varos[4]));
                varosok.Add(v);

            }
            sr.Close();

            Jarmu auto = new Jarmu(100);
            

        }

        public double tavolsag(Varos v1, Varos v2)
        {
            return Math.Sqrt(Math.Pow(v2.x - v1.x, 2) + Math.Pow(v2.y - v1.y, 2));
        }
    }

}
