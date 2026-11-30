using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace RefugiAnimals;
[ApiController]
[Route("api/animals")]
public class AnimalController: ControllerBase
{
    private RefugiContext _context;
    private readonly AnimalService _animalService;
    public AnimalController(AnimalService animalService)   // no hi ha @Autowired:
    {                                                                // s'injecta pel constructor
        _animalService = animalService;
    }
    [HttpGet]                                     // GET /api/professors/3
    public async Task<IActionResult> GetAnimals()
    {
        List<Animal> llista = await _context.Animal.ToListAsync();
        return new OkObjectResult(llista);
    }
    [HttpGet("{id}")]                                   // GET /api/professors/3
    public async Task<IActionResult> GetAnimal(int id)
    {
        return await _animalService.GetAnimal(id);
    }
    [HttpGet("disponibles/{especie}")]                                   // GET /api/professors/3
    public async Task<IActionResult> GetAnimalEspecieTask(Especie especie)
    {
        return await _animalService.GetDisponibles(especie);
    }
    [HttpGet("xip/{codi}")]                                   // GET /api/professors/3
    public async Task<IActionResult> GetAnimalXip(string codi)
    {
        return await _animalService.CercaPerXip(codi);
    }


}