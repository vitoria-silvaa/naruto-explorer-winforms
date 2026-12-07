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
    public partial class ExplorerForm : Form
    {
        public ExplorerForm()
        {
            InitializeComponent();
            AjusteTela.Aplicar(this, 1942, 1102);
            axWindowsMediaPlayer1.PlayStateChange += TrilhaEstadoAlterado;
            VisibleChanged += (sender, e) => { if (!Visible) PararTrilha(); };
            FormClosing += (sender, e) => PararTrilha();
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            PararTrilha();
            groupBox4.Visible = false;
            groupBox1.Visible = false;
            groupBox2.Visible = false;
            groupBox6.Visible = false;
            listBox1.Items.Clear();
            pictureBox5.Image = null;
            pictureBox6.Image = null;
            textBox1.Clear();
            label5.Visible = false;

            groupBox1.Visible = true;
            groupBox5.Visible = true;
            button1.Visible = true;

                if (comboBox1.SelectedItem.ToString() == "Sasuke VS Itachi")
                {
                    pictureBox5.Image = Properties.Resources.savsita;
                    textBox1.Text = "Sasuke enfrenta Itachi para vingar seu clã. Após uma luta intensa, Itachi morre. Sasuke descobre que Itachi era, na verdade, um herói que sacrificou tudo para protegê-lo e a Vila.";
                }
                else if (comboBox1.SelectedItem.ToString() == "Invasão de Pain")
                {
                    pictureBox5.Image = Properties.Resources.naruvspain;
                    textBox1.Text = "O arco começa com a morte de Jiraiya, que descobre o segredo de Pain e deixa sua última mensagem para Naruto. Depois, Pain invade Konoha, destrói a vila e derrota vários ninjas. Naruto retorna no Modo Sábio, vence Pain e, lembrando os ensinamentos de Jiraiya.";
                }
                else if (comboBox1.SelectedItem.ToString() == "Kaguya Otsuki")
                {
                pictureBox5.Image = Properties.Resources.kaguy;
                textBox1.Text = "Após a derrota de Madara, Zetsu Negro o trai e o transforma em receptáculo para trazer de volta Kaguya Otsutsuki, a primeira portadora do chakra e “Mãe de Todo o Chakra”.";
                }
                else if (comboBox1.SelectedItem.ToString() == "Pais do Naruto")
                {
                pictureBox5.Image = Properties.Resources.paisdonaru;
                textBox1.Text = "Revela a história de Minato e Kushina, pais de Naruto, e o ataque da Raposa de Nove Caudas. Eles sacrificam-se para proteger a vila e selar Kurama dentro de Naruto, transmitindo a ele coragem e determinação.";
                }
                else if (comboBox1.SelectedItem.ToString() == "Quarta Grande Guerra Ninja")
                 {
                pictureBox5.Image = Properties.Resources.guerran1;
                textBox1.Text = "O início da guerra mostra a Aliança enfrentando o exército de Zetsus e vários ninjas revividos pelo Edo Tensei de Kabuto. Cada divisão entra em batalha, liderada por Gaara, Kakashi, Darui e Mifune, enquanto Naruto ainda treina afastado."; 
                 }
        }
        


        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void radioButton3_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = comboBox1.SelectedIndex;
            groupBox2.Visible = false;
            groupBox6.Visible = false;
            listBox1.Items.Clear();
            pictureBox1.Image = null;
            pictureBox2.Image = null;
            pictureBox3.Image = null;
            pictureBox4.Image = null;
            pictureBox6.Image = null;
            label5.Visible = false;

            groupBox4.Visible = true;
            listBox1.Visible = true;

            if (radioButton3.Checked && comboBox1.SelectedItem.ToString() == "Sasuke VS Itachi")
            {
                groupBox4.Text = "Coadjuvantes";
                listBox1.Items.Clear();
                listBox1.Items.Add("Karin Uzumaki");
                listBox1.Items.Add("Suigetsu Hozuki");
                listBox1.Items.Add("Jugo");
            }
            else if (radioButton3.Checked && comboBox1.SelectedItem.ToString() == "Invasão de Pain")
            {
                groupBox4.Text = "Coadjuvantes";
                listBox1.Items.Clear();
                listBox1.Items.Add("Hinata Hyuga");
                listBox1.Items.Add("Kakashi Hatake");
                listBox1.Items.Add("Konan");
            }
            else if (radioButton3.Checked && comboBox1.SelectedItem.ToString() == "Kaguya Otsuki")
            {
                groupBox4.Text = "Coadjuvantes";
                listBox1.Items.Clear();
                listBox1.Items.Add("Obito Uchiha");
                listBox1.Items.Add("Kakashi Hatake");
                listBox1.Items.Add("Sakura Haruno");

            }
            else if (radioButton3.Checked && comboBox1.SelectedItem.ToString() == "Pais do Naruto")
            {
                groupBox4.Text = "Coadjuvantes";
                listBox1.Items.Clear();
                listBox1.Items.Add("Sarutobi");
                listBox1.Items.Add("Iruka");
                listBox1.Items.Add("Kakashi Hatake");

            }
            else if (radioButton3.Checked && comboBox1.SelectedItem.ToString() == "Quarta Grande Guerra Ninja")
            {
                groupBox4.Text = "Coadjuvantes";
                listBox1.Items.Clear();
                listBox1.Items.Add("Shikamaru Nara");
                listBox1.Items.Add("Kankuro");
                listBox1.Items.Add("Yamato"); 

            }
        }

        private void Form5_Load(object sender, EventArgs e)
        {

        }

        private void radioButton4_CheckedChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem.ToString() == "Itachi Uchiha")
            {
                pictureBox6.Image = Properties.Resources.invocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Sasuke Uchiha")
            {
                pictureBox6.Image = Properties.Resources.sasusukeinvocao;
            }
            else if (listBox1.SelectedItem.ToString() == "Tobi" || listBox1.SelectedItem.ToString() == "Obito Uchiha")
            {
                pictureBox6.Image = Properties.Resources.tobiinvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Orochimaru")
            {
                pictureBox6.Image = Properties.Resources.orochiinvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Sarutobi")
            {
                pictureBox6.Image = Properties.Resources.hirureimacaco;
            }
            else if (listBox1.SelectedItem.ToString() == "Karin Uzumaki")
            {
                pictureBox6.Image = Properties.Resources.seminvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Suigetsu Hozuki")
            {
                pictureBox6.Image = Properties.Resources.seminvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Jugo")
            {
                pictureBox6.Image = Properties.Resources.seminvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Naruto Uzumaki")
            {
                pictureBox6.Image = Properties.Resources.narutoinvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Pain")
            {
                pictureBox6.Image = Properties.Resources.paininvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Konan")
            {
                pictureBox6.Image = Properties.Resources.seminvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Kakashi Hatake")
            {
                pictureBox6.Image = Properties.Resources.kakashiinvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Hinata Hyuga")
            {
                pictureBox6.Image = Properties.Resources.seminvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Jiraya")
            {
                pictureBox6.Image = Properties.Resources.jirayainvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Kaguya Otsuki")
            {
                pictureBox6.Image = Properties.Resources.kaguyainvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Uchiha Madara")
            {
                pictureBox6.Image = Properties.Resources.madarainvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Sakura Haruno")
            {
                pictureBox6.Image = Properties.Resources.sakurainvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Zetsu")
            {
                pictureBox6.Image = Properties.Resources.seminvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Minato Namikaze")
            {
                pictureBox6.Image = Properties.Resources.minatoinvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Kushina Uzumaki")
            {
                pictureBox6.Image = Properties.Resources.kuramaperfil;
            }
            else if (listBox1.SelectedItem.ToString() == "Kurama")
            {
                pictureBox6.Image = Properties.Resources.kuramainvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Iruka")
            {
                pictureBox6.Image = Properties.Resources.seminvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Shikamaru Nara")
            {
                pictureBox6.Image = Properties.Resources.seminvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Yamato")
            {
                pictureBox6.Image = Properties.Resources.seminvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Kabuto")
            {
                pictureBox6.Image = Properties.Resources.kabutoinvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Gaara")
            {
                pictureBox6.Image = Properties.Resources.gaarainvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Killer Bee")
            {
                pictureBox6.Image = Properties.Resources.killerbeeinvocacao;
            }
            else if (listBox1.SelectedItem.ToString() == "Kankuro")
            {
                pictureBox6.Image = Properties.Resources.kankuroinvocacao;
            }
        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = comboBox1.SelectedIndex;
            groupBox4.Visible = false;
            groupBox2.Visible = false;
            groupBox6.Visible = false;
            listBox1.Items.Clear();
            
            pictureBox6.Image = null;
            

            groupBox4.Visible = true;
            listBox1.Visible = true;

            if (radioButton1.Checked && comboBox1.SelectedItem.ToString() == "Sasuke VS Itachi")
            {
                groupBox4.Text = "Principais:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Sasuke Uchiha");
                listBox1.Items.Add("Itachi Uchiha");
                listBox1.Items.Add("Tobi");
            }
            else if (radioButton1.Checked && comboBox1.SelectedItem.ToString() == "Invasão de Pain")
            {
                groupBox4.Text = "Principais:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Naruto Uzumaki");
                listBox1.Items.Add("Pain");
                listBox1.Items.Add("Jiraya");
            }
            else if (radioButton1.Checked && comboBox1.SelectedItem.ToString() == "Kaguya Otsuki")
            {
                groupBox4.Text = "Principais:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Kaguya Otsuki");
                listBox1.Items.Add("Naruto Uzumaki");
                listBox1.Items.Add("Sasuke Uchiha");

            }
            else if (radioButton1.Checked && comboBox1.SelectedItem.ToString() == "Pais do Naruto")
            {
                groupBox4.Text = "Principais:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Minato Namikaze");
                listBox1.Items.Add("Kushina Uzumaki");
                listBox1.Items.Add("Naruto Uzumaki");

            }
            else if (radioButton1.Checked && comboBox1.SelectedItem.ToString() == "Quarta Grande Guerra Ninja")
            {
                groupBox4.Text = "Principais:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Naruto Uzumaki");
                listBox1.Items.Add("Killer Bee");
                listBox1.Items.Add("Gaara");

            }

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            comboBox1.SelectedIndex = comboBox1.SelectedIndex;
            groupBox2.Visible = false;
            groupBox6.Visible = false;
            listBox1.Items.Clear();
            pictureBox1.Image = null;
            pictureBox2.Image = null;
            pictureBox3.Image = null;
            pictureBox4.Image = null;
            pictureBox6.Image = null;
            label5.Visible = false;

            groupBox4.Visible = true;
            listBox1.Visible = true;

            if (radioButton2.Checked && comboBox1.SelectedItem.ToString() == "Sasuke VS Itachi")
            {
                groupBox4.Text = "Vilões:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Orochimaru");
                listBox1.Items.Add("Tobi");
                listBox1.Items.Add("Sarutobi");
            }
            else if (radioButton2.Checked && comboBox1.SelectedItem.ToString() == "Invasão de Pain")
            {
                groupBox4.Text = "Vilões:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Pain");
                listBox1.Items.Add("Konan");
                listBox1.Items.Add("Tobi");
            }
            else if (radioButton2.Checked && comboBox1.SelectedItem.ToString() == "Kaguya Otsuki")
            {
                groupBox4.Text = "Vilões:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Kaguya Otsuki");
                listBox1.Items.Add("Uchiha Madara");
                listBox1.Items.Add("Zetsu");

            }
            else if (radioButton2.Checked && comboBox1.SelectedItem.ToString() == "Pais do Naruto")
            {
                groupBox4.Text = "Vilões:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Obito Uchiha");
                listBox1.Items.Add("Kurama");
                listBox1.Items.Add("Zetsu");

            }
            else if (radioButton2.Checked && comboBox1.SelectedItem.ToString() == "Quarta Grande Guerra Ninja")
            {
                groupBox4.Text = "Vilões:";
                listBox1.Items.Clear();
                listBox1.Items.Add("Uchiha Madara");
                listBox1.Items.Add("Kabuto");
                listBox1.Items.Add("Zetsu");

            }
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            pictureBox1.Image = null;
            pictureBox2.Image = null;
            pictureBox3.Image = null;
            pictureBox4.Image = null;
            pictureBox6.Image = null;
            // ResetJutsusAoTrocarPersonagem
            checkBox1.Checked = false;
            checkBox2.Checked = false;
            checkBox3.Checked = false;
            checkBox4.Checked = false;

            if (listBox1.SelectedItem == null)
                return;

            groupBox2.Visible = true;
            groupBox6.Visible = true;
            label5.Visible = true;

            if (listBox1.SelectedItem.ToString() == "Itachi Uchiha")
            {
                pictureBox5.Image = Properties.Resources.itachiperfil;
                textBox1.Text = "Irmão mais velho de Sasuke, considerado traidor do clã Uchiha. Suas \r\nverdadeiras motivações são reveladas durante o combate, mostrando um lado mais \r\ncomplexo e sacrificial. Mestre do genjutsu e das técnicas do Sharingan. ";
            }
            else if (listBox1.SelectedItem.ToString() == "Sasuke Uchiha")
            {
                pictureBox5.Image = Properties.Resources.sasukeperfil;
                textBox1.Text = "Movido pelo desejo de vingança contra seu irmão Itachi, Sasuke enfrenta uma luta intensa para entender seu passado e seu papel no clã Uchiha. A batalha é decisiva para seu crescimento como ninja.";
            }
            else if (listBox1.SelectedItem.ToString() == "Karin Uzumaki")
            {
                pictureBox5.Image = Properties.Resources.karinperfil;
                textBox1.Text = "Aliada de Sasuke, possui habilidades de sensor e cura, auxiliando no combate e na recuperação do grupo de Sasuke. ";
            }
            else if (listBox1.SelectedItem.ToString() == "Tobi" || listBox1.SelectedItem.ToString() == "Obito")
            {
                pictureBox5.Image = Properties.Resources.tobiperfil;
                textBox1.Text = "Inicialmente apresentado como um membro desajeitado e brincalhão da Akatsuki, Tobi logo se revela como um dos maiores conspiradores do mundo ninja, manipulando eventos que levaram à Quarta Guerra Mundial Ninja. Por trás da máscara e da farsa, ele buscava o Plano Olho da Lua, visando controlar toda a humanidade através do Tsukuyomi Infinito.";
            }
            else if (listBox1.SelectedItem.ToString() == "Sarutobi")
            {
                pictureBox5.Image = Properties.Resources.hiruperfil;
                textBox1.Text = "O Deus Shinobi” pela sua maestria em todos os estilos de jutsu, Hiruzen liderou Konoha em tempos turbulentos. Apesar de sua fama como líder sábio e protetor, durante seu mandato permitiu que decisões políticas e do conselho, incluindo o massacre do Clã Uchiha, fossem executadas sem impedir as consequências trágicas.";
            }
            else if (listBox1.SelectedItem.ToString() == "Orochimaru")
            {
                pictureBox5.Image = Properties.Resources.orochimanga; 
                textBox1.Text = "Um dos lendários Sannin, Orochimaru é um gênio em jutsus proibidos e busca a imortalidade para aprender todas as técnicas do mundo ninja. Sua ambição o levou a trair Konoha e realizar experimentos humanos e abrigar crianças de guerra para fazer testes";
            }
            else if (listBox1.SelectedItem.ToString() == "Jugo")
            {
                pictureBox5.Image = Properties.Resources.jugoperfil;
                textBox1.Text = "Outro aliado de Sasuke, com poder relacionado à absorção de chakra natural. Sua instabilidade é contida pelo grupo. ";
            }
            else if (listBox1.SelectedItem.ToString() == "Suigetsu Hozuki")
            {
                pictureBox5.Image = Properties.Resources.suigeperfil;
                textBox1.Text = "Suigetsu é um espadachim talentoso e herdeiro do estilo Hōzuki, capaz de transformar seu corpo em água. Ele sonha em reunir todas as espadas lendárias dos Sete Espadachins da Névoa. Seu temperamento é sarcástico, mas também tem um lado divertido.";
            }
            else if (listBox1.SelectedItem.ToString() == "Naruto Uzumaki")
            {
                pictureBox5.Image = Properties.Resources.narutoperfil;
                textBox1.Text = "Órfão desde o nascimento e portador da Raposa de Nove Caudas \r\n(Kurama), Naruto é desprezado pela vila na infância, mas decide provar seu valor. \r\nDurante a invasão de Pain, retorna após treinar com os sapos no Monte Myōboku e \r\nse torna o herói da aldeia. ";
            }
            else if (listBox1.SelectedItem.ToString() == "Pain")
            {
                pictureBox5.Image = Properties.Resources.painperfil;
                textBox1.Text = "Antigo discípulo de Jiraiya, Nagato se torna Pain após a morte de seu amigo Yahiko. Controlando os Seis Caminhos de Pain com o Rinnegan, busca a paz mundial por meio do medo e da dor. Ataca Konoha para capturar Naruto e sua Bijuu.";
            }
            else if (listBox1.SelectedItem.ToString() == "Jiraya")
            {
                pictureBox5.Image = Properties.Resources.jirayaperfil;
                textBox1.Text = "Jiraiya foi um dos ninjas mais poderosos e influentes da história da Vila da Folha. Reconhecido como um dos lendários Três Sannin, ao lado de Tsunade e Orochimaru, foi morto por Pain um de seus ex-alunos numa missão de espionagem em Amegakure.";
            }
            else if (listBox1.SelectedItem.ToString() == "Konan")
            {
                pictureBox5.Image = Properties.Resources.konanperfil;
                textBox1.Text = "Parceira de Nagato e Yahiko, única mulher da Akatsuki, Konan domina \r\ntécnicas baseadas em papel. Foi discípula de Jiraiya e acredita na ideologia de \r\nNagato, embora mantenha sua sensibilidade. Atua como apoio durante a invasão.";
            }
            else if (listBox1.SelectedItem.ToString() == "Hinata Hyuga")
            {
                pictureBox5.Image = Properties.Resources.hinataperfil;
                textBox1.Text = "Ninja do clã Hyuga, tímida mas determinada. Intervém na luta entre Naruto \r\ne Pain, confessando seu amor e sendo ferida.";
            }
            else if (listBox1.SelectedItem.ToString() == "Kakashi Hatake")
            {
                pictureBox5.Image = Properties.Resources.kakashiperfil;
                textBox1.Text = "Ninja de elite, ex-membro da ANBU, mestre de Naruto. Enfrenta Pain em \r\num combate direto e quase morre. ";
            }
            else if (listBox1.SelectedItem.ToString() == "Kaguya Otsuki")
            {
                pictureBox5.Image = Properties.Resources.kaguyaperfil;
                textBox1.Text = "Ser ancestral que consumiu o fruto do chakra da Árvore Divina e se tornou \r\na primeira usuária de chakra no mundo. Mãe de Hagoromo e Hamura, deseja \r\nrecuperar todo o chakra do mundo. ";
            }
            else if (listBox1.SelectedItem.ToString() == "Uchiha Madara")
            {
                pictureBox5.Image = Properties.Resources.madaraperfil;
                textBox1.Text = "Madara Uchiha foi o líder lendário do Clã Uchiha e rival de Hashirama Senju. Fundador de Konoha, rompeu a aliança por acreditar que a verdadeira paz só viria com poder absoluto. Retornou na Quarta Guerra Ninja como portador do Rinnegan e do Plano Olho da Lua, tornando-se um dos maiores vilões da história.";
            }
            else if (listBox1.SelectedItem.ToString() == "Sakura Haruno")
            {
                pictureBox5.Image = Properties.Resources.sakuraperfil;
                textBox1.Text = "Sakura Haruno começou como integrante do Time 7 ao lado de Naruto e Sasuke, inicialmente sem grandes habilidades de combate. Com o treinamento de Tsunade, tornou-se uma das maiores médicas-ninja e adquiriu força física monstruosa, sendo fundamental em batalhas decisivas da Quarta Guerra Ninja.";
            }
            else if (listBox1.SelectedItem.ToString() == "Zetsu")
            {
                pictureBox5.Image = Properties.Resources.zetsuperfil;
                textBox1.Text = "Clones originados do DNA de Hashirama. Parte do plano de Kaguya e \r\nMadara, agem como espiões e soldados.";
            }
            else if (listBox1.SelectedItem.ToString() == "Minato Namikaze")
            {
                pictureBox5.Image = Properties.Resources.minatoperfil;
                textBox1.Text = "Quarto Hokage e pai de Naruto. Gênio em velocidade e estratégia, \r\nconhecido como o Relâmpago Amarelo da Folha. Morre ao selar metade da Kurama \r\nem Naruto para protegê-lo no dia de seu nascimento. Reaparece na Quarta Guerra \r\ncomo Edo Tensei.";
            }
            else if (listBox1.SelectedItem.ToString() == "Kushina Uzumaki")
            {
                pictureBox5.Image = Properties.Resources.kushinaperfil;
                textBox1.Text = "Mãe de Naruto e jinchuuriki da Kurama antes dele. Conhecida por seu \r\ntemperamento forte e amor incondicional. Sacrifica-se junto com Minato para \r\nproteger Naruto no dia do ataque da Raposa.";
            }
            else if (listBox1.SelectedItem.ToString() == "Kurama")
            {
                pictureBox5.Image = Properties.Resources.kuramaperfil;
                textBox1.Text = "Liberada por Obito durante o parto de Kushina. Ataca a vila e é selada em \r\nNaruto por Minato. Inicialmente é hostil e destrutiva, mas com o tempo se torna \r\naliada.";
            }
            else if (listBox1.SelectedItem.ToString() == "Iruka")
            {
                pictureBox5.Image = Properties.Resources.irukaperfil;
                textBox1.Text = "Professor da Academia Ninja e uma das primeiras figuras a tratar Naruto \r\ncom carinho. Torna-se um pilar emocional para ele durante a infância. ";
            }
            else if (listBox1.SelectedItem.ToString() == "Killer Bee")
            {
                pictureBox5.Image = Properties.Resources.killerperfil;
                textBox1.Text = "Jinchuuriki do Hachibi, atua como mentor de Naruto no controle do chakra \r\nda Biju. Participa da guerra ao lado de Naruto, combinando ataques e técnicas \r\núnicas. ";
            }
            else if (listBox1.SelectedItem.ToString() == "Shikamaru Nara")
            {
                pictureBox5.Image = Properties.Resources.shikamaruperfil;
                textBox1.Text = "Atua como estrategista na guerra, organizando táticas e planos em tempo \r\nreal. Mostra grande evolução como líder e sucessor de Asuma.";
            }
            else if (listBox1.SelectedItem.ToString() == "Kabuto")
            {
                pictureBox5.Image = Properties.Resources.kabutoperfil;
                textBox1.Text = "Responsável por reviver dezenas de ninjas lendários através do Edo \r\nTensei. Age por trás da guerra manipulando os peões de Madara e coletando DNA \r\npara aprimorar a técnica. ";
            }
            else if (listBox1.SelectedItem.ToString() == "Yamato")
            {
                pictureBox5.Image = Properties.Resources.yamatoperfil;
                textBox1.Text = "Na guerra, Yamato é capturado por Kabuto e usado como cobaia para fortalecer o exército de Zetsus Brancos com o poder do Mokuton. Por isso, ele não atua no campo de batalha ao lado da Aliança, ficando preso durante grande parte do conflito."; 
            }
            else if (listBox1.SelectedItem.ToString() == "Gaara")
            {
                pictureBox5.Image = Properties.Resources.gaaraperfil;
                textBox1.Text = "Gaara é o comandante da 4ª Divisão da Aliança Shinobi e também o general supremo das forças. Ele lidera com firmeza, inspira seus aliados com um discurso marcante sobre união e enfrenta antigos Kages revividos, incluindo seu pai, o Quarto Kazekage.";
            }
            else if (listBox1.SelectedItem.ToString() == "Kankuro")
            {
                pictureBox5.Image = Properties.Resources.kankuroperfil;
                textBox1.Text = "Luta na linha de frente da 2ª Divisão usando suas marionetes, apoiando a Aliança Shinobi em várias batalhas..";
            }

        }

        private void pictureBox5_Click(object sender, EventArgs e)
        {
            
        }

        private void radioButton6_CheckedChanged(object sender, EventArgs e)
        {
            
            if (listBox1.SelectedItem.ToString() == "Itachi Uchiha")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Sasuke Uchiha")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Tobi" || listBox1.SelectedItem.ToString() == "Obito Uchiha")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Orochimaru")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Sarutobi")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Tobi")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Karin Uzumaki")
            {
                pictureBox6.Image = Properties.Resources.semaldeia;
            }
            else if (listBox1.SelectedItem.ToString() == "Suigetsu Hozuki")
            {
                pictureBox6.Image = Properties.Resources.nevoa;
            }
            else if (listBox1.SelectedItem.ToString() == "Naruto Uzumaki")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Pain")
            {
                pictureBox6.Image = Properties.Resources.chuva;
            }
            else if (listBox1.SelectedItem.ToString() == "Konan")
            {
                pictureBox6.Image = Properties.Resources.chuva;
            }
            else if (listBox1.SelectedItem.ToString() == "Kakashi Hatake")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Hinata Hyuga")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Jiraya")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Uchiha Madara")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Sakura Haruno")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Zetsu")
            {
                pictureBox6.Image = Properties.Resources.semaldeia;
            }
            else if (listBox1.SelectedItem.ToString() == "Kaguya Otsuki")
            {
                pictureBox6.Image = Properties.Resources.semaldeia;
            }
            else if (listBox1.SelectedItem.ToString() == "Minato Namikaze")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Kushina Uzumaki")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Iruka")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Kurama")
            {
                pictureBox6.Image = Properties.Resources.kuramaALDEIA; 
            }
            else if (listBox1.SelectedItem.ToString() == "Iruka")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Gaara")
            {
                pictureBox6.Image = Properties.Resources.areia;
            }
            else if (listBox1.SelectedItem.ToString() == "Kankuro")
            {
                pictureBox6.Image = Properties.Resources.areia;
            }
            else if (listBox1.SelectedItem.ToString() == "Yamato")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Shikamaru Nara")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Kabuto")
            {
                pictureBox6.Image = Properties.Resources.folha;
            }
            else if (listBox1.SelectedItem.ToString() == "Killer Bee")
            {
                pictureBox6.Image = Properties.Resources.nuvem;
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            string personagem = listBox1.SelectedItem?.ToString(); 

            if (personagem == null)
            {
                pictureBox1.Image = null;
                return;
            }

            if (checkBox1.Checked)
            {
                if (personagem == "Itachi Uchiha")
                {
                    pictureBox1.Image = Properties.Resources.AMATERASU;
                }
                else if (personagem == "Jugo")
                {
                    pictureBox1.Image = Properties.Resources.jugoo;
                }
                else if (personagem == "Sasuke Uchiha")
                {
                    pictureBox1.Image = Properties.Resources.sasukeagutsuchi;
                }
                else if (personagem == "Tobi" || personagem == "Obito Uchiha")
                {
                    pictureBox1.Image = Properties.Resources.tobidezcaldas;
                }
                else if (personagem == "Orochimaru")
                {
                    pictureBox1.Image = Properties.Resources.orochicobra;
                }
                else if (personagem == "Sarutobi")
                {
                    pictureBox1.Image = Properties.Resources.hirugragao;
                }
                else if (personagem == "Karin Uzumaki")
                {
                    pictureBox1.Image = Properties.Resources.karinbite;
                }
                else if (personagem == "Suigetsu Hozuki")
                {
                    pictureBox1.Image = Properties.Resources.suigetsuagua;
                }
                else if (personagem == "Naruto Uzumaki")
                {
                    pictureBox1.Image = Properties.Resources.narutobushin;
                }
                else if (personagem == "Pain")
                {
                    pictureBox1.Image = Properties.Resources.painchibaku;
                }
                else if (personagem == "Jiraya")
                {
                    pictureBox1.Image = Properties.Resources.jiraiyamodosannin;
                }
                else if (personagem == "Hinata Hyuga")
                {
                    pictureBox1.Image = Properties.Resources.hinataoche;
                }
                else if (personagem == "Konan")
                {
                    pictureBox1.Image = Properties.Resources.konanangel;
                }
                else if (personagem == "Kakashi Hatake")
                {
                    pictureBox1.Image = Properties.Resources.kakashidoton;
                }
                else if (personagem == "Kaguya Otsuki")
                {
                    pictureBox1.Image = Properties.Resources.kaguyalalla;
                }
                else if (personagem == "Sakura Haruno")
                {
                    pictureBox1.Image = Properties.Resources.sakurabyakugou;
                }
                else if (personagem == "Uchiha Madara")
                {
                    pictureBox1.Image = Properties.Resources.madarakaton;
                }
                else if (personagem == "Zetsu")
                {
                    pictureBox1.Image = Properties.Resources.zetsuarama;
                }
                else if (personagem == "Minato Namikaze")
                {
                    pictureBox1.Image = Properties.Resources.minatofushin;
                }
                else if (personagem == "Kushina Uzumaki")
                {
                    pictureBox1.Image = Properties.Resources.kushina3;
                }
                else if (personagem == "Iruka")
                {
                    pictureBox1.Image = Properties.Resources.irukagrito;
                }
                else if (personagem == "Kurama")
                {
                    pictureBox1.Image = Properties.Resources.kuramaamarela;
                }
                else if (personagem == "Gaara")
                {
                    pictureBox1.Image = Properties.Resources.gaarachuva;
                }
                else if (personagem == "Kabuto")
                {
                    pictureBox1.Image = Properties.Resources.kabutoedotensei;
                }
                else if (personagem == "Kankuro")
                {
                    pictureBox1.Image = Properties.Resources.kankujrotecnegra;
                }
                else if (personagem == "Shikamaru Nara")
                {
                    pictureBox1.Image = Properties.Resources.shikainochikacho;
                }
                else if (personagem == "Yamato")
                {
                    pictureBox1.Image = Properties.Resources.yamatobarreira;
                }
                else if (personagem == "Killer Bee")
                {
                    pictureBox1.Image = Properties.Resources.killerbbiju;
                }
            }
            else
            {
                pictureBox1.Image = null;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            string personagem = listBox1.SelectedItem?.ToString();

            if (personagem == null)
            {
                pictureBox2.Image = null;
                return;
            }

            if (checkBox2.Checked)
            {
                if (personagem == "Itachi Uchiha")
                {
                    pictureBox2.Image = Properties.Resources.boladifogo;
                }
                else if (personagem == "Jugo")
                {
                    pictureBox2.Image = Properties.Resources.jugoselo;
                }
                else if (personagem == "Sasuke Uchiha")
                {
                    pictureBox2.Image = Properties.Resources.sasukeamaterasu;
                }
                else if (personagem == "Tobi" || personagem == "Obito Uchiha")
                {
                    pictureBox2.Image = Properties.Resources.tobiestempo;
                }
                else if (personagem == "Orochimaru")
                {
                    pictureBox2.Image = Properties.Resources.orochiedotensei;
                }
                else if (personagem == "Sarutobi")
                {
                    pictureBox2.Image = Properties.Resources.hirukaton;
                }
                else if (personagem == "Karin Uzumaki")
                {
                    pictureBox2.Image = Properties.Resources.karincorpoacorpo;
                }
                else if (personagem == "Suigetsu Hozuki")
                {
                    pictureBox2.Image = Properties.Resources.suigetsukatana;
                }
                else if (personagem == "Naruto Uzumaki")
                {
                    pictureBox2.Image = Properties.Resources.narutorasengan;
                }
                else if (personagem == "Pain")
                {
                    pictureBox2.Image = Properties.Resources.paindeva;
                }
                else if (personagem == "Jiraya")
                {
                    pictureBox2.Image = Properties.Resources.jiraiyayomi;
                }
                else if (personagem == "Hinata Hyuga")
                {
                    pictureBox2.Image = Properties.Resources.hinatapunhosuave;
                }
                else if (personagem == "Konan")
                {
                    pictureBox2.Image = Properties.Resources.konanbushin;
                }
                else if (personagem == "Kakashi Hatake")
                {
                    pictureBox2.Image = Properties.Resources.kakashikamui;
                }
                else if (personagem == "Kaguya Otsuki")
                {
                    pictureBox2.Image = Properties.Resources.kaguyabyakugan;
                }
                else if (personagem == "Sakura Haruno")
                {
                    pictureBox2.Image = Properties.Resources.sakuraforca;
                }
                else if (personagem == "Uchiha Madara")
                {
                    pictureBox2.Image = Properties.Resources.madaralimbo;
                }
                else if (personagem == "Zetsu")
                {
                    pictureBox2.Image = Properties.Resources.zetsucamuflagem;
                }
                else if (personagem == "Minato Namikaze")
                {
                    pictureBox2.Image = Properties.Resources.minatohashin;
                }
                else if (personagem == "Kushina Uzumaki")
                {
                    pictureBox2.Image = Properties.Resources.kushinadamantinas;
                }
                else if (personagem == "Iruka")
                {
                    pictureBox2.Image = Properties.Resources.irukakids;
                }
                else if (personagem == "Kurama")
                {
                    pictureBox2.Image = Properties.Resources.kuramabijudama;
                }
                else if (personagem == "Gaara")
                {
                    pictureBox2.Image = Properties.Resources.gaaraescudo;
                }
                else if (personagem == "Kabuto")
                {
                    pictureBox2.Image = Properties.Resources.kabutomed;
                }
                else if (personagem == "Kankuro")
                {
                    pictureBox2.Image = Properties.Resources.kankuroabracodmorte;
                }
                else if (personagem == "Shikamaru Nara")
                {
                    pictureBox2.Image = Properties.Resources.shikamaru1;
                }
                else if (personagem == "Yamato")
                {
                    pictureBox2.Image = Properties.Resources.yamatoconstruir;
                }
                else if (personagem == "Killer Bee")
                {
                    pictureBox2.Image = Properties.Resources.killerbmanto;
                }
            }
            else
            {
                pictureBox2.Image = null;
            }
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            string personagem = listBox1.SelectedItem?.ToString();

            if (personagem == null)
            {
                pictureBox3.Image = null;
                return;
            }

            if (checkBox3.Checked)
            {
                if (personagem == "Itachi Uchiha")
                {
                    pictureBox3.Image = Properties.Resources.genjustu;
                }
                else if (personagem == "Jugo")
                {
                    pictureBox3.Image = Properties.Resources.jugotrasn;
                }
                else if (personagem == "Sasuke Uchiha")
                {
                    pictureBox3.Image = Properties.Resources.sasukechidori;
                }
                else if (personagem == "Tobi" || personagem == "Obito Uchiha")
                {
                    pictureBox3.Image = Properties.Resources.tobikamui;
                }
                else if (personagem == "Orochimaru")
                {
                    pictureBox3.Image = Properties.Resources.orochiregeneracao;
                }
                else if (personagem == "Sarutobi")
                {
                    pictureBox3.Image = Properties.Resources.hiruseila;
                }
                else if (personagem == "Karin Uzumaki")
                {
                    pictureBox3.Image = Properties.Resources.karinforca;
                }
                else if (personagem == "Suigetsu Hozuki")
                {
                    pictureBox3.Image = Properties.Resources.suigetsutec;
                }
                else if (personagem == "Naruto Uzumaki")
                {
                    pictureBox3.Image = Properties.Resources.narutorasenshuriken;
                }
                else if (personagem == "Pain")
                {
                    pictureBox3.Image = Properties.Resources.painpreta;
                }
                else if (personagem == "Jiraya")
                {
                    pictureBox3.Image = Properties.Resources.jirayakaton;
                }
                else if (personagem == "Hinata Hyuga")
                {
                    pictureBox3.Image = Properties.Resources.hinataragao;
                }
                else if (personagem == "Konan")
                {
                    pictureBox3.Image = Properties.Resources.konanmilpapel;
                }
                else if (personagem == "Kakashi Hatake")
                {
                    pictureBox3.Image = Properties.Resources.kakashiraikiri;
                }
                else if (personagem == "Kaguya Otsuki")
                {
                    pictureBox3.Image = Properties.Resources.kaguyaotsuki;
                }
                else if (personagem == "Sakura Haruno")
                {
                    pictureBox3.Image = Properties.Resources.sakuraforce;
                }
                else if (personagem == "Uchiha Madara")
                {
                    pictureBox3.Image = Properties.Resources.madarasusano;
                }
                else if (personagem == "Zetsu")
                {
                    pictureBox3.Image = Properties.Resources.zetsurepartindo;
                }
                else if (personagem == "Minato Namikaze")
                {
                    pictureBox3.Image = Properties.Resources.minatohirashin;
                }
                else if (personagem == "Kushina Uzumaki")
                {
                    pictureBox3.Image = Properties.Resources.kushinapower;
                }
                else if (personagem == "Iruka")
                {
                    pictureBox3.Image = Properties.Resources.irukasorrindo;
                }
                else if (personagem == "Kurama")
                {
                    pictureBox3.Image = Properties.Resources.kuramachakra;
                }
                else if (personagem == "Gaara")
                {
                    pictureBox3.Image = Properties.Resources.gaaralevant;
                }
                else if (personagem == "Kabuto")
                {
                    pictureBox3.Image = Properties.Resources.kabutocobra;
                }
                else if (personagem == "Kankuro")
                {
                    pictureBox3.Image = Properties.Resources.kankurocostal;
                }
                else if (personagem == "Shikamaru Nara")
                {
                    pictureBox3.Image = Properties.Resources.shikamarusombra;
                }
                else if (personagem == "Yamato")
                {
                    pictureBox3.Image = Properties.Resources.yamatomao;
                }
                else if (personagem == "Killer Bee")
                {
                    pictureBox3.Image = Properties.Resources.killerbtaijutso;
                }
            }
            else
            {
                pictureBox3.Image = null;
            }
        }

        private void checkBox4_CheckedChanged(object sender, EventArgs e)
        {
            string personagem = listBox1.SelectedItem?.ToString();

            if (personagem == null)
            {
                pictureBox4.Image = null;
                return;
            }

            if (checkBox4.Checked)
            {
                if (personagem == "Itachi Uchiha")
                {
                    pictureBox4.Image = Properties.Resources.susanoo;
                }
                else if (personagem == "Jugo")
                {
                    pictureBox4.Image = Properties.Resources.jugotree;
                }
                else if (personagem == "Sasuke Uchiha")
                {
                    pictureBox4.Image = Properties.Resources.sasukesusanoo;
                }
                else if (personagem == "Tobi" || personagem == "Obito Uchiha")
                {
                    pictureBox4.Image = Properties.Resources.tobizetsu;
                }
                else if (personagem == "Orochimaru")
                {
                    pictureBox4.Image = Properties.Resources.orochiselo;
                }
                else if (personagem == "Sarutobi")
                {
                    pictureBox4.Image = Properties.Resources.sarulama;
                }
                else if (personagem == "Karin Uzumaki")
                {
                    pictureBox4.Image = Properties.Resources.karinsensor;
                }
                else if (personagem == "Suigetsu Hozuki")
                {
                    pictureBox4.Image = Properties.Resources.suigetsutectwo;
                }
                else if (personagem == "Naruto Uzumaki")
                {
                    pictureBox4.Image = Properties.Resources.narutosennin;
                }
                else if (personagem == "Pain")
                {
                    pictureBox4.Image = Properties.Resources.painshinra;
                }
                else if (personagem == "Jiraya")
                {
                    pictureBox4.Image = Properties.Resources.jirayasapos;
                }
                else if (personagem == "Hinata Hyuga")
                {
                    pictureBox4.Image = Properties.Resources.hinatatrigamas;
                }
                else if (personagem == "Konan")
                {
                    pictureBox4.Image = Properties.Resources.konanshikigami;
                }
                else if (personagem == "Kakashi Hatake")
                {
                    pictureBox4.Image = Properties.Resources.kakashisuiton;
                }
                else if (personagem == "Kaguya Otsuki")
                {
                    pictureBox4.Image = Properties.Resources.kaguyatatata;
                }
                else if (personagem == "Sakura Haruno")
                {
                    pictureBox4.Image = Properties.Resources.sakuramed;
                }
                else if (personagem == "Uchiha Madara")
                {
                    pictureBox4.Image = Properties.Resources.madarasukuyomi;
                }
                else if (personagem == "Zetsu")
                {
                    pictureBox4.Image = Properties.Resources.zetsutatata;
                }
                else if (personagem == "Minato Namikaze")
                {
                    pictureBox4.Image = Properties.Resources.minatoluz;
                }
                else if (personagem == "Kushina Uzumaki")
                {
                    pictureBox4.Image = Properties.Resources.kushinaselamaneto;
                }
                else if (personagem == "Iruka")
                {
                    pictureBox4.Image = Properties.Resources.ikuratdtela;
                }
                else if (personagem == "Kurama")
                {
                    pictureBox4.Image = Properties.Resources.kuramagrito;
                }
                else if (personagem == "Gaara")
                {
                    pictureBox4.Image = Properties.Resources.gaaraseila;
                }
                else if (personagem == "Kabuto")
                {
                    pictureBox4.Image = Properties.Resources.kabutosupremo;
                }
                else if (personagem == "Kankuro")
                {
                    pictureBox4.Image = Properties.Resources.kankuromarione;
                }
                else if (personagem == "Shikamaru Nara")
                {
                    pictureBox4.Image = Properties.Resources.shikamaruexpan;
                }
                else if (personagem == "Yamato")
                {
                    pictureBox4.Image = Properties.Resources.yamatoselo;
                }
                else if (personagem == "Killer Bee")
                {
                    pictureBox4.Image = Properties.Resources.killersamehada;
                }

            }
            else
            {
                pictureBox4.Image = null;
            }
        }

        private void radioButton5_CheckedChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem.ToString() == "Itachi Uchiha")
            {
                pictureBox6.Image = Properties.Resources.manga;
            }
            else if (listBox1.SelectedItem.ToString() == "Sasuke Uchiha")
            {
                pictureBox6.Image = Properties.Resources.sasusukemanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Tobi" || listBox1.SelectedItem.ToString() == "Obito Uchiha")
            {
                pictureBox6.Image = Properties.Resources.tobimanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Orochimaru")
            {
                pictureBox6.Image = Properties.Resources.orochimanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Sarutobi")
            {
                pictureBox6.Image = Properties.Resources.hirumanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Karin Uzumaki")
            {
                pictureBox6.Image = Properties.Resources.karinmanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Suigetsu Hozuki")
            {
                pictureBox6.Image = Properties.Resources.suigetsumanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Jugo")
            {
                pictureBox6.Image = Properties.Resources.jugomanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Naruto Uzumaki")
            {
                pictureBox6.Image = Properties.Resources.narutomanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Pain")
            {
                pictureBox6.Image = Properties.Resources.painmanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Jiraya")
            {
                pictureBox6.Image = Properties.Resources.jirayamanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Hinata Hyuga")
            {
                pictureBox6.Image = Properties.Resources.hinatamanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Konan")
            {
                pictureBox6.Image = Properties.Resources.konanmanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Kakashi Hatake")
            {
                pictureBox6.Image = Properties.Resources.kakashimanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Kaguya Otsuki")
            {
                pictureBox6.Image = Properties.Resources.kaguyamanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Zetsu")
            {
                pictureBox6.Image = Properties.Resources.zetsumanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Sakura Haruno")
            {
                pictureBox6.Image = Properties.Resources.sakuramanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Uchiha Madara")
            {
                pictureBox6.Image = Properties.Resources.madaramanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Minato Namikaze")
            {
                pictureBox6.Image = Properties.Resources.minatomanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Kushina Uzumaki")
            {
                pictureBox6.Image = Properties.Resources.kushinamanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Iruka")
            {
                pictureBox6.Image = Properties.Resources.irukamanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Kurama")
            {
                pictureBox6.Image = Properties.Resources.kuramamanga; 
            }
            else if (listBox1.SelectedItem.ToString() == "Gaara")
            {
                pictureBox6.Image = Properties.Resources.gaaramanga; 
            }
            else if (listBox1.SelectedItem.ToString() == "Shikamaru Nara")
            {
                pictureBox6.Image = Properties.Resources.shikamarumanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Kabuto")
            {
                pictureBox6.Image = Properties.Resources.kabutomanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Yamato")
            {
                pictureBox6.Image = Properties.Resources.yamatomanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Killer Bee")
            {
                pictureBox6.Image = Properties.Resources.killerbeemanga;
            }
            else if (listBox1.SelectedItem.ToString() == "Kankuro")
            {
                pictureBox6.Image = Properties.Resources.kankuromanga;
            }
        }

        private bool trilhaAtiva;

        private void PararTrilha()
        {
            if (!trilhaAtiva)
                return;

            trilhaAtiva = false;
            axWindowsMediaPlayer1.Ctlcontrols.stop();
            button1.Text = "Reproduzir música";
        }

        private void TrilhaEstadoAlterado(object sender, AxWMPLib._WMPOCXEvents_PlayStateChangeEvent e)
        {
            if (e.newState == 3)
            {
                trilhaAtiva = true;
                button1.Text = "Parar música";
            }
            else if (e.newState == 8 || e.newState == 1)
            {
                trilhaAtiva = false;
                button1.Text = "Reproduzir música";
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (trilhaAtiva)
            {
                PararTrilha();
                return;
            }

            string arquivo = null;
            switch (comboBox1.SelectedItem as string)
            {
                case "Invasão de Pain": arquivo = "invadpain.mp3"; break;
                case "Kaguya Otsuki": arquivo = "kaguyatheme.mp3"; break;
                case "Pais do Naruto": arquivo = "paidonaruto.mp3"; break;
                case "Sasuke VS Itachi": arquivo = "savsitachi.mp3"; break;
                case "Quarta Grande Guerra Ninja": arquivo = "quartagrrninja.mp3"; break;
            }
            if (arquivo == null) return;

            string caminho = System.IO.Path.Combine(Application.StartupPath, "musicas", arquivo);
            if (!System.IO.File.Exists(caminho))
            {
                MessageBox.Show("Arquivo de música não encontrado.", "Naruto Explorer");
                return;
            }
            axWindowsMediaPlayer1.URL = caminho;
            trilhaAtiva = true;
            button1.Text = "Parar música";
            axWindowsMediaPlayer1.Ctlcontrols.play();
        }
        
        private void button4_Click(object sender, EventArgs e)
        {
            PararTrilha();
            EndingForm form = new EndingForm();
            form.Show();

            this.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            PararTrilha();
            IntroForm form = new IntroForm();
            form.Show();

            this.Visible = false;
        }
    }
}
