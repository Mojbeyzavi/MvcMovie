using Microsoft.AspNetCore.Mvc;        // I need this for Controller and IActionResult
using Microsoft.EntityFrameworkCore;   // I need this for ToListAsync, FirstOrDefaultAsync, etc.
using MvcMovie.Models;                // I need this so I can use MvcMovieContext and Movie
using System.Linq;                    // I need this for LINQ (Where, Select, Distinct, etc.)
using System.Threading.Tasks;         // I need this for Task and async methods

namespace MvcMovie.Controllers
{
    // This controller will handle all requests related to movies.
    public class MoviesController : Controller
    {
        private readonly MvcMovieContext _context;

        // The context is injected here so I can talk to the database.
        public MoviesController(MvcMovieContext context)
        {
            _context = context;
        }

        // --------------------------------------------------------------------
        // INDEX + SEARCH + FILTER
        // --------------------------------------------------------------------

        // GET: /Movies
        // This action shows all movies and also supports search and genre filter.
        public async Task<IActionResult> Index(string movieGenre, string searchString)
        {
            // Get all genres from the database and remove duplicates.
            var genreQuery = _context.Movies
                .OrderBy(m => m.Genre)
                .Select(m => m.Genre)
                .Distinct();

            // Start with all movies.
            var movies = _context.Movies.AsQueryable();

            // If the user typed something in the search box, filter by title.
            if (!string.IsNullOrEmpty(searchString))
            {
                movies = movies.Where(m => m.Title.Contains(searchString));
            }

            // If the user picked a specific genre (not empty), filter by genre.
            if (!string.IsNullOrEmpty(movieGenre))
            {
                movies = movies.Where(m => m.Genre == movieGenre);
            }

            // I send the genre list to the view using ViewBag so the view can build the dropdown.
            ViewBag.MovieGenre = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(await genreQuery.ToListAsync());
            // I also send back the current search text so the view can keep it in the textbox.
            ViewBag.SearchString = searchString;

            // Finally, return the filtered movie list to the Index view.
            return View(await movies.ToListAsync());
        }

        // --------------------------------------------------------------------
        // DETAILS
        // --------------------------------------------------------------------

        // GET: /Movies/Details/5
        // This action shows details for a single movie.
        public async Task<IActionResult> Details(int? id)
        {
            // If no id is provided in the URL, return 404.
            if (id == null)
            {
                return NotFound();
            }

            // Try to find the movie with the given Id in the database.
            var movie = await _context.Movies
                .FirstOrDefaultAsync(m => m.Id == id);

            // If no movie is found, also return 404.
            if (movie == null)
            {
                return NotFound();
            }

            // Send the movie to the Details view.
            return View(movie);
        }

        // --------------------------------------------------------------------
        // CREATE (GET + POST)
        // --------------------------------------------------------------------

        // GET: /Movies/Create
        // This action shows the empty form to create a new movie.
        public IActionResult Create()
        {
            return View();
        }

        // POST: /Movies/Create
        // This action receives the form data and creates a new movie in the database.
        [HttpPost]
        [ValidateAntiForgeryToken] // This helps protect against CSRF attacks.
        public async Task<IActionResult> Create([Bind("Title,Genre,ReleaseDate,Rating")] Movie movie)
        {
            // If the form data is valid, add the movie to the database.
            if (ModelState.IsValid)
            {
                _context.Add(movie);
                await _context.SaveChangesAsync();
                // After saving, go back to the list of movies.
                return RedirectToAction(nameof(Index));
            }

            // If something is wrong, show the form again with validation messages.
            return View(movie);
        }

        // --------------------------------------------------------------------
        // EDIT (GET + POST)
        // --------------------------------------------------------------------

        // GET: /Movies/Edit/5
        // This action shows the form with the existing movie data so the user can edit it.
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies.FindAsync(id);
            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: /Movies/Edit/5
        // This action saves the changes to an existing movie.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,Title,Genre,ReleaseDate,Rating")] Movie movie)
        {
            // If the id in the URL does not match the movie id from the form, return 404.
            if (id != movie.Id)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                try
                {
                    // Mark the movie as modified and save changes.
                    _context.Update(movie);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    // If the movie no longer exists in the database, return 404.
                    if (!MovieExists(movie.Id))
                    {
                        return NotFound();
                    }
                    else
                    {
                        // If something else went wrong, throw again.
                        throw;
                    }
                }
                // After editing, go back to the movie list.
                return RedirectToAction(nameof(Index));
            }

            // If model is not valid, show the form again.
            return View(movie);
        }

        // --------------------------------------------------------------------
        // DELETE (GET + POST)
        // --------------------------------------------------------------------

        // GET: /Movies/Delete/5
        // This action shows a confirmation page before deleting a movie.
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var movie = await _context.Movies
                .FirstOrDefaultAsync(m => m.Id == id);

            if (movie == null)
            {
                return NotFound();
            }

            return View(movie);
        }

        // POST: /Movies/Delete/5
        // This action actually removes the movie from the database after confirmation.
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var movie = await _context.Movies.FindAsync(id);
            if (movie != null)
            {
                _context.Movies.Remove(movie);
                await _context.SaveChangesAsync();
            }

            // After deleting, go back to the list.
            return RedirectToAction(nameof(Index));
        }

        // --------------------------------------------------------------------
        // HELPER METHOD
        // --------------------------------------------------------------------

        // This small helper checks if a movie with a given Id exists in the database.
        private bool MovieExists(int id)
        {
            return _context.Movies.Any(e => e.Id == id);
        }
    }
}
