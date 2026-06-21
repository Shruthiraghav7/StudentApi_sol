using Microsoft.EntityFrameworkCore;
using StudentApi.Data;
using StudentApi.Models;

namespace StudentApi.Repositories
{
    public class StudentRepository:IStudentRepository
    {
        private readonly AppDbContext _context;
        public StudentRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Student>> GetAllAsync(int pageNumber, int pageSize, string? search, string? department, string? sortBy)
        {
            var query = _context.students.AsQueryable();

            //serach by name
            if(!string.IsNullOrEmpty(search))
            {
                query=  query.Where(a=>a.Name.Contains(search));
            }

            // Filter by Department
            if (!string.IsNullOrEmpty(department))
            {
                query =  query.Where(s => s.Department == department);
            }

            //sorting
            if(!string.IsNullOrEmpty(sortBy))
            {
                if((sortBy).ToLower()=="name")
                {
                    query =query.OrderBy(s => s.Name);
                }
                else if(sortBy.ToLower()=="age")
                {
                    query=  query.OrderBy(s => s.Age);
                }
            }

            //pagination
            return await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }
        public async Task<Student> GetByIdAsync(int id)
            => await _context.students.FindAsync(id);
        public async Task AddAsync(Student student)
            => await _context.students.AddAsync(student);
        public void Update(Student student)
            => _context.students.Update(student);
        public void Delete(Student student)
            => _context.students.Remove(student);
        public async Task SaveAsync()
            => await _context.SaveChangesAsync();
    }
}
