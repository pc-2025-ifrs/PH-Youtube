using Youtube.Model;

namespace Youtube.Repository
{
    public interface IVideoRepository
    {
        Video? GetById(Guid id);
        List<Video> GetAll();
        List<Video> GetByOwner(string ownerId);
        void Add(Video video);
        void Update(Video video);
        void Delete(Guid id);
    }
}