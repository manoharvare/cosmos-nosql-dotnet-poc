using Microsoft.AspNetCore.Mvc;
using CosmosSample.Repository;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly ICosmosRepository<Course> _repository;

    public CourseController(CosmosDbService service)
    {
        _repository = service.GetRepository<Course>("Courses");
    }

    [HttpPost]
    public async Task<IActionResult> Add(Course c)
    {
        await _repository.AddItemAsync(c);
        return Ok("Course Added");
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _repository.GetItemsAsync());
}
