namespace ExcelToUnity
{
    public static class LogUtil
    {
        public static void Info(object message)
        {
            UnityEngine.Debug.Log(message);
        }
        
        public static void Debug(object message)
        {
            UnityEngine.Debug.Log(message);
        }

        public static void Warn(object message)
        {
            UnityEngine.Debug.LogWarning(message);
        }
        
        public static void Error(object message)
        {
            UnityEngine.Debug.LogError(message);
        }
    }
}
