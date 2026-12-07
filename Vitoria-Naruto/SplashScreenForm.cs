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
    public partial class SplashScreenForm : Form
    {
        public SplashScreenForm()
        {
            InitializeComponent();
            AjusteTela.Aplicar(this, 1924, 1055);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            progressBar1.Visible = true;
            label1.Visible = true;
            timer1.Start();

        }

        private void progressBar1_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Você deseja realmente sair?", "Atenção",
                                     MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            label1.Text = progressBar1.Value + "%";


            if (progressBar1.Value < 100)
            {
                progressBar1.Value = progressBar1.Value + 100;
            }
            else
            {
                timer1.Stop();
                timer1.Enabled = false;

                IntroForm form = new IntroForm();
                form.Show();

                this.Visible = false;
            }
        }
    }
}
