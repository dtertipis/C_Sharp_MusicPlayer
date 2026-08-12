using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Odbc;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MisicPlaylist_v1
    
{
    
    public partial class Form1 : Form
    {
        MusicManager MM;
        public static String title;
        public static String path;
        public static String artist;
        public static String release;
        public static String genre;
        public static String lang;

        public static Form1 form;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            form = this;
            MM = new MusicManager(Songs);
            Songs.ValueMember = "Path";
            Songs.DisplayMember = "FileName";
        }

        private void openbtn_Click(object sender, EventArgs e)
        {
            AddSongForm newForm = new AddSongForm();
            newForm.Show();
        }

        private void ListFile_SelectedIndexChanged(object sender, EventArgs e)
        {
            
            refresh(Songs.SelectedItem as MediaFile);
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void richTextBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            richTextBox5.Text = "";
            richTextBox1.Text = "";
            richTextBox2.Text = "";
            richTextBox3.Text = "";
            richTextBox4.Text = "";
            axWindowsMediaPlayer1.URL = null; axWindowsMediaPlayer1.Ctlcontrols.pause();
            MM.deleteSong((MediaFile)Songs.SelectedItem);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            MediaFile file = Songs.SelectedItem as MediaFile;
            if (file != null)
            {
                title = file.FileName;
                path = file.Path;
                artist = file.Artist;
                release = file.Release.ToString();
                genre = file.Genre;
                lang = file.Lang;
                EditSongForm newForm = new EditSongForm();
                newForm.Show();
            }
        }

        public void refresh(MediaFile file)
        {
            if (file != null)
            {
                axWindowsMediaPlayer1.URL = file.Path;
                axWindowsMediaPlayer1.Ctlcontrols.play();
                richTextBox5.Text = file.FileName;
                richTextBox1.Text = file.Artist;
                richTextBox2.Text = file.Release.ToString();
                richTextBox3.Text = file.Genre;
                richTextBox4.Text = file.Lang;
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Random r = new Random();
            int s = r.Next(0, Songs.Items.Count);
            
            Songs.SelectedItem = Songs.Items[s];
            refresh(Songs.SelectedItem as MediaFile);
        }
    }
}
