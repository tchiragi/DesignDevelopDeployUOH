namespace PSMS;

public sealed class Student
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
    public string SupervisorId { get; set; } = "";
}

public sealed class Supervisor
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string Name { get; set; } = "";
    public string Email { get; set; } = "";
}

public sealed class CheckIn
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string StudentId { get; set; } = "";
    public DateTime SubmittedAt { get; set; } = DateTime.UtcNow;
    public int Progress { get; set; }
    public string Feeling { get; set; } = "";
    public string Notes { get; set; } = "";
}

public sealed class Meeting
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string StudentId { get; set; } = "";
    public string SupervisorId { get; set; } = "";
    public DateTime ScheduledAt { get; set; }
    public string RequestedBy { get; set; } = "";
    public string Purpose { get; set; } = "";
}

public sealed class AppData
{
    public List<Student> Students { get; set; } = [];
    public List<Supervisor> Supervisors { get; set; } = [];
    public List<CheckIn> CheckIns { get; set; } = [];
    public List<Meeting> Meetings { get; set; } = [];
}
