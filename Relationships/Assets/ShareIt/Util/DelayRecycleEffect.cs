using UnityEngine;

namespace ShareIt.Util
{

    /// <summary>
    /// 特效延迟回收
    /// </summary>
    public class DelayRecycleEffect : MonoBehaviour
    {
        private float duration;
        private float time;

        private void Start()
        {
            duration = 0;
            time = 0;
            ParticleSystem[] particleSystems = GetComponentsInChildren<ParticleSystem>();
            if (particleSystems != null)
            {
                for (int i = 0; i < particleSystems.Length; i++)
                {
                    float pTime = particleSystems[i].main.duration + particleSystems[i].main.startDelay.constant;
                    if (duration < pTime)
                    {
                        duration = pTime;
                    }
                }
            }
        }

        private void Update()
        {
            if (time < duration)
            {
                time += Time.deltaTime;
            }
            else
            {
                Recycle();
            }
        }

        public void Recycle()
        {
            time = 0;
            Instance.PoolManager.Push(gameObject);
        }
    }
}