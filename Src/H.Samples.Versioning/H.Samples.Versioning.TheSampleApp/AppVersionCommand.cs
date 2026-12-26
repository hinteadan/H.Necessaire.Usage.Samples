using H.Necessaire;
using H.Necessaire.CLI.Commands;
using H.Necessaire.Runtime;

namespace H.Samples.Versioning.TheSampleApp
{
    internal class AppVersionCommand : CommandBase
    {
        ImAVersionUseCase versionUseCase;
        public override void ReferDependencies(ImADependencyProvider dependencyProvider)
        {
            base.ReferDependencies(dependencyProvider);
            versionUseCase = dependencyProvider.Get<ImAVersionUseCase>();
        }

        public override async Task<OperationResult> Run()
        {
            Console.WriteLine();
            Console.WriteLine("App version:");
            Console.WriteLine(await versionUseCase.GetCurrentVersionAsString());
            Console.WriteLine();

            return true;
        }
    }
}
