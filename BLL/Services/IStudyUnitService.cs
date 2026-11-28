using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTO;

namespace BLL.Services
{
    public interface IStudyUnitService
    {
        Task<List<StudyUnitDto>> GetStudyUnitsAsync();
        Task<StudyUnitDto?> GetStudyUnitAsync(int id);
        Task<StudyUnitDto> AddStudyUnitAsync(StudyUnitPostDto studyUnitDto);
        Task<bool> UpdateStudyUnitAsync(int id, StudyUnitUpdateDto studyUnitDto);
        Task<bool> DeleteStudyUnitAsync(int id);
        Task<List<StudyUnitDto>> GetStudyUnitsBySubjectAsync(int subjectId);
    }
}