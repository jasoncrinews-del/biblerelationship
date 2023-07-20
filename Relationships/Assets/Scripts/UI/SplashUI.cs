using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace CasualFramework
{
    public class SplashUI : MonoBehaviour
    {
        public static SplashUI Instance { get; private set; }

        //[SerializeField]private GameObject splash;
        //[SerializeField]private Image[] loading;

        private float animTime;
        private int animIndex;

        private void Awake()
        {
            Instance = this;
        }

        // private void Start()
        // {
        //     SetLoading();
        // }

        // private void Update()
        // {
        //     animTime += Time.deltaTime;
        //     if(animTime > 0.3f)
        //     {
        //         animTime = 0;
        //         if(++animIndex >= loading.Length)
        //         {
        //             animIndex = 0;
        //         }
        //         SetLoading();
        //     }
        // }

        // private void SetLoading()
        // {
        //     if(loading != null)
        //     {
        //         for (int i = 0; i < loading.Length; i++)
        //         {
        //             loading[i].enabled = i == animIndex;
        //         }
        //     }
        // }

        public void SetActive(bool active)
        {
            gameObject.SetActive(active);

            // if (active)
            // {
            //     animTime = 0;
            //     animIndex = 0;
            //     SetLoading();
            // }
        }
    }
}