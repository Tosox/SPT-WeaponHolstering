using System.ComponentModel;

namespace Tosox.WeaponHolstering.Configuration
{
    internal enum WeaponKeyAction
    {
        Press,
        [Description("Double press")]
        DoublePress,
        Hold,
        Off
    }

    internal enum LauncherWeaponKeyAction
    {
        [Description("Double press")]
        DoublePress = WeaponKeyAction.DoublePress,
        Hold = WeaponKeyAction.Hold,
        Off = WeaponKeyAction.Off
    }
}
