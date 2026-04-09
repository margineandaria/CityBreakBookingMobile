using CityBreakBooking.Models;
using CityBreakBooking.Data; 

namespace CityBreakBooking.Views;

public partial class NotesPage : ContentPage
{
    private readonly Database _dbService = new Database(); 

    public NotesPage() { InitializeComponent(); }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshNotes();
    }

    private async Task RefreshNotes()
    {
        try 
        {
            var notes = await _dbService.GetNotesAsync();
            NotesCollection.ItemsSource = notes;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Failed to refresh list: " + ex.Message, "OK");
        }
    }

    private async void OnAddNoteClicked(object sender, EventArgs e)
    {
        string title = await DisplayPromptAsync("New Note", "Title:");
        if (string.IsNullOrWhiteSpace(title)) return;

        string content = await DisplayPromptAsync("Details", "Message:");

        var note = new TripNote 
        { 
            Title = title, 
            Content = content,
            CreatedAt = DateTime.Now 
        };

        await _dbService.SaveNoteAsync(note);
        await RefreshNotes();
    }

    private async void OnEditNoteClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var note = (TripNote)button.BindingContext;

        string newTitle = await DisplayPromptAsync("Edit Note", "Title:", initialValue: note.Title);
        if (string.IsNullOrWhiteSpace(newTitle)) return;

        string newContent = await DisplayPromptAsync("Edit Details", "Message:", initialValue: note.Content);

        note.Title = newTitle;
        note.Content = newContent;

        await _dbService.UpdateNoteAsync(note);
        await RefreshNotes();
    }

    private async void OnDeleteNoteClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var note = (TripNote)button.BindingContext;

        bool confirm = await DisplayAlert("Delete Note", "Are you sure you want to delete this note?", "Yes", "No");
        if (confirm)
        {
            await _dbService.DeleteNoteAsync(note);
            await RefreshNotes();
        }
    }
}