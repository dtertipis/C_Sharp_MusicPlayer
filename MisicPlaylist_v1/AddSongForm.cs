using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MisicPlaylist_v1
{
    public partial class AddSongForm : Form
    {
        public AddSongForm()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MusicManager.Manager.AddSong(richTextBox2, richTextBox1, richTextBox3, richTextBox4, richTextBox5, richTextBox6);
            this.Close();
        }
    }
}
