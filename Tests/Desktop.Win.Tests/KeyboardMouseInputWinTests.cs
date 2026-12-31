using Remotely.Desktop.Win.Services;
using static Remotely.Desktop.Shared.Native.Windows.User32;

namespace Remotely.Desktop.Win.Tests;

[TestClass]
public class KeyboardMouseInputWinTests
{
    // A key sent with KEYEVENTF_EXTENDEDKEY reaches DirectInput and raw input as a different
    // physical key: left Shift is dropped, left Ctrl/Alt become right ones, Enter becomes numpad Enter.
    [DataTestMethod]
    [DataRow(VirtualKey.SHIFT, false)]
    [DataRow(VirtualKey.CONTROL, false)]
    [DataRow(VirtualKey.MENU, false)]
    [DataRow(VirtualKey.RETURN, false)]
    [DataRow(VirtualKey.RCONTROL, true)]
    [DataRow(VirtualKey.RMENU, true)]
    [DataRow(VirtualKey.LEFT, true)]
    [DataRow(VirtualKey.DELETE, true)]
    public void IsExtendedKey_MarksOnlyExtendedPhysicalKeys(object key, bool expected)
    {
        Assert.AreEqual(expected, KeyboardMouseInputWin.IsExtendedKey((VirtualKey)key));
    }
}
