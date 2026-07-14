using System;
using System.Collections.Generic;
using System.Linq; 
using Cysharp.Threading.Tasks;
using Zenject; 

namespace Client.Data
{
    public class RequirementsService
    {
        private readonly Dictionary<Type, IRequirementChecker> _checkers = new Dictionary<Type, IRequirementChecker>();

        [Inject]
        public RequirementsService(IEnumerable<IRequirementChecker> checkers)
        {
            checkers.ToList().ForEach(checker => _checkers.Add(checker.RequirementType, checker));
        }

        public async UniTask<bool> Check(IRequirement requirement)
        {
            return await _checkers[requirement.GetType()].Check(requirement);
        }

        public async UniTask<bool> Check(IEnumerable<IRequirement> requirements)
        {
            if (requirements.Count() == 0) { return true; }

            var tasks = requirements.Select(requirement => _checkers[requirement.GetType()].Check(requirement));
            var result = await UniTask.WhenAll(tasks);
            return result.All(res => res);
        }
    }
}