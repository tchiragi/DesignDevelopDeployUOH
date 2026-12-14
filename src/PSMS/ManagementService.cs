namespace PSMS;

public sealed class ManagementService(AppData data)
{
    private readonly AppData _data = data;

    public Student AddStudent(string name, string email, string supervisorId)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Student name is required.");
        if (!_data.Supervisors.Any(s => s.Id == supervisorId)) throw new ArgumentException("Supervisor not found.");
        var student = new Student { Name = name.Trim(), Email = email.Trim(), SupervisorId = supervisorId };
        _data.Students.Add(student);
        return student;
    }

    public CheckIn SubmitCheckIn(string studentId, int progress, string feeling, string notes)
    {
        if (!_data.Students.Any(s => s.Id == studentId)) throw new ArgumentException("Student not found.");
        if (progress is < 0 or > 100) throw new ArgumentOutOfRangeException(nameof(progress), "Progress must be between 0 and 100.");
        if (string.IsNullOrWhiteSpace(feeling)) throw new ArgumentException("Please describe how you are feeling.");
        var checkIn = new CheckIn { StudentId = studentId, Progress = progress, Feeling = feeling.Trim(), Notes = notes.Trim() };
        _data.CheckIns.Add(checkIn);
        return checkIn;
    }

    public Meeting BookMeeting(string studentId, string supervisorId, DateTime when, string requestedBy, string purpose)
    {
        var student = _data.Students.FirstOrDefault(s => s.Id == studentId)
            ?? throw new ArgumentException("Student not found.");
        if (student.SupervisorId != supervisorId) throw new ArgumentException("This student is not assigned to that supervisor.");
        if (when <= DateTime.Now) throw new ArgumentException("Meeting must be scheduled in the future.");
        if (string.IsNullOrWhiteSpace(purpose)) throw new ArgumentException("Meeting purpose is required.");
        var meeting = new Meeting { StudentId = studentId, SupervisorId = supervisorId, ScheduledAt = when,
            RequestedBy = requestedBy, Purpose = purpose.Trim() };
        _data.Meetings.Add(meeting);
        return meeting;
    }

    public IReadOnlyList<Student> StudentsForSupervisor(string supervisorId) =>
        _data.Students.Where(s => s.SupervisorId == supervisorId).ToList();

    public IReadOnlyList<CheckIn> CheckInsForStudent(string studentId) =>
        _data.CheckIns.Where(c => c.StudentId == studentId).OrderByDescending(c => c.SubmittedAt).ToList();

    public IReadOnlyList<Meeting> MeetingsForStudent(string studentId) =>
        _data.Meetings.Where(m => m.StudentId == studentId).OrderBy(m => m.ScheduledAt).ToList();

    public IReadOnlyList<Student> AllStudents() => _data.Students;
    public IReadOnlyList<Supervisor> AllSupervisors() => _data.Supervisors;
    public IReadOnlyList<Meeting> AllMeetings() => _data.Meetings.OrderBy(m => m.ScheduledAt).ToList();
    public IReadOnlyList<CheckIn> AllCheckIns() => _data.CheckIns.OrderByDescending(c => c.SubmittedAt).ToList();
}
