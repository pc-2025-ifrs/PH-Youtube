using Youtube.Model;

namespace Youtube.Repository
{
    public class VideoRepository : IVideoRepository
    {
        private readonly Dictionary<Guid, Video> _videos = new();
        private readonly object _lock = new object();

        public Video? GetById(Guid id)
        {
            lock (_lock)
            {
                return _videos.GetValueOrDefault(id);
            }
        }

        public List<Video> GetAll()
        {
            lock (_lock)
            {
                return _videos.Values.ToList();
            }
        }

        public List<Video> GetByOwner(string ownerId)
        {
            lock (_lock)
            {
                return _videos.Values.Where(v => v.Owner == ownerId).ToList();
            }
        }

        public void Add(Video video)
        {
            lock (_lock)
            {
                if (_videos.ContainsKey(video.Id))
                    throw new InvalidOperationException($"Video with ID {video.Id} already exists");
                
                _videos[video.Id] = video;
            }
        }

        public void Update(Video video)
        {
            lock (_lock)
            {
                if (!_videos.ContainsKey(video.Id))
                    throw new InvalidOperationException($"Video with ID {video.Id} not found");
                
                _videos[video.Id] = video;
            }
        }

        public void Delete(Guid id)
        {
            lock (_lock)
            {
                _videos.Remove(id);
            }
        }
    }
}