using Youtube.Model;

namespace Youtube.Repository
{
    public interface IAccountRepository
    {
        Account? GetById(string id);
        List<Account> GetAll();
        void Add(Account account);
        void Update(Account account);
        void Delete(string id);
    }
}