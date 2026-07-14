using Cysharp.Threading.Tasks;
using Zenject;

namespace Client.Data
{
    public class CurrencyRequirementChecker : RequirementChecker<CurrencyRequirement>
    {
        [Inject] private WalletDataContainer _walletDataContainer;
        protected override async UniTask<bool> Process(CurrencyRequirement requirement)
        {
            return _walletDataContainer.Exist(requirement.Amount);
        }
    }
}