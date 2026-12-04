using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using DAL.Data;
using DAL.Repositories;
using DTO;

namespace BLL.Services
{
    public class TeacherSubjectService : ITeacherSubjectService
    {
        private ITeacherSubjectRepository teacherSubjectRepository;
        private IMapper mapper;

        public TeacherSubjectService(ITeacherSubjectRepository teacherSubjectRepository, IMapper mapper)
        {
            this.teacherSubjectRepository = teacherSubjectRepository;
            this.mapper = mapper;
        }

        public async Task<List<TeacherSubjectDto>> GetTeacherSubjectsAsync()
        {
            List<TeacherSubject> list = await teacherSubjectRepository.GetTeacherSubjectsAsync();
            return mapper.Map<List<TeacherSubjectDto>>(list);
        }

        public async Task<TeacherSubjectDto?> GetTeacherSubjectAsync(int id)
        {
            TeacherSubject ts = await teacherSubjectRepository.GetTeacherSubjectAsync(id);
            if (ts == null)
                return null;
            return mapper.Map<TeacherSubjectDto>(ts);
        }

        public async Task<TeacherSubjectDto> AddTeacherSubjectAsync(TeacherSubjectPostDto teacherSubjectDto)
        {
            TeacherSubject ts = mapper.Map<TeacherSubject>(teacherSubjectDto);
            await teacherSubjectRepository.AddTeacherSubjectAsync(ts);
            return mapper.Map<TeacherSubjectDto>(ts);
        }

        public async Task<bool> UpdateTeacherSubjectAsync(int id, TeacherSubjectUpdateDto teacherSubjectDto)
        {
            TeacherSubject ts = await teacherSubjectRepository.GetTeacherSubjectAsync(id);
            if (ts == null)
                return false;
            mapper.Map(teacherSubjectDto, ts);
            await teacherSubjectRepository.UpdateTeacherSubjectAsync(ts);
            return true;
        }

        public async Task<bool> DeleteTeacherSubjectAsync(int id)
        {
            return await teacherSubjectRepository.DeleteTeacherSubjectAsync(id);
        }

        public async Task<List<TeacherSubjectDto>> GetByTeacherAsync(int teacherId)
        {
            List<TeacherSubject> list = await teacherSubjectRepository.GetByTeacherAsync(teacherId);
            return mapper.Map<List<TeacherSubjectDto>>(list);
        }

        public async Task<List<TeacherSubjectDto>> GetByLessonAsync(int lessonId)
        {
            List<TeacherSubject> list = await teacherSubjectRepository.GetByLessonAsync(lessonId);
            return mapper.Map<List<TeacherSubjectDto>>(list);
        }
    }
}