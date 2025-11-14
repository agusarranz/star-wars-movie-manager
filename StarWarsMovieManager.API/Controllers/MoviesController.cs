using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StarWarsMovieManager.Domain.Entities;
using StarWarsMovieManager.Domain.Enums;
using StarWarsMovieManager.Domain.Interfaces;
using System.Net.Http;
using System.Text.Json;

namespace StarWarsMovieManager.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class MoviesController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly HttpClient _httpClient;

        public MoviesController(IUnitOfWork unitOfWork, HttpClient httpClient)
        {
            _unitOfWork = unitOfWork;
            _httpClient = httpClient;
        }

        // Público: cualquiera puede ver películas
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var movies = await _unitOfWork.Movies.GetAllAsync();
            return Ok(movies);
        }

        // Protegido: solo usuarios logueados pueden ver detalles
        [Authorize(Roles = "Regular,Administrator")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var movie = await _unitOfWork.Movies.GetByIdAsync(id);
            if (movie == null) return NotFound();
            return Ok(movie);
        }

        // Admin: solo administradores pueden crear
        [Authorize(Roles = "Administrator")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Movie movie)
        {
            await _unitOfWork.Movies.AddAsync(movie);
            await _unitOfWork.CompleteAsync();
            return CreatedAtAction(nameof(GetById), new { id = movie.Id }, movie);
        }

        // Endpoint para sincronizar con SWAPI (solo Admin)
        [Authorize(Roles = "Administrator")]
        [HttpPost("sync-from-swapi")]
        public async Task<IActionResult> SyncFromSwapi()
        {
            var response = await _httpClient.GetAsync("https://www.swapi.tech/api/films");
            if (!response.IsSuccessStatusCode) return StatusCode(500, "Error al conectar con SWAPI");

            var json = await response.Content.ReadAsStringAsync();
            var result = JsonSerializer.Deserialize<SwapiResponse>(json);

            foreach (var film in result.result.properties)
            {
                var existing = await _unitOfWork.Movies.GetByEpisodeIdAsync(film.episode_id);
                if (existing == null)
                {
                    var movie = new Movie(film.title, film.director, film.episode_id, DateTime.Parse(film.release_date));
                    await _unitOfWork.Movies.AddAsync(movie);
                }
            }

            await _unitOfWork.CompleteAsync();
            return Ok(new { message = "✅ Películas sincronizadas desde SWAPI" });
        }
    }

    // Clase temporal para deserializar SWAPI
    public class SwapiResponse
    {
        public SwapiFilm[] result { get; set; }
    }

    public class SwapiFilm
    {
        public SwapiProperties properties { get; set; }
    }

    public class SwapiProperties
    {
        public string title { get; set; }
        public string director { get; set; }
        public int episode_id { get; set; }
        public string release_date { get; set; }
    }
}