namespace LINQTut12.Shared
{
    public class Choice
    {
        public int Order { get; set; }
        public string? Description { get; set; }

        public override bool Equals(object? obj)
        {
            if(ReferenceEquals(null, obj)) return false;
            if(obj.GetType() != this.GetType()) return false;
            if(ReferenceEquals(this, obj)) return true;

            var other = (Choice)obj;

            return Order == other.Order && Description == other.Description;
        }

        public override int GetHashCode()
        {
            return HashCode.Combine(Order, Description);
        }
    }
}