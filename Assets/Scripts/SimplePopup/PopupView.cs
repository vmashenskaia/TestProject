using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace VM.SimplePopup
{
    public sealed class PopupView : MonoBehaviour
    {
        [SerializeField]
        private TMP_Text _titleLabel;
        [SerializeField]
        private TMP_Text _messageLabel;
        [SerializeField]
        private Button _backgroundCloseButton;
        [SerializeField]
        private Button _closeButton;
        [SerializeField]
        private ButtonInfo[] _buttons;

        public event Action<Action> OnAction;
        public event Action OnClose;

        private void OnEnable()
        {
            _backgroundCloseButton.onClick.AddListener(OnCloseClickHandler);
            _closeButton.onClick.AddListener(OnCloseClickHandler);
        }

        private void OnDisable()
        {
            _backgroundCloseButton.onClick.RemoveListener(OnCloseClickHandler);
            _closeButton.onClick.RemoveListener(OnCloseClickHandler);
        }
        
        public void ApplyData(PopupData data)
        {
            _titleLabel.text = data.Title;
            _messageLabel.text = data.Message;

            for (int i = 0; i < data.ActionCount; ++i)
            {
                string text = data.GetActionText(i);
                if (i >= _buttons.Length)
                {
                    Debug.LogError($"Failed to apply data to popup: Too much buttons ({data.ActionCount}/{_buttons.Length})");
                    break;
                }

                var info = _buttons[i];
                var callback = data.GetCallback(i);
                info.label.SetText(text);
                info.button.onClick.RemoveAllListeners();
                info.button.onClick.AddListener(() => OnAction?.Invoke(callback));
                info.button.gameObject.SetActive(true);
            }
            
            for (int i = data.ActionCount; i < _buttons.Length; ++i)
            {
                _buttons[i].button.gameObject.SetActive(false);
            }
        }
        
        private void OnCloseClickHandler()
        {
            OnClose?.Invoke();
        }

        [Serializable]
        private class ButtonInfo
        {
            public Button button;
            public TMP_Text label;
        }
    }
}