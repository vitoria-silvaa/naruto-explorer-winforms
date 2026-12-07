using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace Vitoria_Naruto
{
    public partial class IntroForm : Form
    {
        public IntroForm()
        {
            InitializeComponent();
            AjusteTela.Aplicar(this, 1924, 1055);

            // Caminho do arquivo[
            string caminho = Application.StartupPath + @"\musicas\";

            // Configurações do player
            axWindowsMediaPlayer1.settings.autoStart = true; // Começa automaticamente
            axWindowsMediaPlayer1.URL = caminho + "abertura1.mp4";           // Define o arquivo
                                                                             // axWindowsMediaPlayer1.Ctlcontrols.play();     // Opcional, não precisa se autoStart = true

            // Associa o evento PlayStateChange
            axWindowsMediaPlayer1.PlayStateChange += axWindowsMediaPlayer1_PlayStateChange;

            // Esconde imagem e botão no início
            pictureBox1.Visible = false;
            button1.Visible = false;
        }


        private void axWindowsMediaPlayer1_Enter(object sender, EventArgs e)
        {

        }

        private void axWindowsMediaPlayer1_PlayStateChange(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            // Quando o vídeo terminar
            // 8 = MediaEnded
            if (e.newState == 8)
            {
                // Esconde o player
                axWindowsMediaPlayer1.Visible = false;

                // Mostra a imagem e o botão
                pictureBox1.Visible = true;
                button1.Visible = true;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            ExplorerForm form = new ExplorerForm();
            form.Show();

            this.Visible = false;
        }
    }
}
