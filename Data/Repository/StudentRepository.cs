using College_App.Data.DbContexts;
using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace College_App.Data.Repository
{
    public class StudentRepository : CollegeRepository<Students>, IStudentRepository
    {
        private readonly StudentDbContext _dbContext;
        public StudentRepository(StudentDbContext dbContext) : base(dbContext) 
        {
            _dbContext = dbContext;
        }

        public async Task<List<Students>> GetStudentByFeeStatus(int feeStatus)
        {
            //write code to return the getstudentbyfeestatus

            return null;
        }
    }
}








//public async Task<int> CreateAsync(Students student)
//{
//    if (string.IsNullOrWhiteSpace(student.Name))
//    {
//        throw new Exception("Student name is NULL");
//    }

//    _dbContext.Students.Add(student);
//    await _dbContext.SaveChangesAsync();
//    return student.Id;
//}

//public async Task<bool> DeleteAsync(int id)
//{
//    var student = await _dbContext.Students.Where(student => student.Id == id).FirstOrDefaultAsync();
//    if (student == null)

//        throw new ArgumentNullException($"No student founf with id {id}");


//    _dbContext.Students.Remove(student);
//    await _dbContext.SaveChangesAsync();
//    return true;
//}

//public async Task<List<Students>> GetAllAsync()
//{
//    return await _dbContext.Students.ToListAsync();
//}

//public async Task<Students> GetByIdAsync(int id, bool useNoTracking = false)
//{
//    if (useNoTracking)
//        return await _dbContext.Students.AsNoTracking().Where(student => student.Id == id).FirstOrDefaultAsync();

//    else
//        return await _dbContext.Students.Where(student => student.Id == id).FirstOrDefaultAsync();


//}

//public async Task<Students> GetByNameAsync(string name)
//{

//    var student = await _dbContext.Students.Where(student => student.Name == name).FirstOrDefaultAsync();
//    return student;
//}

//public async Task<int> UpdateAsync(Students student)
//{
//    var studentUpdate = await _dbContext.Students.Where(s => s.Id == student.Id).FirstOrDefaultAsync();
//    if (studentUpdate == null)

//        throw new ArgumentNullException($"No student founf with id {student.Id}");


//    studentUpdate.Name = student.Name;
//    studentUpdate.Email = student.Email;
//    studentUpdate.Address = student.Address;

//    await _dbContext.SaveChangesAsync();
//    return student.Id;

//}
