using UIKit;

namespace Mageki;

// A transparent, noninteractive child forwards UIKit's inset and layout updates
// without changing the full-screen canvas frame or intercepting touches.
internal sealed class CanvasSafeAreaObserver(Action changed) : UIView
{
    public override void SafeAreaInsetsDidChange()
    {
        base.SafeAreaInsetsDidChange();
        changed();
    }

    public override void LayoutSubviews()
    {
        base.LayoutSubviews();
        changed();
    }
}
