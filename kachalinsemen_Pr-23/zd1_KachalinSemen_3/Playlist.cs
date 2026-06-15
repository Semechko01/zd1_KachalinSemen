using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
namespace zd1_KachalinSemen_3
{
    class Playlist
    {
        private List<Song> list;
        private int currentIndex;

        public int CurrentIndex { get { return currentIndex; } set { currentIndex = value; } }

        public Playlist()
        {
            list = new List<Song>();
            CurrentIndex = 0;
        }

        public Song CurrentSong()
        {
            if (list.Count > 0)
                return list[currentIndex];
            else
                throw new IndexOutOfRangeException(
                    "Невозможно получить текущую аудиозапись для пустого плейлиста!");
        }
        public void AddSong(string A, string T,string F)
        {
            Song NewSong = new Song
            {
                Author = A,
                Title = T,
                Filename = F
            };
            list.Add(NewSong);
        }
        public void AddSong(Song NewSong)
        {
            list.Add(NewSong);
        }
        public void DeleteSong(int Index)
        {
            list.RemoveAt(Index);
        }
        public void DeleteSong(Song Index)
        {
            list.Remove(Index);
        }
        public void DeleteSong(string Autor)
        {
            for(int i =0; i< list.Count;i++)
            {
                if(list[i].Author == Autor)
                {
                    list.RemoveAt(i);
                    break;
                }
            }
        }
        public void ClearPlaylist()
        {
            list.Clear();
        }
    }
}
