using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/resolutions")]
public class ResolutionsController : ControllerBase
{
    [HttpGet]
    public IActionResult GetAll()
    {
        return Ok(ResolutionStore.Items);
    }
    [HttpGet("{id}")]
    public IActionResult GetById(int id)
    {
        var item = ResolutionStore.Items.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();
        return Ok(item);
    }
    [HttpPost]
    public IActionResult Create(Resolution r)
    {
        r.Id = ResolutionStore.Items.Count + 1;
        r.IsDone = false;
        ResolutionStore.Items.Add(r);
        return Ok(r);
    }
    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
        var item = ResolutionStore.Items.FirstOrDefault(x => x.Id == id);
        if (item == null) return NotFound();
        ResolutionStore.Items.Remove(item);
        return NoContent();
    }
}



