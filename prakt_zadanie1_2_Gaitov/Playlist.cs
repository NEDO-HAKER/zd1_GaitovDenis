using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace prakt_zadanie1_2_Gaitov
{

    struct Song
    {
        public string Author;
        public string Title;
        public string File;
    }

    class Playlist
    {
        private List<Song> list_A = new List<Song>();
        private int currentIndex;

        public Playlist()
        {
            list_A = new List<Song>();
            currentIndex = 0;
        }


        public void AddSong(Song song) // Добавить в плейлист
        {
            list_A.Add(song);
        }

        public void AddSong(string a, string b, string c) // Добавить в плейлист
        {
            Song song;

            song.Author = a;
            song.Title = b;
            song.File = c;

            list_A.Add(song);
        }

        public Song RetSong() // Текущую песню
        {
            return list_A[currentIndex];
        }

        public void NextSong() // К следующей песне
        {
            if (list_A.Count != 0)
            {
                currentIndex++;

                if (currentIndex >= list_A.Count) currentIndex = 0;
            }
        }

        public void LastSong() // К предыдущей песне
        {
            if (list_A.Count != 0)
            {
                currentIndex--;

                if (currentIndex < 0) currentIndex = list_A.Count - 1;
            }
        }

        public void RemSong(int index) // Удалить песню по индексу
        { 
            if (index >=0 && index < list_A.Count)
            {
                list_A.RemoveAt(index);

                if (currentIndex >= list_A.Count) currentIndex = list_A.Count - 1;

                if (list_A.Count ==0) currentIndex = 0;
            }  
        }

        public void Clear() // Удалить все песни
        {
            list_A.Clear(); 
            currentIndex = 0; 
        }

        public int Count // Количество песен
        {
            get { return list_A.Count; }
        }

        public Song CurrentSong() // Текущая песня
        {
            if (list_A.Count > 0) return list_A[currentIndex];
            else throw new IndexOutOfRangeException("Невозможно получить аудиозапись для пустого плейлиста");
        }
    }
}
