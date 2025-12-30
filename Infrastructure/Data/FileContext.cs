using Domain;
using OfficeOpenXml;

namespace Infrastructure.Data
{
    public class FileContext
    {
        public List<ExternalAttendance> GetAllExternalAttendance(string path)
        {
            var fileInfo = new FileInfo(path);
            using (var package = new ExcelPackage(fileInfo))
            {
                var sheet = package.Workbook.Worksheets["Sheet1"];
                int length = sheet.Dimension.Rows;
                List<ExternalAttendance> result = new List<ExternalAttendance>();
                for(int i = 2; i < length; i++)
                {
                    ExternalAttendance attendance = new ExternalAttendance();
                    attendance.FullNameWithCode = sheet.Cells[i, 1].Value?.ToString();
                    attendance.Email = sheet.Cells[i, 2].Value?.ToString();
                    attendance.EnterDate = DateTime.Parse(sheet.Cells[i, 3].Value.ToString());
                    attendance.ExitDate = DateTime.Parse(sheet.Cells[i,4].Value.ToString());
                    attendance.Duration = int.Parse(sheet.Cells[i,5].Value.ToString());
                    string hostValue = sheet.Cells[i, 6].Value.ToString();
                    attendance.IsHost = hostValue.ToLower() == "да";
                    string waitingValue = sheet.Cells[i, 7].Value.ToString();
                    attendance.IsWaiting = waitingValue.ToLower() == "да";
                    result.Add(attendance);
                }
                return result;
            }
        }
    }
}
