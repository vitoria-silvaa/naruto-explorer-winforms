using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Vitoria_Naruto
{
    internal static class AjusteTela
    {
        private static void GuardarFontes(
            Control controle,
            Dictionary<Control, System.Drawing.Font> fontes)
        {
            if (controle is Label ||
                controle is ButtonBase ||
                controle is GroupBox ||
                controle is TextBoxBase ||
                controle is ListBox ||
                controle is ComboBox)
            {
                fontes[controle] = controle.Font;
            }

            foreach (Control filho in controle.Controls)
                GuardarFontes(filho, fontes);
        }

        public static void Aplicar(Form tela, int largura, int altura)
        {
            tela.AutoScaleMode = AutoScaleMode.None;
            tela.WindowState = FormWindowState.Normal;

            var area = Screen.FromControl(tela).WorkingArea;

            int bordaX = Math.Max(0,
                tela.Width - tela.ClientSize.Width);

            int bordaY = Math.Max(0,
                tela.Height - tela.ClientSize.Height);

            float escala = Math.Min(
                (area.Width - bordaX - 16f) / largura,
                (area.Height - bordaY - 16f) / altura
            );

            escala = Math.Min(1f, escala);

            var fontes =
                new Dictionary<Control, System.Drawing.Font>();

            GuardarFontes(tela, fontes);

            tela.SuspendLayout();

            tela.Scale(new System.Drawing.SizeF(escala, escala));

            foreach (var item in fontes)
            {
                var fonte = item.Value;

                item.Key.Font = new System.Drawing.Font(
                    fonte.FontFamily,
                    Math.Max(7f, fonte.Size * escala),
                    fonte.Style,
                    fonte.Unit
                );
            }

            tela.ClientSize = new System.Drawing.Size(
                (int)(largura * escala),
                (int)(altura * escala)
            );

            tela.StartPosition = FormStartPosition.CenterScreen;
            tela.ResumeLayout(true);
        }
    }

    internal static class Program
    {
        /// <summary>
        /// Ponto de entrada principal para o aplicativo.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new SplashScreenForm());
        }
    }
}
