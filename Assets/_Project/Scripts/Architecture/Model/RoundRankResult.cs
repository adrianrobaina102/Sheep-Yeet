namespace SheepYeet.Architecture.Model
{
    public readonly struct RoundRankResult
    {
        public string Rank { get; }
        public string Title { get; }
        public string IronicComment { get; }

        public RoundRankResult(string rank, string title, string ironicComment)
        {
            Rank = rank ?? string.Empty;
            Title = title ?? string.Empty;
            IronicComment = ironicComment ?? string.Empty;
        }
    }
}
