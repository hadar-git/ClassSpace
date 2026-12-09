using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TeacherSubjectDto
    {
        public int TeacherSubjectId { get; set; }
        public int TeacherID { get; set; }
        public int SubjectID { get; set; }
        public int LessonID { get; set; }
        public string TeacherFullName { get; set; }
        public string SubjectSubjectName { get; set; }
        public string LessonLessonName { get; set; }
    }
}