using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClassSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherSubjectController : ControllerBase
    {
        private readonly ITeacherSubjectService _teacherSubjectService;

        public TeacherSubjectController(ITeacherSubjectService teacherSubjectService)
        {
            _teacherSubjectService = teacherSubjectService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TeacherSubjectDto>>> Get()
        {
            return Ok(await _teacherSubjectService.GetTeacherSubjectsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TeacherSubjectDto>> Get(int id)
        {
            var ts = await _teacherSubjectService.GetTeacherSubjectAsync(id);
            if (ts == null)
                return NotFound();
            return Ok(ts);
        }

        [HttpGet("teacher/{teacherId}")]
        public async Task<ActionResult<List<TeacherSubjectDto>>> GetByTeacher(int teacherId)
        {
            return Ok(await _teacherSubjectService.GetByTeacherAsync(teacherId));
        }

        [HttpGet("lesson/{lessonId}")]
        public async Task<ActionResult<List<TeacherSubjectDto>>> GetByLesson(int lessonId)
        {
            return Ok(await _teacherSubjectService.GetByLessonAsync(lessonId));
        }

        [HttpPost]
        public async Task<ActionResult<TeacherSubjectDto>> Post([FromBody] TeacherSubjectPostDto teacherSubjectDto)
        {
            var created = await _teacherSubjectService.AddTeacherSubjectAsync(teacherSubjectDto);
            return CreatedAtAction(nameof(Get), new { id = created.TeacherSubjectId }, created);
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _teacherSubjectService.DeleteTeacherSubjectAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}