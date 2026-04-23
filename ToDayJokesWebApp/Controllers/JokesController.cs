using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ToDayJokesWebApp.Data;
using ToDayJokesWebApp.Models;

namespace ToDayJokesWebApp.Controllers
{
    public class JokesController : Controller
    {


        private readonly ApplicationDbContext _context;

        public JokesController(ApplicationDbContext context)
        {
            _context = context;

        }

        // GET: Jokes
        public async Task<IActionResult> Index()
        {
            var jokes = await _context.Jokes.ToListAsync();
            return View(jokes);
        }

        // GET: Search Page
        public IActionResult SearchFor()
        {
            return View();
        }

        // POST: Search Results
        [HttpPost]
        public async Task<IActionResult> SearchResults(string SearchPhrase)
        {
            if (string.IsNullOrEmpty(SearchPhrase))
            {
                return RedirectToAction(nameof(Index));
            }

            var results = await _context.Jokes
                .Where(j => j.JokeQuestion.Contains(SearchPhrase))
                .ToListAsync();

            return View("Index", results);
        }

        // Profile
        [Authorize]
        public IActionResult Profile()
        {
            var email = User.Identity.Name;
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            ViewBag.Email = email;
            ViewBag.UserId = userId;

            return View();
        }

        // Like Joke
        [HttpPost]
        public async Task<IActionResult> Like(int id)
        {
            var joke = await _context.Jokes.FindAsync(id);

            if (joke == null)
            {
                return NotFound();
            }

            joke.Likes++;
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }

        // GET: Details
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var joke = await _context.Jokes
                .Include(j => j.Comments)
                .FirstOrDefaultAsync(j => j.Id == id);

            if (joke == null)
            {
                return NotFound();
            }

            return View(joke);
        }

        // Add Comment
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> AddComment(int jokeId, string content)
        {
            if (string.IsNullOrWhiteSpace(content))
                return RedirectToAction("Details", new { id = jokeId });

            var comment = new Comment
            {
                Content = content,
                JokeId = jokeId
            };

            _context.Comments.Add(comment);
            await _context.SaveChangesAsync();

            return RedirectToAction("Details", new { id = jokeId });
        }

        // GET: Create
        [Authorize]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("Id,JokeQuestion,JokeAnswer")] Jokes joke)
        {
            // 🔥 تجاهل الـ validation مؤقتاً
            _context.Jokes.Add(joke);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }



        // GET: Edit
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
                return NotFound();

            var joke = await _context.Jokes.FindAsync(id);
            if (joke == null)
                return NotFound();

            return View(joke);
        }

        // POST: Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("Id,JokeQuestion,JokeAnswer")] Jokes joke)
        {
            if (id != joke.Id)
                return NotFound();

            if (ModelState.IsValid)
            {
                try
                {
                    _context.Update(joke);
                    await _context.SaveChangesAsync();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!JokesExists(joke.Id))
                        return NotFound();
                    else
                        throw;
                }

                return RedirectToAction(nameof(Index));
            }

            return View(joke);
        }

        // GET: Delete
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
                return NotFound();

            var joke = await _context.Jokes
                .FirstOrDefaultAsync(m => m.Id == id);

            if (joke == null)
                return NotFound();

            return View(joke);
        }

        // POST: Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var joke = await _context.Jokes.FindAsync(id);

            if (joke != null)
            {
                _context.Jokes.Remove(joke);
                await _context.SaveChangesAsync();
            }

            return RedirectToAction(nameof(Index));
        }

        private bool JokesExists(int id)
        {
            return _context.Jokes.Any(e => e.Id == id);
        }
    }
}