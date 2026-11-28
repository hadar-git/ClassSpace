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
    public class LessonService : ILessonService
    {
        private ILessonRepository lessonRepository;
        private IMapper mapper;

        public LessonService(ILessonRepository lessonRepository, IMapper mapper)
        {
            this.lessonRepository = lessonRepository;
            this.mapper = mapper;
        }

        public async Task<List<LessonDto>> GetLessonsAsync()
        {
            List<Lesson> lessons = await lessonRepository.GetLessonsAsync();
            return mapper.Map<List<LessonDto>>(lessons);
        }

        public async Task<LessonDto?> GetLessonAsync(int id)
        {
            Lesson lesson = await lessonRepository.GetLessonAsync(id);
            if (lesson == null)
                return null;
            return mapper.Map<LessonDto>(lesson);
        }

        public async Task<LessonDto> AddLessonAsync(LessonPostDto lessonDto)
        {
            Lesson lesson = mapper.Map<Lesson>(lessonDto);
            await lessonRepository.AddLessonAsync(lesson);
            return mapper.Map<LessonDto>(lesson);
        }

        public async Task<bool> UpdateLessonAsync(int id, LessonPostDto lessonDto)
        {
            Lesson lesson = await lessonRepository.GetLessonAsync(id);
            if (lesson == null)
                return false;
            mapper.Map(lessonDto, lesson);
            await lessonRepository.UpdateLessonAsync(lesson);
            return true;
        }

        public async Task<bool> DeleteLessonAsync(int id)
        {
            return await lessonRepository.DeleteLessonAsync(id);
        }
    }
}