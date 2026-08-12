using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MisicPlaylist_v1
{
    public partial class EditSongForm : Form
    {
        public EditSongForm()
        {
            InitializeComponent();
            richTextBox1.Text = Form1.path;
            richTextBox2.Text = Form1.title;
            richTextBox3.Text = Form1.artist;
            richTextBox4.Text = Form1.release;
            richTextBox5.Text = Form1.genre;
            richTextBox6.Text = Form1.lang;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            MusicManager.Manager.EditSong(Form1.title, richTextBox2, richTextBox1, richTextBox3, richTextBox4, richTextBox5, richTextBox6);
            MediaFile song;
            foreach (var item in MusicManager.Manager.viewBox.Items)
            {
                if(((MediaFile)item).FileName == richTextBox2.Text )
                {
                    song = (MediaFile)item;
                    Form1.form.refresh(song);
                    break;
                }
            }
      
            this.Close();
        }
    }
}
