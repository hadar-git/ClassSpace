using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTO;

namespace BLL.Services
{
    public interface ILessonService
    {
        Task<List<LessonDto>> GetLessonsAsync();
        Task<LessonDto?> GetLessonAsync(int id);
        Task<LessonDto> AddLessonAsync(LessonPostDto lessonDto);
        Task<bool> UpdateLessonAsync(int id, LessonPostDto lessonDto);
        Task<bool> DeleteLessonAsync(int id);
    }
}