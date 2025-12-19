using Microsoft.AspNetCore.Mvc;

namespace Forum.API.Controllers;

public class HomeController : ApplicationController
{
    [HttpGet]
    public IActionResult Show()
    {
        return Ok(new { Message = "Hello world!" });
    }
}
