using CasualFramework;
using Singleton;
using UnityEngine;
using UnityEngine.UI;

namespace Assets.Scripts.FamilyTree.UIForms
{
    public class SetupForm : UGuiForm
    {
        /// <summary>
        /// 
        /// </summary>
        [SerializeField] private Toggle _vibrate;

        /// <summary>
        /// 
        /// </summary>
        [SerializeField] private Toggle _sound;

        private void Start()
        {
            var save = SaveMgr<SaveFile>.Instance.Get();
            _vibrate.isOn = save.Vibrate;
            _sound.isOn = save.Sound;
        }

        public void OnCloseBtnClicked()
        {
            UIManager.CloseUIForm(this);
            SoundManager.PlaySound("9");
        }

        public void OnOKBtnClicked()
        {
            var save = SaveMgr<SaveFile>.Instance.Get();
            save.Vibrate = _vibrate.isOn;
            save.Sound = _sound.isOn;
            UIManager.CloseUIForm(this);
            SoundManager.PlaySound("9");
        }
    }
}