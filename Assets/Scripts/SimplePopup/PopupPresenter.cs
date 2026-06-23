using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using JetBrains.Annotations;
using UnityEngine;
using Zenject;
using Object = UnityEngine.Object;

namespace VM.SimplePopup
{
    public sealed class PopupPresenter : IDisposable
    {
        [Inject]
        private readonly GuiController _guiController;
        [Inject]
        private readonly PopupFactory _popupFactory;

        private PopupData _data;
        private PopupView _view;

        private CancellationTokenSource _cts;
        
        public void Dispose()
        {
            if (_view != null)
            {
                Object.Destroy(_view.gameObject);
                _view = null;
            }

            if (_cts != null)
            {
                _cts.Cancel();
                _cts = null;
            }
        }
        
        public void Show([NotNull] PopupData data)
        {
            _data = data;

            if (_view != null)
            {
                _view.ApplyData(_data);
                _view.gameObject.SetActive(true);
                return;
            }
            
            if (_cts != null)
                return;

            _cts = new CancellationTokenSource();
            LoadView(_cts.Token)
                .ContinueWith(() => _cts = null)
                .Forget();
        }

        public void Hide()
        {
            if (_cts != null)
            {
                _cts.Cancel();
                _cts = null;
            }

            if (_view != null)
                _view.gameObject.SetActive(false);
        }

        private void OnActionHandler(Action callback)
        {
            Hide();
            callback?.Invoke();
        }

        private async UniTask LoadView(CancellationToken token)
        {
            try
            {
                _view = await _popupFactory.Create(token);
                _view.OnAction += OnActionHandler;
                _view.OnClose += Hide;

                var root = _guiController.GetRoot();
                _view.transform.SetParent(root.transform, false);
            }
            catch (OperationCanceledException)
            {
                throw;
            }
            catch (Exception e)
            {
                Debug.LogError("Failed to create popup view");
                Debug.LogException(e);
                return;
            }

            if (_data == null)
            {
                _view.gameObject.SetActive(false);
                return;
            }

            _view.ApplyData(_data);
            _view.gameObject.SetActive(true);
        }
    }
}