namespace AnimalMatchingGame.Core
{
    

    public class GameCell
    {
        public string Emoji { get; set; }
        public bool Matched { get; set; }
        public bool Selected { get; set; }
        public int Index { get; set; }

        public GameCell(string emoji, int index)
        {
            Emoji = emoji;
            Matched = false;
            Selected = false;
            Index = index;
        }

        public bool IsMatch(GameCell other)
        {
            if (other == null) return false;
            return Emoji == other.Emoji && Emoji != " "; // not matching empty cells. while game commences, empty cells accumulate
        }
    }
}
