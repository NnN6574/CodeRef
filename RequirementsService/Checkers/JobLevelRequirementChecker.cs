using Cysharp.Threading.Tasks;
using Zenject;

namespace Client.Data
{
    public class JobLevelRequirementChecker : RequirementChecker<JobLevelRequirement>
    {
        [Inject] private PlayerDataContainer _playerDataContainer;
        protected override async UniTask<bool> Process(JobLevelRequirement requirement)
        {
            var jobProgress = _playerDataContainer.GetJobProgress(requirement.JobId);
            if (jobProgress == null) { return false; }

            return jobProgress.Level >= requirement.JobLevel;
        }
    }
}