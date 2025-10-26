namespace Youtube.Model
{
    public record class Video
    {
        public int Like { get; set; } = 0;
        public int Dislike { get; set; } = 0;
        public int Views { get; set; } = 0;
        public required string Title { get; set; }
        public required Guid Id { get; set; }
        public required string Owner { get; set; }
        public List<Comment> Comments { get; set; } = new List<Comment>();

        public void giveLIKE()
        {
            Like++;
        }
        
        public void giveDISLIKE()
        {
            Dislike++;
        }

        public void viewed()
        {
            Views++;
        }

        public void AddComment(string writter, string text)
        {
            this.Comments.Add(new Comment
            {
                Id = Guid.NewGuid().ToString(),
                Writter = writter,
                Text = text
            });
        }
    }
}