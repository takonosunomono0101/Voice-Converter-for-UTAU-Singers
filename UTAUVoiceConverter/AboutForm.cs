using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Reflection;

namespace UTAUVoiceConverter
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
            this.Text = "バージョン情報";
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {
            lblVersion.Text = "Version " + Assembly.GetExecutingAssembly() .GetName() .Version;
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void AboutForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
