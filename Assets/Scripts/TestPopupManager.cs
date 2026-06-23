using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using VM.SimplePopup;
using Zenject;

namespace VM
{
    public sealed class TestPopupManager : MonoBehaviour
    {
        [Inject]
        private readonly PopupPresenter _popupPresenter;

        [SerializeField]
        private TMP_Text _popupResultLabel;
        [SerializeField]
        private Button _hideButton;
        [SerializeField]
        private ButtonInfo[] _showButtons;

        private readonly List<(Button, UnityAction)> _listeners = new();
        
        private void OnEnable()
        {
            foreach (var info in _showButtons)
            {
                var current = info;

                void OnClickHandler()
                {
                    var data = new PopupData(current.title, current.message);
                    foreach (string action in current.buttonActions)
                        data.AddAction(action, () => OnClickButtonHandler(current, action));
                    
                    _popupPresenter.Show(data);
                }
                
                _listeners.Add((current.button, OnClickHandler));
                current.button.onClick.AddListener(OnClickHandler);
            }
        }

        private void OnDisable()
        {
            foreach (var listener in _listeners)
            {
                listener.Item1.onClick.RemoveListener(listener.Item2);
            }

            _listeners.Clear();
        }

        private void OnClickButtonHandler(ButtonInfo info, string action)
        {
            int index = Array.IndexOf(_showButtons, info);
            _popupResultLabel.SetText($"Selected action is {action} for button with index {index}");
            Debug.Log($"Pressed {index} with action {action}");
        }

        [Serializable]
        private class ButtonInfo
        {
            public Button button;
            public string title;
            public string message;
            public string[] buttonActions;
        }
    }
}