using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClassSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private ILessonService lessonService;

        public LessonController(ILessonService lessonService)
        {
            this.lessonService = lessonService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LessonDto>>> Get()
        {
            return Ok(await lessonService.GetLessonsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LessonDto>> Get(int id)
        {
            var lesson = await lessonService.GetLessonAsync(id);
            if (lesson == null)
                return NotFound();
            return Ok(lesson);
        }

        [HttpPost]
        public async Task<ActionResult<LessonDto>> Post([FromBody] LessonPostDto lessonDto)
        {
            var created = await lessonService.AddLessonAsync(lessonDto);
            return CreatedAtAction(nameof(Get), new { id = created.LessonId }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] LessonPostDto lessonDto)
        {
            var updated = await lessonService.UpdateLessonAsync(id, lessonDto);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await lessonService.DeleteLessonAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}