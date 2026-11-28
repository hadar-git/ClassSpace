using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClassSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class LessonController : ControllerBase
    {
        private readonly ILessonService _lessonService;

        public LessonController(ILessonService lessonService)
        {
            _lessonService = lessonService;
        }

        [HttpGet]
        public async Task<ActionResult<List<LessonDto>>> Get()
        {
            return Ok(await _lessonService.GetLessonsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<LessonDto>> Get(int id)
        {
            var lesson = await _lessonService.GetLessonAsync(id);
            if (lesson == null)
                return NotFound();
            return Ok(lesson);
        }

        [HttpPost]
        public async Task<ActionResult<LessonDto>> Post([FromBody] LessonPostDto lessonDto)
        {
            var created = await _lessonService.AddLessonAsync(lessonDto);
            return CreatedAtAction(nameof(Get), new { id = created.LessonId }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] LessonPostDto lessonDto)
        {
            var updated = await _lessonService.UpdateLessonAsync(id, lessonDto);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _lessonService.DeleteLessonAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}