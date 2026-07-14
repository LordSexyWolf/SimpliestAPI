using Microsoft.AspNetCore.Mvc;

namespace SimpliestAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DataController : ControllerBase
    {
        [HttpGet("RetreiveData/{id}")]
        public string Get(int id)
        {
            return id switch
            {
                1 => "Data for ID 1",
                2 => "Data for ID 2",
                _ => throw new NotSupportedException("Invalid ID")
            };
        }

        public string Post(PersonalProfileDto personalProfile)
        {
            //saveToDb
            return personalProfile.Name;
        }
        public class PersonalProfileDto
        {
            public string Name { get; set; }
            public string LastName { get; set; }
        }
    }
}
