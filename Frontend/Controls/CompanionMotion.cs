namespace MauiApp1;

internal static class CompanionMotion
{
    public static void Float(VisualElement art)
    {
        art.AbortAnimation("Float");
        var floatAnimation = new Animation
        {
            { 0, .5, new Animation(y => art.TranslationY = y, 0, -6, Easing.SinInOut) },
            { .5, 1, new Animation(y => art.TranslationY = y, -6, 0, Easing.SinInOut) }
        };
        floatAnimation.Commit(art, "Float", length: 3400, repeat: () => art.IsLoaded);
    }

    public static void Reveal(VisualElement art)
    {
        var animation = new Animation
        {
            { 0, .45, new Animation(v => art.Opacity = v, 0, 1) },
            { 0, 1, new Animation(v => art.Scale = v, .6, 1, Easing.SpringOut) },
            { 0, .55, new Animation(v => art.Rotation = v, -9, 3, Easing.CubicOut) },
            { .55, 1, new Animation(v => art.Rotation = v, 3, 0, Easing.CubicInOut) }
        };
        animation.Commit(art, "Reveal", length: 780);
    }
}
