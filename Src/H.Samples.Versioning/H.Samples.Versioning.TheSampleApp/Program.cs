using H.Necessaire;
using H.Necessaire.CLI;
using H.Necessaire.Operations.Versioning.Concrete;
using H.Necessaire.Runtime.CLI;

namespace H.Samples.Versioning.TheSampleApp
{
    internal class Program
    {
        static async Task Main(string[] args)
        {
            await
                new CliApp()
                .WithEverything()
                .With(deps => deps.Register<ImAVersionProvider>(() => new EmbeddedResourceVersionProvider(typeof(Program).Assembly)))
                .Run()
                ;
        }
    }
}
