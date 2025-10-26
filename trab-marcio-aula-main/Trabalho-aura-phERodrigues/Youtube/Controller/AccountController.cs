using Youtube.Model;
using Youtube.Repository;

namespace Youtube.Controller
{
    public class AccountController
    {
        private readonly IAccountRepository _accountRepository;

        public AccountController(IAccountRepository accountRepository)
        {
            _accountRepository = accountRepository;
        }

        public Account CreateAccount(string name, string description)
        {
            var account = new Account
            {
                Id = Guid.NewGuid().ToString(),
                Name = name,
                Description = description,
                Subscribers = 0,
                Inscricoes = 0
            };

            _accountRepository.Add(account);
            return account;
        }

        public List<Account> GetAllAccounts()
        {
            return _accountRepository.GetAll();
        }

        public Account? GetAccountById(string id)
        {
            return _accountRepository.GetById(id);
        }

        public void AddSubscriber(string accountId)
        {
            var account = _accountRepository.GetById(accountId);
            if (account != null)
            {
                account.giveSubscribers();
                _accountRepository.Update(account);
            }
        }

        public void AddInscricao(string accountId)
        {
            var account = _accountRepository.GetById(accountId);
            if (account != null)
            {
                account.giveInscricoes();
                _accountRepository.Update(account);
            }
        }
    }
}