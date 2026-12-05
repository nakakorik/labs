using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{
    internal class Program
    {
        static void Main(string[] args)
        {

            Navigation navigator = new Navigation();

            navigator.SetStrategy(new CarTravelStrategy());

            Console.WriteLine(navigator.EvaulateTime(100.0));

            navigator.SetStrategy(new WalkTravelStrategy());
            Console.WriteLine(navigator.EvaulateTime(100.0));


            var spamFilter = new SpamFilterHandler();
            var profanityFilter = new ProfanityFilterHandler();
            var humanModerator = new HumanModeratorHandler();

            spamFilter.SetNext(profanityFilter).SetNext(humanModerator);

            // Тестовые комментарии
            var comments = new[]
            {
                new Comment("Bot123", "http://spam.ru "),
                new Comment("user", "мат фыавыаа"),
                new Comment("user2", "Спорное политическое высказывание", isControversial: true),
                new Comment("user", "text")
            };

            foreach (var comment in comments)
            {
                spamFilter.Handle(comment);
            }


            var playlist = new Playlist();
            playlist.AddSong(new Song("a", "rap"));
            playlist.AddSong(new Song("b", "pop"));
            playlist.AddSong(new Song("c", "rap"));
            playlist.AddSong(new Song("d", "rock"));
            playlist.AddSong(new Song("e", "rock"));

            ISongIterator rockIterator = playlist.CreateGenreIterator("rap");
            
            while (rockIterator.HasNext())
            {
                Console.WriteLine($"{rockIterator.Next()}");
            }


        }
    }
}
