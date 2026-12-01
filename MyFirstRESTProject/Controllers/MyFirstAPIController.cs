using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace MyFirstRESTProject.Controllers
{
    [Route("api/MyFirstAPIAPPPPPP")]
    [ApiController]
    public class MyFirstAPIController : ControllerBase
    {
        [HttpGet("MyName",Name = "Abu")]
        public string GetMyName()
        {
            return "My NAme Is Abubaker YImam";
        }

        [HttpGet("Your Name ")]
        public string GetYourName()
        {
            return "My NAme Is Hagdbbbbbbb YImam";
        }

        [HttpGet("{NUM1}/NUM2")]

        public int SumOf2(int n1, int n2) { 
        
        
            return n1 + n2;
        }
    }
}
