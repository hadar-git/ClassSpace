using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClassSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeacherSubjectController : ControllerBase
    {
        private ITeacherSubjectService teacherSubjectService;

        public TeacherSubjectController(ITeacherSubjectService teacherSubjectService)
        {
            this.teacherSubjectService = teacherSubjectService;
        }

        [HttpGet]
        public async Task<ActionResult<List<TeacherSubjectDto>>> Get()
        {
            return Ok(await teacherSubjectService.GetTeacherSubjectsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TeacherSubjectDto>> Get(int id)
        {
            var ts = await teacherSubjectService.GetTeacherSubjectAsync(id);
            if (ts == null)
                return NotFound();
            return Ok(ts);
        }

        [HttpGet("teacher/{teacherId}")]
        public async Task<ActionResult<List<TeacherSubjectDto>>> GetByTeacher(int teacherId)
        {
            return Ok(await teacherSubjectService.GetByTeacherAsync(teacherId));
        }

        [HttpGet("lesson/{lessonId}")]
        public async Task<ActionResult<List<TeacherSubjectDto>>> GetByLesson(int lessonId)
        {
            return Ok(await teacherSubjectService.GetByLessonAsync(lessonId));
        }

        [HttpPost]
        public async Task<ActionResult<TeacherSubjectDto>> Post([FromBody] TeacherSubjectPostDto teacherSubjectDto)
        {
            var created = await teacherSubjectService.AddTeacherSubjectAsync(teacherSubjectDto);
            return CreatedAtAction(nameof(Get), new { id = created.TeacherSubjectId }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] TeacherSubjectUpdateDto teacherSubjectDto)
        {
            var updated = await teacherSubjectService.UpdateTeacherSubjectAsync(id, teacherSubjectDto);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await teacherSubjectService.DeleteTeacherSubjectAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}