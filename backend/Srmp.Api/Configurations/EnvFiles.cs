using DotNetEnv;

namespace Srmp.Api.Configurations
{
    public static class EnvFiles
    {
        // searched upwards from the working folder; values already in the environment are never replaced
        public static void Load()
        {
            Env.TraversePath().NoClobber().Load();
            Env.TraversePath().NoClobber().Load(".env.development");
        }
    }
}
