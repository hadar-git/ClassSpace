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
    public class StudyUnitService : IStudyUnitService
    {
        private IStudyUnitRepository studyUnitRepository;
        private IMapper mapper;

        public StudyUnitService(IStudyUnitRepository studyUnitRepository, IMapper mapper)
        {
            this.studyUnitRepository = studyUnitRepository;
            this.mapper = mapper;
        }

        public async Task<List<StudyUnitDto>> GetStudyUnitsAsync()
        {
            List<StudyUnit> units = await studyUnitRepository.GetStudyUnitsAsync();
            return mapper.Map<List<StudyUnitDto>>(units);
        }

        public async Task<StudyUnitDto?> GetStudyUnitAsync(int id)
        {
            StudyUnit unit = await studyUnitRepository.GetStudyUnitAsync(id);
            if (unit == null)
                return null;
            return mapper.Map<StudyUnitDto>(unit);
        }

        public async Task<StudyUnitDto> AddStudyUnitAsync(StudyUnitPostDto studyUnitDto)
        {
            StudyUnit unit = mapper.Map<StudyUnit>(studyUnitDto);
            await studyUnitRepository.AddStudyUnitAsync(unit);
            return mapper.Map<StudyUnitDto>(unit);
        }

        public async Task<bool> UpdateStudyUnitAsync(int id, StudyUnitUpdateDto studyUnitDto)
        {
            StudyUnit unit = await studyUnitRepository.GetStudyUnitAsync(id);
            if (unit == null)
                return false;
            mapper.Map(studyUnitDto, unit);
            await studyUnitRepository.UpdateStudyUnitAsync(unit);
            return true;
        }

        public async Task<bool> DeleteStudyUnitAsync(int id)
        {
            return await studyUnitRepository.DeleteStudyUnitAsync(id);
        }

        public async Task<List<StudyUnitDto>> GetStudyUnitsBySubjectAsync(int subjectId)
        {
            List<StudyUnit> units = await studyUnitRepository.GetStudyUnitsBySubjectAsync(subjectId);
            return mapper.Map<List<StudyUnitDto>>(units);
        }
    }
}