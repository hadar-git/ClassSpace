using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using DTO;

namespace BLL.Services
{
    public interface ISubjectService
    {
        Task<List<SubjectDto>> GetSubjectsAsync();
        Task<SubjectDto?> GetSubjectAsync(int id);
        Task<SubjectDto> AddSubjectAsync(SubjectDto subjectDto);
        Task<bool> UpdateSubjectAsync(int id, SubjectDto subjectDto);
        Task<bool> DeleteSubjectAsync(int id);
    }
}