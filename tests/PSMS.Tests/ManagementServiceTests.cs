using PSMS;
using Xunit;

namespace PSMS.Tests;

public class ManagementServiceTests
{
    private static (AppData data, ManagementService service, Student student, Supervisor supervisor) Setup()
    {
        var data = new AppData();
        var supervisor = new Supervisor { Name = "Alex", Email = "alex@test.com" };
        var student = new Student { Name = "Jamie", Email = "jamie@test.com", SupervisorId = supervisor.Id };
        data.Supervisors.Add(supervisor); data.Students.Add(student);
        return (data, new ManagementService(data), student, supervisor);
    }

    [Fact]
    public void SubmitCheckIn_ValidData_IsStored()
    {
        var (data, service, student, _) = Setup();
        var result = service.SubmitCheckIn(student.Id, 65, "Okay", "Keeping up");
        Assert.Single(data.CheckIns);
        Assert.Equal(65, result.Progress);
    }

    [Fact]
    public void SubmitCheckIn_ProgressOutsideRange_IsRejected()
    {
        var (_, service, student, _) = Setup();
        Assert.Throws<ArgumentOutOfRangeException>(() => service.SubmitCheckIn(student.Id, 120, "Good", ""));
    }

    [Fact]
    public void BookMeeting_PastDate_IsRejected()
    {
        var (_, service, student, supervisor) = Setup();
        Assert.Throws<ArgumentException>(() => service.BookMeeting(student.Id, supervisor.Id, DateTime.Now.AddDays(-1), "Student", "Support"));
    }

    [Fact]
    public void StudentsForSupervisor_ReturnsOnlyAssignedStudents()
    {
        var (data, service, student, supervisor) = Setup();
        data.Students.Add(new Student { Name = "Other", SupervisorId = "different" });
        Assert.Single(service.StudentsForSupervisor(supervisor.Id));
        Assert.Equal(student.Id, service.StudentsForSupervisor(supervisor.Id)[0].Id);
    }
}
