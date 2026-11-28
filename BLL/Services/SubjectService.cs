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
    public class SubjectService : ISubjectService
    {
        private ISubjectRepository subjectRepository;
        private IMapper mapper;

        public SubjectService(ISubjectRepository subjectRepository, IMapper mapper)
        {
            this.subjectRepository = subjectRepository;
            this.mapper = mapper;
        }

        public async Task<List<SubjectDto>> GetSubjectsAsync()
        {
            List<Subject> subjects = await subjectRepository.GetSubjectsAsync();
            return mapper.Map<List<SubjectDto>>(subjects);
        }

        public async Task<SubjectDto?> GetSubjectAsync(int id)
        {
            Subject subject = await subjectRepository.GetSubjectAsync(id);
            if (subject == null)
                return null;
            return mapper.Map<SubjectDto>(subject);
        }

        public async Task<SubjectDto> AddSubjectAsync(SubjectDto subjectDto)
        {
            Subject subject = mapper.Map<Subject>(subjectDto);
            subject.SubjectId = 0;
            await subjectRepository.AddSubjectAsync(subject);
            return mapper.Map<SubjectDto>(subject);
        }

        public async Task<bool> UpdateSubjectAsync(int id, SubjectDto subjectDto)
        {
            Subject subject = await subjectRepository.GetSubjectAsync(id);
            if (subject == null)
                return false;
            subject.SubjectName = subjectDto.SubjectName;
            await subjectRepository.UpdateSubjectAsync(subject);
            return true;
        }

        public async Task<bool> DeleteSubjectAsync(int id)
        {
            return await subjectRepository.DeleteSubjectAsync(id);
        }
    }
}