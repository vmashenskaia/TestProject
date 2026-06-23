using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using VM.Installers;
using Zenject;
using Object = UnityEngine.Object;

namespace VM.SimplePopup
{
    public sealed class PopupFactory
    {
        [Inject]
        private readonly GameInstaller _gameInstaller;
        [Inject]
        private readonly DiContainer _diContainer;

        private GameObject _disabled;
        
        public async UniTask<PopupView> Create(CancellationToken token)
        {
            if (_disabled == null)
            {
                _disabled = new GameObject("Disabled");
                _disabled.SetActive(false);
            }

            var go = await Addressables.InstantiateAsync(_gameInstaller.popupReference, _disabled.transform)
                .ToUniTask(cancellationToken: token);
            
            var popupView = go.GetComponent<PopupView>();
            if (popupView == null)
            {
                Object.Destroy(go);
                throw new Exception($"PopupView not found at {go.name}");
            }

            _diContainer.InjectGameObject(go);
            return popupView;
        }
    }
}