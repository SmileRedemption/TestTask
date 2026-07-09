using StaticData.Menu;

namespace Menu.Services
{
    public interface IMenuViewDataMapper
    {
        MenuViewData Map(MenuStaticData config);
    }
}
