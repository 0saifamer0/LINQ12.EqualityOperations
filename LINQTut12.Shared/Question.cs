using System.Diagnostics.CodeAnalysis;

namespace LINQTut12.Shared
{
    public class Question
    {
        public string? Title { get; set; }
        public List<Choice> Choices { get; set; } = new();
        public int CorrectAnswer { get; set; }

        public override bool Equals(object? obj)
        {
            if (ReferenceEquals(null, obj)) return false;
            if (obj.GetType() != this.GetType()) return false;
            if (ReferenceEquals(this, obj)) return true;

            var other = (Question)obj;

            return Title == other.Title &&
                   Choices.SequenceEqual(other.Choices) &&
                   CorrectAnswer == other.CorrectAnswer;
        }

        public override int GetHashCode()
        {
           return HashCode.Combine(Title, Choices, CorrectAnswer);
        }

        public override string ToString()
        {
            var choices = "";

            foreach (var item in Choices)
            {
                choices += $"\n\t{item.Order}) {item.Description}";
            }

            return $"{Title}" +
                   $"{choices}";
        }
    }
}