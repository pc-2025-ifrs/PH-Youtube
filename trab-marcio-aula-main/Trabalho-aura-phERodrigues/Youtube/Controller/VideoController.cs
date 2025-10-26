using Youtube.Model;
using Youtube.Repository;

namespace Youtube.Controller
{
    public class VideoController
    {
        private readonly IVideoRepository _videoRepository;
        private readonly IAccountRepository _accountRepository;

        public VideoController(IVideoRepository videoRepository, IAccountRepository accountRepository)
        {
            _videoRepository = videoRepository;
            _accountRepository = accountRepository;
        }

        public Video CreateVideo(string title, string ownerId)
        {
            var owner = _accountRepository.GetById(ownerId);
            if (owner == null)
                throw new InvalidOperationException($"Account with ID {ownerId} not found");

            var video = new Video
            {
                Id = Guid.NewGuid(),
                Title = title,
                Owner = ownerId,
                Like = 0,
                Dislike = 0,
                Views = 0
            };

            _videoRepository.Add(video);
            return video;
        }

        public List<Video> GetAllVideos()
        {
            return _videoRepository.GetAll();
        }

        public List<Video> GetVideosByOwner(string ownerId)
        {
            return _videoRepository.GetByOwner(ownerId);
        }

        public Video? GetVideoById(Guid id)
        {
            return _videoRepository.GetById(id);
        }

        public void AddLike(Guid videoId)
        {
            var video = _videoRepository.GetById(videoId);
            if (video != null)
            {
                video.giveLIKE();
                _videoRepository.Update(video);
            }
        }

        public void AddDislike(Guid videoId)
        {
            var video = _videoRepository.GetById(videoId);
            if (video != null)
            {
                video.giveDISLIKE();
                _videoRepository.Update(video);
            }
        }

        public void AddView(Guid videoId)
        {
            var video = _videoRepository.GetById(videoId);
            if (video != null)
            {
                video.viewed();
                _videoRepository.Update(video);
            }
        }

        public void AddComment(Guid videoId, string writter, string text)
        {
            var video = _videoRepository.GetById(videoId);
            if (video != null)
            {
                video.AddComment(writter, text);
                _videoRepository.Update(video);
            }
        }
    }
}