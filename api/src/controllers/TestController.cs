

using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]

public class TestController : ControllerBase
{
    public TestController()
    {
        
    }
    [HttpGet]
    public string Get()
    {
        return "okay";
    }

}