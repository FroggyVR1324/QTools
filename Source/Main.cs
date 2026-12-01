using MelonLoader;

namespace QTools
{
    public class Main : MelonMod
    {
        public override void OnInitializeMelon()
        {
            LoggerInstance.Msg("QTools loaded!");
        }

        public override void OnLateInitializeMelon()
        {
            QToolsMenu.Initialize();
        }

        public override void OnUpdate()
        {
            QToolsMenu.UpdateAmmo();
        }
    }
}
