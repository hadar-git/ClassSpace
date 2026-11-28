using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClassSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StudyUnitController : ControllerBase
    {
        private readonly IStudyUnitService _studyUnitService;

        public StudyUnitController(IStudyUnitService studyUnitService)
        {
            _studyUnitService = studyUnitService;
        }

        [HttpGet]
        public async Task<ActionResult<List<StudyUnitDto>>> Get()
        {
            return Ok(await _studyUnitService.GetStudyUnitsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<StudyUnitDto>> Get(int id)
        {
            var unit = await _studyUnitService.GetStudyUnitAsync(id);
            if (unit == null)
                return NotFound();
            return Ok(unit);
        }

        [HttpGet("subject/{subjectId}")]
        public async Task<ActionResult<List<StudyUnitDto>>> GetBySubject(int subjectId)
        {
            return Ok(await _studyUnitService.GetStudyUnitsBySubjectAsync(subjectId));
        }

        [HttpPost]
        public async Task<ActionResult<StudyUnitDto>> Post([FromBody] StudyUnitPostDto studyUnitDto)
        {
            var created = await _studyUnitService.AddStudyUnitAsync(studyUnitDto);
            return CreatedAtAction(nameof(Get), new { id = created.UnitId }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] StudyUnitUpdateDto studyUnitDto)
        {
            var updated = await _studyUnitService.UpdateStudyUnitAsync(id, studyUnitDto);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _studyUnitService.DeleteStudyUnitAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}