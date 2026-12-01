using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MyFirstRESTProject;
using MyFirstRESTProject.DataStumilation;
using MyFirstRESTProject.Model;
namespace MyFirstRESTProject.Controllers
{
    [Route("api/MyFirstAPI")]
    [ApiController]
    public class MyFirstAPIController : ControllerBase
    {

        [HttpGet]

        public ActionResult <IEnumerable<Students>> Getallstudent()
        {
            return Ok(StudentData.StudentList);
        }
    }
}
