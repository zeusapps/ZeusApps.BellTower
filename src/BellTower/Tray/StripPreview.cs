using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using BellTower.Core;

namespace BellTower.Tray;

/// <summary>Renders sample strips through WPF with motion off: the full-density strip at the given path, then compact, minimal with +N, and a detail card next to it.</summary>
public static class StripPreview
{
    /// <summary>Sample waits for both clients: a question, a permission, a viewed finish and an unverified request, then more to force overflow.</summary>
    public static IReadOnlyList<ChipView> SampleChips(int count)
    {
        ChipView[] chips = [
            new("claude:pm", "a", "session attention", new("#101c27", "#4b91bb", "#000000"), "has a question", "00:03:41", "worktree: bell-pm  branch: feature/attention",
                SessionPresentation.CardNavigation("exact tab"), false, AttentionReason.Question, "Claude Code", false, 1, "feature/attention", "bell-pm",
                new(ProgressState.InProgress, 4, 9, "2. Data flow")),
            new("codex:dev", "b", "codex event adapter", new("#22172a", "#9b68bd", "#000000"), "needs permission", "00:00:08", "branch: feature/codex",
                SessionPresentation.CardNavigation("exact tab"), false, AttentionReason.Permission, "Codex", false, 0, "feature/codex-event-adapter-with-a-long-branch-name", "codex-adapter-worktree-with-a-long-name",
                new(ProgressState.InProgress, 13, 20, "4. Tray integration and settings")),
            new("claude:qa", "c", "terminal navigation", new("#14231d", "#4eab85", "#000000"), "finished", "00:01:22", "branch: feature/focus",
                SessionPresentation.CardNavigation("window only"), false, AttentionReason.Done, "Claude Code", true, 0, "feature/focus", "", new(ProgressState.AllChecked, 12, 12)),
            new("codex:ops", "d", "release checks", new("#2e100e", "#ac5853", "#ffffff"), "may need approval", "00:00:31", "",
                SessionPresentation.CardNavigation("exact terminal"), true, null, "Codex", false, 0),
            new("claude:docs", "e", "docs sweep", new("#262909", "#737c24", "#000000"), "needs help", "01:12:05", "branch: docs/strip",
                SessionPresentation.CardNavigation("exact tab"), false, AttentionReason.Error, "Claude Code", false, 0, "docs/strip", "", ChangeProgress.Planning),
            new("codex:ui", "f", "settings page", new("#28213c", "#7966ae", "#ffffff"), "has a question", "00:06:10", "branch: feature/strip",
                SessionPresentation.CardNavigation("exact tab"), false, AttentionReason.Question, "Codex", false, 2, "feature/strip", "strip-ui",
                new(ProgressState.InProgress, 2, 6, "1. Progress policy")),
            new("claude:api", "g", "protocol review", new("#391f0c", "#a5612e", "#ffffff"), "finished", "00:02:02", "",
                SessionPresentation.CardNavigation("exact terminal"), false, AttentionReason.Done, "Claude Code")
        ];
        return chips.Take(count).ToArray();
    }

    public static void Save(string output)
    {
        var path = Path.GetFullPath(output);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        var stem = Path.Combine(Path.GetDirectoryName(path)!, Path.GetFileNameWithoutExtension(path));
        var model = new StripViewModel(_ => { }, _ => { }, _ => { });
        var strip = new StripWindow(model) { ClampToScreen = false };
        var card = new ChipCardWindow { Offscreen = true };
        try
        {
            strip.Restore(new StripPosition(-20000, -20000));
            model.Update(SampleChips(4), [], StripOrientation.Horizontal, false);
            strip.AvailableLength = 100000;
            strip.Clamp();
            Render(strip, path);

            var lengths = strip.MeasureLengths();
            strip.AvailableLength = lengths.Handle + lengths.Chips.Sum(chip => chip.Compact) + lengths.Chrome + .5;
            strip.Clamp();
            Render(strip, stem + "-compact.png");

            model.Update(SampleChips(7), [], StripOrientation.Horizontal, false);
            lengths = strip.MeasureLengths();
            strip.AvailableLength = lengths.Handle + lengths.Overflow + lengths.Chips.Take(4).Sum(chip => chip.Minimal) + lengths.Chrome + .5;
            strip.Clamp();
            Render(strip, stem + "-minimal.png");

            var anchor = new CardAnchor(new System.Drawing.Rectangle(0, 0, 10, 10), StripCorner.TopLeft, StripOrientation.Horizontal);
            card.ShowChip(model.Active.First(chip => chip.Client == "Codex" && !chip.Unverified), anchor);
            Render(card, stem + "-card.png");
            card.ShowChip(model.Active.First(chip => chip.Viewed), anchor);
            Render(card, stem + "-card-viewed.png");
            card.ShowChip(model.Active.First(chip => chip.Unverified), anchor);
            Render(card, stem + "-card-unverified.png");
            card.ShowList(() => model.Active.Take(4).ToArray(), anchor);
            Render(card, stem + "-card-list.png");
        }
        finally
        {
            card.Close();
            strip.Close();
        }
    }

    /// <summary>Renders a window's content to a PNG at the window's DPI.</summary>
    public static void Render(NonActivatingWindow window, string path)
    {
        window.Dispatcher.Invoke(() => { }, DispatcherPriority.ContextIdle);
        var root = (FrameworkElement)window.Content;
        root.UpdateLayout();
        var scale = window.PixelScale;
        var bitmap = new RenderTargetBitmap((int)Math.Ceiling((root.ActualWidth + root.Margin.Left + root.Margin.Right) * scale),
            (int)Math.Ceiling((root.ActualHeight + root.Margin.Top + root.Margin.Bottom) * scale), 96 * scale, 96 * scale, PixelFormats.Pbgra32);
        bitmap.Render(root);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var file = File.Create(path);
        encoder.Save(file);
    }
}
