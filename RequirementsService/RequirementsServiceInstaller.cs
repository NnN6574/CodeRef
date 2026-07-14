using Client.Data;
using Zenject;

public class RequirementsServiceInstaller : Installer<RequirementsServiceInstaller>
{
    public override void InstallBindings()
    {
        Container.BindInterfacesAndSelfTo<CurrencyRequirementChecker>().AsSingle().NonLazy();
        Container.BindInterfacesAndSelfTo<JobLevelRequirementChecker>().AsSingle().NonLazy();

        Container.BindInterfacesAndSelfTo<RequirementsService>().AsSingle().NonLazy();
    }
}