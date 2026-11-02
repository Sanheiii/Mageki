using SkiaSharp;

namespace Mageki.Utils;

internal static class CanvasSafeArea
{
    // Native safe-area insets use view units; Skia and touch events use pixels.
    public static SKRect GetContentBounds(int width, int height, double viewWidth, double viewHeight,
        double left, double top, double right, double bottom)
    {
        if (viewWidth <= 0 || viewHeight <= 0)
            return SKRect.Create(width, height);

        double scaleX = width / viewWidth;
        double scaleY = height / viewHeight;
        float x = (float)System.Math.Clamp(left * scaleX, 0, width);
        float y = (float)System.Math.Clamp(top * scaleY, 0, height);
        float endX = (float)System.Math.Clamp(width - right * scaleX, x, width);
        float endY = (float)System.Math.Clamp(height - bottom * scaleY, y, height);
        return new SKRect(x, y, endX, endY);
    }
}
