using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace MisicPlaylist_v1
{
    internal class MusicManager
    {
        public String connectionString = "Data source=Music.db;Version=3";
        public SQLiteConnection connection;
        public static MusicManager Manager;
        public readonly ListBox viewBox;

        public MusicManager(ListBox vb)
        {
            Manager = this;
            connection = new SQLiteConnection(connectionString);
            connection.Open();
            String createTableSQL = "Create table if not exists Music (" +
                "Title Text primary key," +
                "Path Text," +
                "Artist Text," +
                "ReleaseYear integer," +
                "Genre Text," +
                "Language Text )";
            SQLiteCommand command = new SQLiteCommand(createTableSQL, connection);
            command.ExecuteNonQuery();
            connection.Close();
            this.viewBox = vb;
            
            loadSongs();
        }

        public void AddSong(RichTextBox titleTxt, RichTextBox pathTxt, RichTextBox artistTxt, RichTextBox releaseTxt, RichTextBox genreTxt, RichTextBox langTxt)
        {
            connection.Open();
            string insertSQL = "Insert into Music(Title," +
                "Path,Artist,ReleaseYear,Genre,Language) values(" +
                "@title,@path,@artist,@releaseyear,@genre,@language)";
            SQLiteCommand command = new SQLiteCommand(insertSQL, connection);
            command.Parameters.AddWithValue("title", titleTxt.Text);
            command.Parameters.AddWithValue("path", pathTxt.Text);
            command.Parameters.AddWithValue("artist", artistTxt.Text);
            command.Parameters.AddWithValue("releaseyear", int.Parse(releaseTxt.Text));
            command.Parameters.AddWithValue("genre", genreTxt.Text);
            command.Parameters.AddWithValue("language", langTxt.Text);
            command.ExecuteNonQuery();
            connection.Close();

            loadSongs();
        }
        public void EditSong(String oldTitle, RichTextBox titleTxt, RichTextBox pathTxt, RichTextBox artistTxt, RichTextBox releaseTxt, RichTextBox genreTxt, RichTextBox langTxt)
        {
            connection.Open();

            string editSQL = "Update Music set Title=@title,Path=@path,Artist=@artist,ReleaseYear=@releaseyear,Genre=@genre,Language=@lang where Title=@oldTitle";
            SQLiteCommand command = new SQLiteCommand(editSQL, connection);
            command.Parameters.AddWithValue("oldTitle", oldTitle);
            command.Parameters.AddWithValue("title", titleTxt.Text);
            command.Parameters.AddWithValue("path", pathTxt.Text);
            command.Parameters.AddWithValue("artist", artistTxt.Text);
            command.Parameters.AddWithValue("releaseyear", int.Parse(releaseTxt.Text));
            command.Parameters.AddWithValue("genre", genreTxt.Text);
            command.Parameters.AddWithValue("lang", langTxt.Text);
            command.ExecuteNonQuery();
            connection.Close();

            loadSongs();
        }

        private void loadSongs()
        {
            viewBox.Items.Clear();
            connection.Open();
            string selectSQL = "Select * from Music";
            SQLiteCommand command = new SQLiteCommand(selectSQL, connection);
            SQLiteDataReader reader = command.ExecuteReader();
            while (reader.Read())
            {
                MediaFile mediaFile = new MediaFile();
                mediaFile.FileName = reader.GetString(0);
                mediaFile.Path = reader.GetString(1);
                mediaFile.Artist = reader.GetString(2);
                mediaFile.Release = reader.GetInt16(3);
                mediaFile.Genre = reader.GetString(4);
                mediaFile.Lang = reader.GetString(5);
                viewBox.Items.Add(mediaFile);
            }
            connection.Close();
        }

        public void deleteSong(MediaFile song)
        {
            if (song != null)
            {

                connection.Open();
                string deleteSQL = "Delete from Music where Title=@title";
                SQLiteCommand command = new SQLiteCommand(deleteSQL, connection);
                command.Parameters.AddWithValue("title", song.FileName);
                command.ExecuteNonQuery();
                connection.Close();

                viewBox.Items.Remove(song);
            }
        }

    }
}
