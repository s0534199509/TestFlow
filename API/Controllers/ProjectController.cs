using BL;
using Entities;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        // GET: api/<ProjectController>
        [HttpGet]
        public IEnumerable<Projects> Get()
        {
            return new  ProjectsBL().GetProjects();
        }

        // GET api/<ProjectController>/5
        [HttpGet("{id}")]
        public ActionResult<Projects> Get(int id)
        {
            try
            {
                var project = new ProjectsBL().GetProjectById(id);
                if (project == null)
                {
                    return NotFound($"Project with id {id} was not found.");
                }

                return Ok(project);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // POST api/<ProjectController>
        [HttpPost]
        public ActionResult<Projects> Post([FromBody] Projects project)
        {
            if (project == null)
            {
                return BadRequest("Project payload cannot be null.");
            }

            try
            {
                project.Id = 0;
                new ProjectsBL().AddProject(project);
                return CreatedAtAction(nameof(Get), new { id = project.Id }, project);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // PUT api/<ProjectController>/5
        [HttpPut("{id}")]
        public IActionResult Put(int id, [FromBody] Projects project)
        {
            if (id <= 0 || project == null)
            {
                return BadRequest("Invalid project id or payload.");
            }

            if (project.Id != 0 && project.Id != id)
            {
                return BadRequest("Route id and body id do not match.");
            }

            project.Id = id;

            try
            {
                var updated = new ProjectsBL().UpdateProject(project);
                if (!updated)
                {
                    return NotFound($"Project with id {id} was not found.");
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        // DELETE api/<ProjectController>/5
        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var deleted = new ProjectsBL().DeleteProject(id);
                if (!deleted)
                {
                    return NotFound($"Project with id {id} was not found.");
                }

                return NoContent();
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
