using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{

    public class Song
    {
        public string Title { get; }
        public string Genre { get; }

        public Song(string title, string genre)
        {
            Title = title;
            Genre = genre;
        }

        public override string ToString()
        {
            return $"{Title} [{Genre}]";
        }
    }

    public interface ISongIterator
    {
        bool HasNext();
        Song Next();
    }

    // Конкретный итератор с фильтрацией по жанру
    public class GenreSongIterator : ISongIterator
    {
        private readonly List<Song> songs;
        private readonly string targetGenre;
        private int position = 0;

        public GenreSongIterator(List<Song> songs, string targetGenre)
        {
            this.songs = songs;
            this.targetGenre = targetGenre;
        }

        public bool HasNext()
        {
            while (position < songs.Count)
            {
                if (songs[position].Genre.Equals(targetGenre))
                {
                    return true;
                }
                position++;
            }
            return false;
        }

        public Song Next()
        {
            if (!HasNext())
            {
                throw new InvalidOperationException("нет этого жанра");
            }
            return songs[position++];
        }
    }
    public class Playlist
    {
        private readonly List<Song> songs = new List<Song>();

        public void AddSong(Song song)
        {
            songs.Add(song);
        }

        public ISongIterator CreateGenreIterator(string genre)
        {
            return new GenreSongIterator(songs, genre);
        }
    }
    internal class SongIterator
    {
    }
}
