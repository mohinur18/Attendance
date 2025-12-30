namespace Domain
{
    public class ExternalAttendance
    {
        public string FullNameWithCode { get; set; }
        public string Email { get; set; }
        public DateTime EnterDate { get; set; }
        public DateTime ExitDate { get; set; }
        public int Duration { get; set; }
        public bool IsHost { get; set; }
        public bool IsWaiting { get; set; }
    }
}
