using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DTO
{
    public class TeacherSubjectPostDto
    {
        public int TeacherID { get; set; }
        public int SubjectID { get; set; }
        public int LessonID { get; set; }
    }
}