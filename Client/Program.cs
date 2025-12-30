using Infrastructure.Data;

namespace Client
{
    internal class Program
    {
        static void Main(string[] args)
        {
            FileContext fileContext = new FileContext();
            
            foreach(var attendance in attendances)
            {
                Console.WriteLine($"{attendance.FullNameWithCode} {attendance.Email} {attendance.EnterDate} {attendance.ExitDate}");
            }
            
        }
    }
}
