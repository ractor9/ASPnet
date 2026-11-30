using Microsoft.AspNetCore.Mvc;

namespace RefugiAnimals;

[ApiController]
[Route("api/adoptants")]
public class AdoptantController
{
    private RefugiContext _context;
    private readonly AnimalService _adoptantService;
    public AdoptantController(AnimalService adoptantService)   // no hi ha @Autowired:
    {                                                                // s'injecta pel constructor
        _adoptantService = adoptantService;
    }
    [HttpGet("{DNI}/animals")]                                     // GET /api/professors/3
    public async Task<IActionResult> GetAnimals(string DNI)
    {
        return await _adoptantService.GetAnimals(DNI);
    }
}