using System;
using Cysharp.Threading.Tasks;

namespace Client.Data
{
    public abstract class RequirementChecker<T> : IRequirementChecker where T: IRequirement
    {
        public Type RequirementType => typeof(T);

        public async UniTask<bool> Check(IRequirement requirement)
        {
            if(requirement is T tRequirement)
            {
                return await Process(tRequirement);
            }

            return false;
        }

        protected abstract UniTask<bool> Process(T requirement);
    }
}