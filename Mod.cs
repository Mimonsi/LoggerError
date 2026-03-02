using Colossal.Logging;
using Game;
using Game.Modding;
using Game.SceneFlow;

namespace LoggerError
{
    public class Mod : IMod
    {
        public static ILog log = LogManager.GetLogger($"{nameof(LoggerError)}.{nameof(Mod)}").SetShowsErrorsInUI(false);

        public void OnLoad(UpdateSystem updateSystem)
        {
            log.Info(nameof(OnLoad));

            if (GameManager.instance.modManager.TryGetExecutableAsset(this, out var asset))
                log.Info($"Current mod asset at {asset.path}");
            
            for(int i = 0; i < 50000; i++)
            {
                log.Info($"Log line {i}");
            }
        }

        public void OnDispose()
        {
            log.Info(nameof(OnDispose));
        }
    }
}