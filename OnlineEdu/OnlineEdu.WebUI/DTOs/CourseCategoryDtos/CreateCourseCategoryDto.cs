using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineEdu.WebUI.DTOs.CourseCategoryDtos
{
    public class CreateCourseCategoryDto
    {
        public required string Name { get; set; }
        public required string Icon { get; set; }
        public required string Description { get; set; }
        public bool IsShown { get; set; }
    }
}
