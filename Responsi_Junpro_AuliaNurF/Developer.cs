using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Responsi_Junpro_AuliaNurF
{
    public abstract class Developer
    {
        private int fitur;
        private int bug;
        public int Fitur
        {
            get { return fitur; }
            set { fitur = value; }
        }
        public int Bug
        {
            get { return bug; }
            set { bug = value; }
        }
        public abstract decimal HitungGaji();
    }

    public class DeveloperFulltime : Developer
    {
        public override decimal HitungGaji()
        {
            if (Fitur <= 0) { MessageBox.Show("Fitur tidak boleh 0 atau negatif!"); }
            if (Bug <= 0) { MessageBox.Show("Bug tidak boleh 0 atau negatif!"); }
            int skor = 10 * Fitur - 5 * Bug;
            decimal gajiPokok = 5000000;
            decimal totalGaji = gajiPokok + skor * 20000;
            return totalGaji;
        }
    }
    public class DeveloperFreelance : Developer
    {
        public override decimal HitungGaji()
        {
            if (Fitur <= 0) { MessageBox.Show("Fitur tidak boleh 0 atau negatif!"); }
            if (Bug <= 0) { MessageBox.Show("Bug tidak boleh 0 atau negatif!"); }
            int skor = 100 * (1 - 2 * Bug / 3 * Fitur);
            decimal totalGaji = 0;
            if (skor >= 80) totalGaji = 500000 * Fitur;
            else if (skor >= 50) totalGaji = 400000 * Fitur;
            else totalGaji=250000 * Fitur;
            return totalGaji;
        }
    }
}
