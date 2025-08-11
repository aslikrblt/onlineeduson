using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineEdu.DTO.DTOs.CourseDtos;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.DTO.DTOs.CourseRegisterDtos
{
    public class CreateCourseRegisterDto
    {
        public int AppUserId { get; set; }
        public int CourseId { get; set; }
    }
}
