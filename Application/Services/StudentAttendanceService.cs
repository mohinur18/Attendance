using Domain;
using Infrastructure;
using Infrastructure.Data;

namespace Application.Services
{
    public class StudentAttendanceService
    {
        private readonly DbContext dbContext;
        private readonly FileContext fileContext;
        public StudentAttendanceService()
        {
            dbContext = new DbContext();
            fileContext = new FileContext();
        }

        public void ExtractStudentAttendance()
        {
            var attendances = fileContext.GetAllExternalAttendance(path: @"D:\Microsoft\OneDrive\Desktop\fixed_attendance.xlsx");
            foreach (var attendance in attendances)
            {
                var student = new Student();
                string[] info = attendance.FullNameWithCode.Split(" ");
                if (info.Length > 0)
                {
                    student.FirstName = info[0];
                }
                if (info.Length > 1)
                {
                    student.LastName = info[1];
                }
                if (info.Length > 2)
                {
                    student.Code = info[2];
                }
                student.Email = attendance.Email;

                dbContext.Students.Add(student);
            }
        }
    }
}
