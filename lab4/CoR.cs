using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace lab4
{


    
    public class Comment
    {
        public string Author { get; }
        public string Text { get; }
        public bool IsControversial { get; }

        public Comment(string author, string text, bool isControversial = false)
        {
            Author = author;
            Text = text;
            IsControversial = isControversial;
        }
    }


    public abstract class ModerationHandler
    {
        protected ModerationHandler NextHandler;

        public ModerationHandler SetNext(ModerationHandler nextHandler)
        {
            NextHandler = nextHandler;
            return nextHandler;
        }

        public abstract void Handle(Comment comment);
    }

    // Звено 1
    public class SpamFilterHandler : ModerationHandler
    {
        public override void Handle(Comment comment)
        {
            if (comment.Text.Contains("http://") )
            {
                Console.WriteLine($"{comment.Author} обнаружен спам.");
                return;
            }

            if (NextHandler != null)
            {
                NextHandler.Handle(comment);
            }
        }
    }

    // Звено 2
    public class ProfanityFilterHandler : ModerationHandler
    {
        public override void Handle(Comment comment)
        {
            if (comment.Text.Contains("мат"))
            {
                Console.WriteLine($"{comment.Author} нецензурная лексика.");
                return; 
            }

            if (NextHandler != null)
            {
                NextHandler.Handle(comment);
            }
        }
    }

    // Звено 3
    public class HumanModeratorHandler : ModerationHandler
    {
        public override void Handle(Comment comment)
        {
            if (comment.IsControversial)
            {
                Console.WriteLine($"{comment.Author} спорный контент");
            }
        }

    }
        internal class CoR
    {
    }
}
