using System;
using System.Linq;
using Cysharp.Threading.Tasks;
using Menu.Core;
using Menu.Services;
using Services.LevelService;
using Services.StaticData;
using UI.Menu;
using UI.Services.Factory;

namespace Menu
{
    public class MenuPresenter : IDisposable
    {
        private readonly IUIFactory _factory;
        private readonly IStaticDataService _staticDataService;
        private readonly IMenuViewDataMapper _mapper;
        private readonly IMenuIconResolver _iconResolver;
        private readonly ILevelLauncher _levelLauncher;

        private MenuView _menuView;

        public MenuPresenter(
            IUIFactory factory,
            IStaticDataService staticDataService,
            IMenuViewDataMapper mapper,
            IMenuIconResolver iconResolver,
            ILevelLauncher levelLauncher)
        {
            _factory = factory;
            _staticDataService = staticDataService;
            _mapper = mapper;
            _iconResolver = iconResolver;
            _levelLauncher = levelLauncher;
        }

        public async UniTask InitializeAsync()
        {
            await CreateView();
        }

        public void Dispose()
        {
            if (_menuView == null)
                return;

            _menuView.OnLevelClicked -= StartLevel;
            _menuView.Dispose();
        }

        private async UniTask CreateView()
        {
            var viewData = _mapper.Map(_staticDataService.MenuStaticData);
            var icons = await _iconResolver.ResolveAllAsync(
                viewData.Categories.Select(category => category.IconKey));

            _menuView = await _factory.CreateMenuView();
            await _menuView.InitializeAsync(viewData, icons);
            _menuView.OnLevelClicked += StartLevel;
        }

        private void StartLevel(LevelId levelId) =>
            _levelLauncher.Launch(levelId);
    }
}
