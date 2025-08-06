using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace hellofont
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Hello_Click(object sender, EventArgs e)
        {
            string[] hellotxt = new string[32];
            hellotxt[0] = "Hello, World!";
            hellotxt[1] = "Merhaba Dunya";
            hellotxt[2] = "Hola, Mundo!";
            hellotxt[3] = "Bonjour le monde!";
            hellotxt[4] = "Hallo Welt!";
            hellotxt[5] = "Ciao, Mondo!";
            hellotxt[6] = "Привет, мир!";
            hellotxt[7] = "こんにちは世界！";
            hellotxt[8] = "안녕하세요 세계!";
            hellotxt[9] = "你好，世界！";
            hellotxt[10] = "Olá, Mundo!";
            hellotxt[11] = "שלום עולם!";
            hellotxt[12] = "नमस्ते दुनिया!";
            hellotxt[13] = "مرحبا بالعالم!";
            hellotxt[14] = "สวัสดีชาวโลก!";
            hellotxt[15] = "שלום עולם!";
            hellotxt[16] = "Γειά σου Κόσμε!";
            hellotxt[17] = "مرحبا بالعالم!";
            hellotxt[18] = "Здраво, Свете!";
            hellotxt[19] = "שלום עולם!";
            hellotxt[20] = "Salam dUnya";
            hellotxt[21] = "Halo Dunia!";
            hellotxt[22] = "Ahoj světe!";
            hellotxt[23] = "Hej världen!";
            hellotxt[24] = "Hallo Wereld!";
            hellotxt[25] = "сәлем әлем";
            hellotxt[26] = "გამარჯობა მსოფლიო";
            hellotxt[27] = "Haigh a dhomhain";
            hellotxt[28] = "Sveiki, pasaule!";
            hellotxt[29] = "салам дүйнө";
            hellotxt[30] = "mbote ntoto";
            hellotxt[31] = "Saluton, mondo!";
            Random hellornd = new Random();
            int hello = hellornd.Next(0, 32);
            MessageBox.Show(hellotxt[hello], "Hello Font", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }
}
