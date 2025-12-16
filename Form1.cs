using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MaterialSkin;
using MaterialSkin.Controls;

namespace nuGetcalisma
{
    public partial class Form1 : MaterialForm
    {
        public Form1()
        {
            InitializeComponent();
            var skin= MaterialSkin.MaterialSkinManager.Instance;
            skin.AddFormToManage(this);
            skin.ColorScheme = new MaterialSkin.ColorScheme
                (
                MaterialSkin.Primary.Purple100
                );
            materialButton1.UseAccentColor = false;
            materialButton1.BackColor = Color.Pink;
            materialButton1.ForeColor = Color.Magenta;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void materialButton1_Click(object sender, EventArgs e)
        {

        }
    }
}
