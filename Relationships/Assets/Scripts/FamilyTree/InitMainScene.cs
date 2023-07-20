using UnityEngine;
using UnityEngine.Rendering;

namespace Assets.Scripts.FamilyTree
{
    public class InitMainScene : MonoBehaviour
    {
        // Start is called before the first frame update
        void Start()
        {
            // ≥ı ºªØ”Œœ∑
            GameManager.Instance.StartGame();
            GameFramework.Utility.Json.ToJson(new object());
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        static void stopSplashScreen()
        {
            System.Threading.Tasks.Task.Run(AsyncSkip);
        }

        private static void AsyncSkip()
        {
            SplashScreen.Stop(SplashScreen.StopBehavior.StopImmediate);
        }
    }
}