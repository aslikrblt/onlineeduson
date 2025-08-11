using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using OnlineEdu.DataAccess.Abstract;
using OnlineEdu.DataAccess.Context;
using OnlineEdu.DataAccess.Repositories;
using OnlineEdu.Entity.Entities;

namespace OnlineEdu.DataAccess.Concrete
{
    public class CourseRepository : GenericRepository<Course>, ICourseRepository
    {
        public CourseRepository(OnlineEduContext context) : base(context)
        {
        }

        public void DontShowOnHome(int id)
        {
            Console.WriteLine($"Gelen id: {id}");
            var value = _context.Courses.Find(id);
            if (value == null)
            {
                // Hatalı id için uygun işlem yapılmalı
                throw new Exception($"Course with id {id} not found.");
            }

            value.IsShown = false;
            _context.SaveChanges();
        }

        public List<Course> GetAllCoursesWithCategories()
        {
            return _context.Courses.Include(x => x.CourseCategory).ToList();
        }

        public List<Course> GetAllCoursesWithCategories(Expression<Func<Course, bool>> filter = null)
        {
            IQueryable<Course> values = _context.Courses.Include(x => x.CourseCategory).Include(x => x.AppUser).AsQueryable();
            if(filter != null)
            {
                values = values.Where(filter);
            }
            return values.ToList();
        }

        public List<Course> GetCoursesByTeacherId(int id)
        {
            return _context.Courses.Include(x => x.CourseCategory).Where(x => x.AppUserId == id).ToList();
        }

        public void ShowOnHome(int id)
        {
            var value = _context.Courses.Find(id);
            value.IsShown = true;
            _context.SaveChanges();
        }
    }
}
