using Avalonia.Controls;
using Avalonia.Interactivity;

namespace DatabasesLab;

/// <summary>
/// The lost and found desk. The window asks the database and shows what it says.
/// It never keeps its own copy of the items.
/// </summary>
public partial class MainWindow : Window
{
    private readonly LostAndFoundDb db;

    /// <summary>Opens the desk on lostandfound.db, next to the program. (Given)</summary>
    public MainWindow() : this("lostandfound.db")
    {
    }

    /// <summary>Initializes the database and displays its items in the window.</summary>
    public MainWindow(string databasePath)
    {
        InitializeComponent();
        db = new LostAndFoundDb(databasePath);

        db.CreateTable();
        ShowItems();
    }

    // ---------------------------------------------------------------
    // Part C: show it
    // ---------------------------------------------------------------

    // Refreshes the list and count from the database using the current search.
    private void ShowItems()
    {
        ItemsList.Items.Clear();
        foreach (FoundItem item in db.Search(SearchBox.Text ?? ""))
        {
            ItemsList.Items.Add(item);
        }
        CountText.Text = "Waiting to be claimed: " + db.Count();
    }

    // Saves the typed item and refreshes the window on success.
    private void AddButton_Click(object? sender, RoutedEventArgs e)
    {
        try
        {
            FoundItem item = db.Add(DescriptionBox.Text ?? "", LocationBox.Text ?? "");
            DescriptionBox.Text = "";
            LocationBox.Text = "";
            StatusText.Text = "Added: " + item;
            ShowItems();
        }
        catch (ArgumentException ex)
        {
            StatusText.Text = ex.Message;
        }
    }

    // Claims the selected item or explains when no item or row can be claimed.
    private void ClaimButton_Click(object? sender, RoutedEventArgs e)
    {
        if (ItemsList.SelectedItem is not FoundItem item)
        {
            StatusText.Text = "Select an item to claim.";
            return;
        }

        if (db.Claim(item.Id))
        {
            StatusText.Text = "Claimed: " + item;
        }
        else
        {
            StatusText.Text = "That item was already claimed.";
        }
        ShowItems();
    }

    // Refreshes the list whenever the search text changes.
    private void SearchBox_TextChanged(object? sender, TextChangedEventArgs e)
    {
        ShowItems();
    }
}
