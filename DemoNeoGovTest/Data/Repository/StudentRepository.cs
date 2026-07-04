using Microsoft.EntityFrameworkCore;

namespace DemoNeoGovTest.Data.Repository
{
    public class StudentRepository : CollegeRepository<Student>, IStudentRepository
    {
        private readonly CollegeDBContext _dbContext;

        public StudentRepository(CollegeDBContext dbContext) : base(dbContext)
        {
            {
                _dbContext = dbContext;
            }
        }

        public Task<List<Student>> GetStudentsByFeeStatusAsync(int feeStatus)
        {
            //write code to return students based on fee status
            return null;
        }
    }
}
