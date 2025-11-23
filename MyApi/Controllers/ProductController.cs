using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;

namespace MyApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        List<string> add;
        [HttpGet]
        [Route("/")]
        [Route("/api/product/Get")]

        public IActionResult Get([FromQuery] string Name)
        {
            if (add == null)
            {
                add = new List<string>();
            }
            add.Add("Sakthivel");
            add.Add("Logesh");
            add.Add("Sudhin");
            add.Add("Yugi");
            add.Add("Harish");
            add.Add(Name);




            return Ok(add);
        }

    }
}
