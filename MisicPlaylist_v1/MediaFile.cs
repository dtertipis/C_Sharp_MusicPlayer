using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MisicPlaylist_v1
{
    public class MediaFile
    {
        public string FileName {  get; set; }
        public string Path { get; set; }
        public string Artist { get; set; }
        public int Release { get; set; }
        public string Genre { get; set; }
        public string Lang { get; set; }
    }
}
