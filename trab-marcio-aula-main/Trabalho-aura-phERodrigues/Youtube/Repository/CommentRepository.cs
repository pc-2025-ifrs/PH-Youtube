using Youtube.Model;

namespace Youtube.Repository
{
    public class CommentRepository : ICommentRepository
    {
        private readonly Dictionary<string, Comment> _comments = new();
        private readonly object _lock = new object();

        public Comment? GetById(string id)
        {
            lock (_lock)
            {
                return _comments.GetValueOrDefault(id);
            }
        }

        public List<Comment> GetAll()
        {
            lock (_lock)
            {
                return _comments.Values.ToList();
            }
        }

        public void Add(Comment comment)
        {
            lock (_lock)
            {
                if (_comments.ContainsKey(comment.Id))
                    throw new InvalidOperationException($"Comment with ID {comment.Id} already exists");
                
                _comments[comment.Id] = comment;
            }
        }

        public void Update(Comment comment)
        {
            lock (_lock)
            {
                if (!_comments.ContainsKey(comment.Id))
                    throw new InvalidOperationException($"Comment with ID {comment.Id} not found");
                
                _comments[comment.Id] = comment;
            }
        }

        public void Delete(string id)
        {
            lock (_lock)
            {
                _comments.Remove(id);
            }
        }
    }
}