 
using Entities;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace SylabuseWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        // GET: api/<SubjectController>
        [HttpGet]
        public IEnumerable<Subject > Get()
        {
            try
            {
                using DAL.SylabusDBContext ctx = new();
                return ctx.Subjects .ToList();
            }
            catch
            {
                throw new Exception("לא ניתן לגשת למסד הנתונים");
            }
            ;
        }

        // GET api/<SubjectController>/5
        [HttpGet("{id}")]
        public string Get(int id)
        {
            return "value";
        }

        // POST api/<SubjectController>
        [HttpPost]
        public bool Post([FromBody] Subject  value)
        {
            try
            {
                using DAL.SylabusDBContext ctx = new();
                ctx.Subjects .Add(value);
                ctx.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
            ;

        }

        // PUT api/<SubjectController>/5
        [HttpPut("{id}")]
        public void Put(int id, [FromBody] string value)
        {
        }

        // DELETE api/<SubjectController>/5
        [HttpDelete("{id}")]
        public void Delete(int id)
        {
        }
    }
}
