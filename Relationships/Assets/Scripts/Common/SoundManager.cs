using Assets.Scripts.FamilyTree;
using GameFramework.Sound;
using GameEntry = ShareIt.GF.Entry;

namespace CasualFramework
{
    public static class SoundManager
    {
        public static void PlaySound(string soundName, object userData = null)
        {
            if(!GameManager.Instance.Save.Sound)
            {
                // 静音
                return;
            }
            GameEntry.Sound.PlaySound(AssetUtility.GetSoundAsset(soundName), "Sound", Constant.AssetPriority.SoundAsset, null, userData);
        }

        public static void PlaySound(string soundName, UnityEngine.Vector3 worldPos, float maxDistance, object userData = null)
        {
            if (!GameManager.Instance.Save.Sound)
            {
                // 静音
                return;
            }

            PlaySoundParams playSoundParams = PlaySoundParams.Create();
            playSoundParams.Priority = 0;
            playSoundParams.Loop = false;
            playSoundParams.VolumeInSoundGroup = 1;
            playSoundParams.SpatialBlend = 1;
            playSoundParams.MaxDistance = maxDistance;
            GameEntry.Sound.PlaySound(AssetUtility.GetSoundAsset(soundName), "Sound", Constant.AssetPriority.SoundAsset, playSoundParams, worldPos, userData);
        }
    }
}