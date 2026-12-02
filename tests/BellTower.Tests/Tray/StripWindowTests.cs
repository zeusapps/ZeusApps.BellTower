using System.Windows.Media;
using BellTower.Core;
using BellTower.Tests.Testing;
using BellTower.Tray;
using Xunit;

namespace BellTower.Tests.Tray;

public sealed class StripWindowTests
{
    [Fact]
    public void EveryNonActivatingWindowIsCreatedTopmostToolWindowAndNoActivate()
    {
        Wpf.Run(() =>
        {
            var window = new NonActivatingWindow();
            var style = window.ExtendedStyle;
            Assert.NotEqual(0, style & NonActivatingWindow.WsExNoActivate);
            Assert.NotEqual(0, style & NonActivatingWindow.WsExToolWindow);
            Assert.NotEqual(0, style & NonActivatingWindow.WsExTopmost);
            // The property would re-position without SWP_NOACTIVATE and can take the keyboard; the style carries topmost instead.
            Assert.False(window.Topmost);
            Assert.False(window.ShowActivated);
            window.Close();
        });
    }

    public static IEnumerable<object[]> Fits()
    {
        foreach (var orientation in Enum.GetValues<StripOrientation>())
        {
            // Down a column every chip is as tall at each density, so only the +N overflow shrinks the line.
            foreach (var fit in orientation == StripOrientation.Horizontal ? new[] { "full", "compact", "minimal", "overflow" } : ["full", "overflow"])
            {
                yield return [orientation, fit];
            }
        }
    }

    [Theory]
    [MemberData(nameof(Fits))]
    public void TheStripRendersAtEachDensityAndOverflowInBothOrientations(StripOrientation orientation, string fit)
    {
        Wpf.Run(() =>
        {
            var model = new StripViewModel(_ => { }, _ => { }, _ => { });
            var strip = new StripWindow(model) { ClampToScreen = false };
            strip.Restore(new StripPosition(-20000, -20000));
            model.Update(StripPreview.SampleChips(6), [], orientation, false);
            strip.AvailableLength = 100000;
            strip.Clamp();
            Assert.Equal(StripDensity.Full, model.Density);
            var lengths = strip.MeasureLengths();
            strip.AvailableLength = fit switch
            {
                "compact" => lengths.Handle + lengths.Chips.Sum(chip => chip.Compact) + lengths.Chrome + .5,
                "minimal" => lengths.Handle + lengths.Chips.Sum(chip => chip.Minimal) + lengths.Chrome + .5,
                "overflow" => lengths.Handle + lengths.Overflow + lengths.Chips.Take(3).Sum(chip => chip.Minimal) + lengths.Chrome + .5,
                _ => 100000
            };
            strip.Clamp();
            strip.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle);
            Assert.True(strip.IsVisible);
            Assert.Equal(fit switch { "full" => StripDensity.Full, "compact" => StripDensity.Compact, _ => StripDensity.Minimal }, model.Density);
            Assert.Equal(fit == "overflow" ? 3 : 0, model.OverflowCount);
            var root = (System.Windows.FrameworkElement)strip.Content;
            Assert.True(root.ActualWidth > 0 && root.ActualHeight > 0);
            var (first, second) = (strip.AnchorFor("claude:pm"), strip.AnchorFor("codex:dev"));
            Assert.Equal(orientation == StripOrientation.Horizontal, second.Left > first.Left);
            Assert.Equal(orientation == StripOrientation.Vertical, second.Top > first.Top);
            strip.Close();
        });
    }

    [Fact]
    public void ABottomRightAnchoredStripKeepsItsCornerWhenChipsAreAdded()
    {
        Wpf.Run(() =>
        {
            var model = new StripViewModel(_ => { }, _ => { }, _ => { });
            var strip = new StripWindow(model) { ClampToScreen = false };
            strip.Restore(new StripPosition(-19000, -19000, StripCorner.BottomRight));
            model.Update(StripPreview.SampleChips(1), [], StripOrientation.Horizontal, false);
            strip.AvailableLength = 100000;
            strip.Clamp();
            SettleToContent(strip);
            Assert.Equal(-19000, strip.PixelBounds().Right);
            model.Update(StripPreview.SampleChips(2), [], StripOrientation.Horizontal, false);
            strip.Clamp();
            SettleToContent(strip);
            Assert.Equal(-19000, strip.PixelBounds().Right);
            Assert.Equal(-19000, strip.PixelBounds().Bottom);
            strip.Close();
        });
    }

    // Windows never gives a window more than the screen plus its frame, so a test strip wider than a small runner's screen would keep
    // its desired width only on paper. The product fits the strip inside the working area instead.
    private static void SettleToContent(StripWindow strip)
    {
        strip.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle);
        Assert.Equal(strip.DesiredPixelSize(), strip.PixelBounds().Size);
    }

    [Fact]
    public void TheCardOpensAwayFromTheAnchoredEdgeAndStaysInTheWorkingArea()
    {
        var area = new Rectangle(0, 0, 1920, 1040);
        var card = new Size(300, 100);
        var source = new Rectangle(500, 300, 160, 30);
        Assert.Equal(new Point(500, 300 + 30 + CardPlacement.Gap), CardPlacement.Place(source, card, area, StripCorner.TopLeft, StripOrientation.Horizontal));
        Assert.Equal(new Point(500, 300 - CardPlacement.Gap - 100), CardPlacement.Place(source, card, area, StripCorner.BottomRight, StripOrientation.Horizontal));
        Assert.Equal(new Point(660 + CardPlacement.Gap, 300), CardPlacement.Place(source, card, area, StripCorner.TopLeft, StripOrientation.Vertical));
        Assert.Equal(new Point(500 - CardPlacement.Gap - 300, 300), CardPlacement.Place(source, card, area, StripCorner.TopRight, StripOrientation.Vertical));
        Assert.Equal(new Point(1620, 40), CardPlacement.Place(new Rectangle(1900, 0, 20, 30), card, area, StripCorner.TopRight, StripOrientation.Horizontal));
        Assert.Equal(new Point(0, 940), CardPlacement.Place(new Rectangle(0, 1000, 20, 30), card, area, StripCorner.TopLeft, StripOrientation.Horizontal));
    }

    [Theory]
    [InlineData("Claude Code")]
    [InlineData("Codex")]
    public void TheCardShowsTheChipFieldsAndTheListShowsEveryHiddenChip(string client)
    {
        Wpf.Run(() =>
        {
            var model = new StripViewModel(_ => { }, _ => { }, _ => { });
            var chips = StripPreview.SampleChips(7).Where(chip => chip.Client == client).ToArray();
            model.Update(chips, [], StripOrientation.Horizontal, false);
            var card = new ChipCardWindow { Offscreen = true };
            var anchor = new CardAnchor(new Rectangle(0, 0, 10, 10), StripCorner.TopLeft, StripOrientation.Horizontal);
            var chip = model.Active.First(value => value.Branch.Length > 0 && value.Reminders > 0);
            card.ShowChip(chip, anchor);
            var text = TextOf(card);
            foreach (var expected in new[] { client, chip.Name, chip.Headline, chip.Branch, chip.Worktree, chip.RemindersText, chip.NavigationText, "Go to session", "Dismiss", "Open in window" })
            {
                Assert.Contains(expected, text);
            }

            // Long text wraps inside the 340-wide card instead of running past its edge.
            var navigation = TextBlocks(card).First(block => block.Text == chip.NavigationText);
            Assert.True(navigation.ActualWidth <= 340 - 28 - 22);
            Assert.True(navigation.ActualHeight > navigation.FontSize * 1.8);

            // The row shows the wording, the section and a bar only while tasks are open.
            Assert.Contains(chip.Progress.Text, text);
            Assert.Contains(chip.Progress.Section, text);
            var bar = Bars(card).Single();
            Assert.Equal(chip.Progress.Fraction, bar.Value);
            Assert.Equal(System.Windows.Visibility.Visible, bar.Visibility);

            // A chip without progress collapses the row.
            var bare = model.Active.First(value => value.Progress == ProgressDisplay.None);
            card.ShowChip(bare, anchor);
            Assert.DoesNotContain(TextBlocks(card), block => block.Text == "Planning" || block.Text.EndsWith("tasks", StringComparison.Ordinal));
            Assert.All(Bars(card), each => Assert.NotEqual(System.Windows.Visibility.Visible, each.Visibility));

            card.ShowList(() => model.Active, anchor);
            text = TextOf(card);
            foreach (var each in model.Active)
            {
                Assert.Contains(each.Name, text);
            }

            Assert.Equal(model.Active.Count(each => each.Progress.Short.Length > 0), TextBlocks(card).Count(block => block.Text.Contains('/') && block.Text.Length <= 5));

            Assert.Contains("Open in window", text);
            card.Close();
        });
    }

    private static IEnumerable<System.Windows.Controls.ProgressBar> Bars(System.Windows.DependencyObject node)
    {
        if (node is System.Windows.Controls.ProgressBar bar)
        {
            yield return bar;
        }

        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(node); index++)
        {
            foreach (var each in Bars(VisualTreeHelper.GetChild(node, index)))
            {
                yield return each;
            }
        }
    }

    private static IEnumerable<System.Windows.Controls.TextBlock> TextBlocks(System.Windows.DependencyObject node)
    {
        if (node is System.Windows.Controls.TextBlock block)
        {
            yield return block;
        }

        for (var index = 0; index < VisualTreeHelper.GetChildrenCount(node); index++)
        {
            foreach (var each in TextBlocks(VisualTreeHelper.GetChild(node, index)))
            {
                yield return each;
            }
        }
    }

    private static string TextOf(System.Windows.Window window)
    {
        window.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ContextIdle);
        var found = new List<string>();
        void Walk(System.Windows.DependencyObject node)
        {
            if (node is System.Windows.Controls.TextBlock block)
            {
                found.Add(new System.Windows.Documents.TextRange(block.ContentStart, block.ContentEnd).Text);
            }
            else if (node is System.Windows.Controls.ContentControl { Content: string content })
            {
                found.Add(content);
            }

            for (var index = 0; index < VisualTreeHelper.GetChildrenCount(node); index++)
            {
                Walk(VisualTreeHelper.GetChild(node, index));
            }
        }

        Walk(window);
        return string.Join("\n", found);
    }
}
