using System.Windows;
using System.Windows.Controls;

namespace DynamicIsland;

public partial class ActivitiesView : UserControl
{
    public event Action? Changed, Back;

    public ActivitiesView() => InitializeComponent();

    internal void Refresh(LiveTask[] tasks)
    {
        EnabledSwitch.Set(Settings.Activities, IsVisible);
        // Keep the moving arrows in place while sizes and percentages change.
        var rows = Tasks.Children;
        if (rows.Count > tasks.Length) rows.RemoveRange(tasks.Length, rows.Count - tasks.Length);
        for (int i = 0; i < tasks.Length; i++)
        {
            if (i == rows.Count) rows.Add(new ContentPresenter { ContentTemplate = (DataTemplate)Resources["TaskRow"] });
            ((ContentPresenter)rows[i]).Content = tasks[i];
        }
        Height = 96 + Math.Max(68, 54 * Math.Min(tasks.Length, 5));
        Hint.SetVisible(tasks.Length == 0);
        Hint.Text = !Settings.Activities ? "Track operation windows and files in the Downloads folder on this computer."
            : Settings.GameMode ? "Tracking paused in game mode."
            : "No operations yet. Downloads and file operations will appear here.";
    }

    void Enable_Click(object sender, RoutedEventArgs e)
    {
        Settings.Activities = !Settings.Activities;
        Changed?.Invoke();
    }

    void Back_Click(object sender, RoutedEventArgs e) => Back?.Invoke();
}
