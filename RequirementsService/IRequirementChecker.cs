using System;
using Cysharp.Threading.Tasks;

namespace Client.Data
{
    public interface IRequirementChecker {
        public Type RequirementType { get; }
        public UniTask<bool> Check(IRequirement requirement);
    }
}