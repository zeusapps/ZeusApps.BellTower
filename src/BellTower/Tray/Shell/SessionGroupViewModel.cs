using System.Collections.ObjectModel;
using BellTower.Core;

namespace BellTower.Tray.Shell;

public sealed class SessionGroupViewModel : ObservableObject
{
    public SessionGroupViewModel(SessionGroup group)
    {
        Group = group;
        Title = SessionPresentation.GroupTitle(group);
        Cards.CollectionChanged += (_, _) =>
        {
            Raise(nameof(Count));
            Raise(nameof(Header));
            Raise(nameof(IsVisible));
        };
    }

    public SessionGroup Group { get; }
    public string Title { get; }
    public ObservableCollection<SessionCardViewModel> Cards { get; } = [];
    public int Count => Cards.Count;
    public string Header => Title + " (" + Count + ")";
    public bool IsVisible => Count > 0;

    // Brings the collection to the wanted order with the fewest changes, so untouched cards keep their element, focus and scroll place.
    public void Sync(IReadOnlyList<SessionCardViewModel> wanted)
    {
        for (var index = Cards.Count - 1; index >= 0; index--)
        {
            if (!wanted.Contains(Cards[index]))
            { Cards.RemoveAt(index); }
        }
        for (var index = 0; index < wanted.Count; index++)
        {
            if (index < Cards.Count && ReferenceEquals(Cards[index], wanted[index]))
            { continue; }
            var from = Cards.IndexOf(wanted[index]);
            if (from >= 0)
            { Cards.Move(from, index); }
            else
            { Cards.Insert(index, wanted[index]); }
        }
    }
}
