using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vitoria_Naruto
{
    public partial class EndingForm : Form
    {
        public EndingForm()
        {
            InitializeComponent();
            AjusteTela.Aplicar(this, 1924, 1055);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Você deseja realmente sair?", "Atenção",
                                      MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit(); 
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            SplashScreenForm form = new SplashScreenForm();
            form.Show();

            this.Visible = false;
        }
    }
}
