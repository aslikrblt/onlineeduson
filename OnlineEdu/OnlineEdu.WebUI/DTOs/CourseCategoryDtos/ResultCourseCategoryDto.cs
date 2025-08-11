using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OnlineEdu.WebUI.DTOs.CourseDtos;

namespace OnlineEdu.WebUI.DTOs.CourseCategoryDtos
{
    public class ResultCourseCategoryDto
    {
        public int CourseCategoryId { get; set; }
        public required string Name { get; set; }
        public required string Icon { get; set; }
        public required string Description { get; set; }
        public bool IsShown { get; set; }
        public required List<ResultCourseDto> Courses { get; set; } 
    }
}
