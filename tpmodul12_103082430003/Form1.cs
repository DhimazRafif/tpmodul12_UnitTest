using System.Security.Policy;
using tpmodul12_103082430003;

namespace tpmodul12_103082430003
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();   
        }


        private void btnInput_Click(object sender, EventArgs e)
        {
            int angka = int.Parse(tbAngka.Text);
            CariTanda ct = new CariTanda();
            string hasil = ct.CariTandaBilangan(angka);

            lblHasil.Text = hasil;
        }

        
    }
}
