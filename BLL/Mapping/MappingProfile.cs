using AutoMapper;
using DAL.Data;
using DTO;

namespace BLL.Mapping
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Question, QuestionDto>();
            CreateMap<QuestionPostDto, Question>();
            CreateMap<QuestionUpdateDto, Question>();

            CreateMap<Vote, VoteDto>();
            CreateMap<VotePostDto, Vote>();

            CreateMap<Material, MaterialDto>();
            CreateMap<MaterialPostDto, Material>()
                .ForMember(dest => dest.FilePath, opt => opt.Ignore());
            CreateMap<MaterialUpdateDto, Material>();

            CreateMap<Assignment, AssignmentDto>();
            CreateMap<AssignmentPostDto, Assignment>();
            CreateMap<AssignmentUpdateDto, Assignment>();

            CreateMap<AssignmentUnit, AssignmentUnitDto>();
            CreateMap<AssignmentUnitPostDto, AssignmentUnit>();

            CreateMap<Lesson, LessonDto>();
            CreateMap<LessonPostDto, Lesson>();

            CreateMap<Subject, SubjectDto>();
            CreateMap<SubjectPostDto, Subject>();

            CreateMap<StudyUnit, StudyUnitDto>();
            CreateMap<StudyUnitPostDto, StudyUnit>();
            CreateMap<StudyUnitUpdateDto, StudyUnit>();

            CreateMap<TeacherSubject, TeacherSubjectDto>();
            CreateMap<TeacherSubjectPostDto, TeacherSubject>();
            CreateMap<TeacherSubjectUpdateDto, TeacherSubject>();

            CreateMap<User, UserDto>();
            CreateMap<UserPostDto, User>();
            CreateMap<UserUpdateDto, User>();
        }
    }
}