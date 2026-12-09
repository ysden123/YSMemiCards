namespace YSMemiCardsApp.Data
{
    public record Card
    {
        public Int64 Id { get; set; }
        public string Word { get; set; } = string.Empty;

        public string Translations { get; set; } = string.Empty;

        public DateTime? CreatedAt { get; init; }

        public DateTime? LastTimeUsed { get; set; }

        public DifficultyLevel Level { get; set; } = DifficultyLevel.Hard;

        public virtual bool Equals(Card? other)
        {
            if (other is null) return false;
            if (ReferenceEquals(this, other)) return true;
            return Word == other.Word;
        }

        public override int GetHashCode()
        {
            return Word.GetHashCode();
        }
    }
}
