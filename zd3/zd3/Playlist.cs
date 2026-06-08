using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace zd3
{
    public class Playlist
    {
        private List<Song> list;//список композиций
        private int currentIndex;//индекс текущей песни
        //конструктор
        public Playlist()
        {
            list = new List<Song>();
            currentIndex = 0;
        }
        public List<Song> GetSongs()
        {
            return list;
        }

        public int CurrentIndex
        {
            get { return currentIndex; }
        }
        // свойство для доступа
        public Song CurrentSong
        {
            get
            {
                if (list.Count > 0)
                    return list[currentIndex];
                throw new InvalidOperationException("Невозможно получить текущую аудиозапись для пустого плейлиста!");
            }
        }
        // Проверка на существование песни
        private bool SongExists(Song song)
        {
            return list.Any(s => s.Author == song.Author &&
                                 s.Title == song.Title &&
                                 s.Filename == song.Filename);
        }

        // Добавление аудиозаписи (перегрузка 1)
        public bool AddSong(Song song)
        {
            if (SongExists(song))
                return false;

            list.Add(song);
            return true;
        }

        // Добавление аудиозаписи (перегрузка 2)
        public bool AddSong(string author, string title, string filename)
        {
            var newSong = new Song(author, title, filename);
            if (SongExists(newSong))
                return false;

            list.Add(newSong);
            return true;
        }

        // Переход к следующей
        public bool NextSong()
        {
            if (list.Count == 0) return false;
            if (currentIndex + 1 < list.Count)
            {
                currentIndex++;
                return true;
            }
            return false;
        }

        // Переход к предыдущей
        public bool PreviousSong()
        {
            if (list.Count == 0) return false;
            if (currentIndex - 1 >= 0)
            {
                currentIndex--;
                return true;
            }
            return false;
        }

        // Переход по индексу записи
        public bool GoToIndex(int index)
        {
            if (list.Count == 0) return false;
            if (index >= 0 && index < list.Count)
            {
                currentIndex = index;
                return true;
            }
            return false;
        }

        // Переход к началу списка
        public void GoToStart()
        {
            if (list.Count > 0)
                currentIndex = 0;
        }

        // Удаление композиции по индексу
        public bool RemoveAt(int index)
        {
            if (index >= 0 && index < list.Count)
            {
                list.RemoveAt(index);
                if (list.Count == 0)
                {
                    currentIndex = 0;
                }
                else if (currentIndex >= list.Count)
                {
                    currentIndex = list.Count - 1;
                }
                return true;
            }
            return false;
        }

        // Удаление композиции по значению
        public bool RemoveSong(Song song)
        {
            for (int i = 0; i < list.Count; i++)
            {
                if (list[i].Author == song.Author && list[i].Title == song.Title && list[i].Filename == song.Filename)
                {
                    return RemoveAt(i);
                }
            }
            return false;
        }

        // Очистка плейлиста
        public void Clear()
        {
            list.Clear();
            currentIndex = 0;
        }

        public int Count
        {
            get { return list.Count; }
        }

        public bool IsEmpty
        {
            get { return list.Count == 0; }
        }
    }

}
