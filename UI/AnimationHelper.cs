using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace KlaxTweaker.UI;

public static class AnimationHelper
{
    private static readonly List<System.Windows.Forms.Timer> ActiveTimers = new();

    public static float EaseOutCubic(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return 1f - MathF.Pow(1f - t, 3f);
    }

    public static float EaseInQuad(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return t * t;
    }

    public static float EaseOutQuad(float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return 1f - (1f - t) * (1f - t);
    }

    public static float Lerp(float start, float end, float t)
    {
        t = Math.Clamp(t, 0f, 1f);
        return start + (end - start) * t;
    }

    /// <summary>
    /// Smoothly animates a control's BackColor to the target color.
    /// </summary>
    public static void AnimateColor(
        Control control,
        Color targetColor,
        int duration = 150)
    {
        if (control == null || control.IsDisposed)
            return;

        duration = Math.Max(1, duration);

        Color startColor = control.BackColor;

        var timer = new System.Windows.Forms.Timer
        {
            Interval = 16
        };

        ActiveTimers.Add(timer);

        DateTime startTime = DateTime.UtcNow;

        timer.Tick += (_, _) =>
        {
            if (control.IsDisposed)
            {
                timer.Stop();
                timer.Dispose();
                ActiveTimers.Remove(timer);
                return;
            }

            float progress = Math.Clamp(
                (float)((DateTime.UtcNow - startTime).TotalMilliseconds / duration),
                0f,
                1f
            );

            float eased = EaseOutCubic(progress);

            int r = (int)(
                startColor.R +
                (targetColor.R - startColor.R) * eased
            );

            int g = (int)(
                startColor.G +
                (targetColor.G - startColor.G) * eased
            );

            int b = (int)(
                startColor.B +
                (targetColor.B - startColor.B) * eased
            );

            int a = (int)(
                startColor.A +
                (targetColor.A - startColor.A) * eased
            );

            control.BackColor = Color.FromArgb(a, r, g, b);
            control.Invalidate();

            if (progress >= 1f)
            {
                control.BackColor = targetColor;

                timer.Stop();
                timer.Dispose();
                ActiveTimers.Remove(timer);
            }
        };

        timer.Start();
    }

    /// <summary>
    /// Stops and disposes every currently tracked animation timer.
    /// </summary>
    public static void StopAllAnimations()
    {
        foreach (var timer in ActiveTimers.ToArray())
        {
            try
            {
                timer.Stop();
                timer.Dispose();
            }
            catch
            {
                // Timer may already have been disposed.
            }
        }

        ActiveTimers.Clear();
    }

    /// <summary>
    /// Registers a timer so it can be stopped by StopAllAnimations().
    /// </summary>
    public static void RegisterTimer(System.Windows.Forms.Timer timer)
    {
        if (timer == null)
            return;

        if (!ActiveTimers.Contains(timer))
            ActiveTimers.Add(timer);
    }

    /// <summary>
    /// Removes a timer from the active animation list.
    /// </summary>
    public static void UnregisterTimer(System.Windows.Forms.Timer timer)
    {
        if (timer == null)
            return;

        ActiveTimers.Remove(timer);
    }
}