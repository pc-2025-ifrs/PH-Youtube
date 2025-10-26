using Youtube.Model;
using Youtube.Repository;

namespace Youtube.Controller
{
    public class CommentController
    {
        private readonly ICommentRepository _commentRepository;

        public CommentController(ICommentRepository commentRepository)
        {
            _commentRepository = commentRepository;
        }

        public Comment CreateComment(string text, string writter)
        {
            var comment = new Comment
            {
                Id = Guid.NewGuid().ToString(),
                Text = text,
                Writter = writter
            };

            _commentRepository.Add(comment);
            return comment;
        }

        public List<Comment> GetAllComments()
        {
            return _commentRepository.GetAll();
        }

        public Comment? GetCommentById(string id)
        {
            return _commentRepository.GetById(id);
        }
    }
}