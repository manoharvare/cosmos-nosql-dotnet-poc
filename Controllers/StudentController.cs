using Microsoft.AspNetCore.Mvc;
using CosmosSample.Repository;


[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly ICosmosRepository<Student> _repository;

    public StudentController(CosmosDbService service)
    {
        _repository = service.GetRepository<Student>("Students");
    }

    [HttpPost]
    public async Task<IActionResult> Add(Student s)
    {
        await _repository.AddItemAsync(s);
        return Ok("Student Added");
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _repository.GetItemsAsync());
}
