using CityBreakBooking.Models;
using CityBreakBooking.Data;

namespace CityBreakBooking.Views;

public partial class ReviewsPage : ContentPage
{
    private readonly Database _db = new Database();

    public ReviewsPage()
    {
        InitializeComponent();
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadReviews();
    }

    private async Task LoadReviews()
    {
        try 
        {
            var reviews = await _db.GetReviewsAsync();
            ReviewsCollection.ItemsSource = reviews;
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", "Could not load reviews.", "OK");
        }
    }

    private async void OnAddReviewClicked(object sender, EventArgs e)
    {
        string trip = await DisplayPromptAsync("New Review", "Destination Name:");
        if (string.IsNullOrWhiteSpace(trip)) return;

        string comment = await DisplayPromptAsync("Feedback", "How was your trip?");
        string ratingStr = await DisplayPromptAsync("Rating", "Rate from 1 to 5:", keyboard: Keyboard.Numeric);

        if (int.TryParse(ratingStr, out int rating))
        {
            var newReview = new TripReview 
            { 
                TripTitle = trip, 
                Comment = comment, 
                Rating = Math.Clamp(rating, 1, 5),
                CreatedAt = DateTime.Now 
            };
            
            await _db.SaveReviewAsync(newReview);
            await LoadReviews();
            await DisplayAlert("Success", "Review added successfully!", "OK");
        }
    }

    private async void OnEditReviewClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var review = (TripReview)button.BindingContext;

        string newComment = await DisplayPromptAsync("Edit Review", "Change your comment:", initialValue: review.Comment);
        string newRatingStr = await DisplayPromptAsync("Edit Rating", "New rating (1-5):", initialValue: review.Rating.ToString(), keyboard: Keyboard.Numeric);

        if (int.TryParse(newRatingStr, out int newRating))
        {
            review.Comment = newComment;
            review.Rating = Math.Clamp(newRating, 1, 5);
            
            await _db.UpdateReviewAsync(review);
            await LoadReviews();
        }
    }

    private async void OnDeleteReviewClicked(object sender, EventArgs e)
    {
        var button = (Button)sender;
        var review = (TripReview)button.BindingContext;

        bool confirm = await DisplayAlert("Delete Review", "Are you sure you want to delete this?", "Yes", "No");
        if (confirm)
        {
            await _db.DeleteReviewAsync(review);
            await LoadReviews();
        }
    }
}