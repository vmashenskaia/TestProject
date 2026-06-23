using System;
using UnityEngine.TextCore.Text;

namespace VM
{
    using System.Collections.Generic;
    using UnityEngine;
    using UnityEngine.UI;

    public class CharactersView : MonoBehaviour
    {
        [SerializeField] 
        private List<Transform> _characterTransforms;
        [SerializeField] 
        private float _updateIntervalSeconds = 0.5f;

        private Text _text;
        private readonly List<Character> _characters = new();
        private float _timeSinceLastUpdate;

        private void Start()
        {
            _text = GetComponent<Text>();
            
            foreach (Transform characterTransform in _characterTransforms)
            {
                if (characterTransform.TryGetComponent(out Character character))
                    _characters.Add(character);
            }
        }

        private void Update()
        {
            _timeSinceLastUpdate += Time.unscaledDeltaTime;

            if (_timeSinceLastUpdate < _updateIntervalSeconds)
                return;

            _timeSinceLastUpdate = 0f;
            RefreshView();
        }
        

        private void RefreshView()
        {
            int count = _characters.Count;
            if (count == 0)
            {
                _text.text = "Characters: 0 Avg value: 0";
                return;
            }

            float totalValue = 0f;
            foreach (Character character in _characters)
            {
                // if (character != null)
                //     totalValue += character.Value;     закомментировано для теста попапов, чтобы не было ошибки
            }

            float averageValue = totalValue / count;
            _text.text = $"Characters: {count} Avg value: {averageValue:F2}";
        }
    }
}