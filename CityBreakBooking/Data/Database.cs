using SQLite;
using CityBreakBooking.Models;

namespace CityBreakBooking.Data;

public class Database
{
    private SQLiteAsyncConnection _db;

    private async Task Init()
    {
        if (_db is not null) return;
        
        var path = Path.Combine(FileSystem.AppDataDirectory, "CityBreakDB.db3");
        _db = new SQLiteAsyncConnection(path);

        await _db.CreateTableAsync<TripNote>();
        await _db.CreateTableAsync<Trip>();
        await _db.CreateTableAsync<Reservation>();
        await _db.CreateTableAsync<TripReview>();
        await _db.CreateTableAsync<User>(); 
    }

    public async Task<int> RegisterUserAsync(User user)
    {
        await Init();
        return await _db.InsertAsync(user);
    }

    public async Task<User> LoginUserAsync(string username, string password)
    {
        await Init();
        return await _db.Table<User>()
                        .Where(u => u.Username == username && u.Password == password)
                        .FirstOrDefaultAsync();
    }

    public async Task<List<Reservation>> GetReservationsAsync()
    {
        await Init();
        return await _db.Table<Reservation>().ToListAsync();
    }

    public async Task<int> SaveReservationAsync(Reservation reservation)
    {
        await Init();
        return await _db.InsertAsync(reservation);
    }

    public async Task<int> UpdateReservationAsync(Reservation reservation)
    {
        await Init();
        return await _db.UpdateAsync(reservation);
    }

    public async Task<int> DeleteReservationAsync(Reservation reservation)
    {
        await Init();
        return await _db.DeleteAsync(reservation);
    }

    public async Task<List<TripNote>> GetNotesAsync()
    {
        try 
        {
            await Init();
            return await _db.Table<TripNote>().ToListAsync();
        } 
        catch 
        { 
            return new List<TripNote>(); 
        } 
    }

    public async Task SaveNoteAsync(TripNote note)
    {
        try 
        {
            await Init();
            if (note != null) await _db.InsertAsync(note);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
            throw; 
        }
    }

    public async Task<int> DeleteNoteAsync(TripNote note)
    {
        await Init();
        return await _db.DeleteAsync(note);
    }

    public async Task<int> UpdateNoteAsync(TripNote note)
    {
        await Init();
        return await _db.UpdateAsync(note);
    }

    public async Task<List<TripReview>> GetReviewsAsync()
    {
        await Init();
        return await _db.Table<TripReview>().OrderByDescending(x => x.CreatedAt).ToListAsync();
    }

    public async Task SaveReviewAsync(TripReview review)
    {
        await Init();
        await _db.InsertAsync(review);
    }

    public async Task<int> DeleteReviewAsync(TripReview review)
    {
        await Init();
        return await _db.DeleteAsync(review);
    }

    public async Task<int> UpdateReviewAsync(TripReview review)
    {
        await Init();
        return await _db.UpdateAsync(review);
    }
}