namespace MvcMovie.Models
{
    public class Movie
    {
        public int Id { get; set; }        
        // Unique Id for each movie (primary key)

        public string Title { get; set; }  
        // Name of the movie

        public string Genre { get; set; }  
        // Category of the movie (Drama, Comedy, etc.)

        public DateTime ReleaseDate { get; set; } 
        // When the movie was released

        public int Rating { get; set; }    
        // A simple numeric rating, like 1–10

        public decimal Price { get; set; } 
        // The price of the movie (example: 8.99, 9.99)
    }
}
