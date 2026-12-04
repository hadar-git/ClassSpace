using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTO;

namespace BLL.Services
{
    public interface ITeacherSubjectService
    {
        Task<List<TeacherSubjectDto>> GetTeacherSubjectsAsync();
        Task<TeacherSubjectDto?> GetTeacherSubjectAsync(int id);
        Task<TeacherSubjectDto> AddTeacherSubjectAsync(TeacherSubjectPostDto teacherSubjectDto);
        Task<bool> UpdateTeacherSubjectAsync(int id, TeacherSubjectUpdateDto teacherSubjectDto);
        Task<bool> DeleteTeacherSubjectAsync(int id);
        Task<List<TeacherSubjectDto>> GetByTeacherAsync(int teacherId);
        Task<List<TeacherSubjectDto>> GetByLessonAsync(int lessonId);
    }
}