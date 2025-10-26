using Youtube.Model;

namespace Youtube.Repository
{
    public class AccountRepository : IAccountRepository
    {
        private readonly Dictionary<string, Account> _accounts = new();
        private readonly object _lock = new object();

        public Account? GetById(string id)
        {
            lock (_lock)
            {
                return _accounts.GetValueOrDefault(id);
            }
        }

        public List<Account> GetAll()
        {
            lock (_lock)
            {
                return _accounts.Values.ToList();
            }
        }

        public void Add(Account account)
        {
            lock (_lock)
            {
                if (_accounts.ContainsKey(account.Id))
                    throw new InvalidOperationException($"Account with ID {account.Id} already exists");
                
                _accounts[account.Id] = account;
            }
        }

        public void Update(Account account)
        {
            lock (_lock)
            {
                if (!_accounts.ContainsKey(account.Id))
                    throw new InvalidOperationException($"Account with ID {account.Id} not found");
                
                _accounts[account.Id] = account;
            }
        }

        public void Delete(string id)
        {
            lock (_lock)
            {
                _accounts.Remove(id);
            }
        }
    }
}