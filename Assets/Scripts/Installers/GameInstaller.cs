using UnityEngine;
using UnityEngine.AddressableAssets;
using VM.SimplePopup;
using Zenject;

namespace VM.Installers
{
    [CreateAssetMenu(fileName = "GameInstaller", menuName = "Installers/GameInstaller")]
    public class GameInstaller : ScriptableObjectInstaller<GameInstaller>
    {
        public AssetReferenceGameObject popupReference;
        
        public override void InstallBindings()
        {
            Container.Bind<GameInstaller>().FromInstance(this).AsSingle();
            
            Container.BindInterfacesAndSelfTo<PopupPresenter>().AsSingle();
            Container.BindInterfacesAndSelfTo<PopupFactory>().AsSingle();
            
            Container.BindInterfacesAndSelfTo<GuiController>()
                .FromComponentInHierarchy()
                .AsSingle();
        }
    }
}