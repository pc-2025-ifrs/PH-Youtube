using Youtube.Model;

namespace Youtube.Repository
{
    public interface ICommentRepository
    {
        Comment? GetById(string id);
        List<Comment> GetAll();
        void Add(Comment comment);
        void Update(Comment comment);
        void Delete(string id);
    }
}