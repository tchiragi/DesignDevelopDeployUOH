namespace PSMS;

internal static class Program
{
    private static readonly JsonDataStore Store = new();
    private static AppData _data = Store.Load();
    private static ManagementService Service = new(_data);

    private static void Main()
    {
        SeedDemoData();
        while (true)
        {
            Console.WriteLine("\n=== Personal Supervisor Management System ===");
            Console.WriteLine("1. Student portal\n2. Personal Supervisor portal\n3. Senior Tutor overview\n4. Exit");
            switch (ReadInt("Choose an option: ", 1, 4))
            {
                case 1: StudentMenu(); break;
                case 2: SupervisorMenu(); break;
                case 3: SeniorTutorMenu(); break;
                case 4: Store.Save(_data); return;
            }
        }
    }

    private static void SeedDemoData()
    {
        if (_data.Supervisors.Count > 0 || _data.Students.Count > 0) return;
        var supervisor = new Supervisor { Name = "Alex Morgan", Email = "alex@example.edu" };
        _data.Supervisors.Add(supervisor);
        _data.Students.Add(new Student { Name = "Jamie Taylor", Email = "jamie@example.edu", SupervisorId = supervisor.Id });
        Save();
        Console.WriteLine("Demo records created: Jamie Taylor (student), Alex Morgan (supervisor).");
    }

    private static void StudentMenu()
    {
        var student = ChooseStudent(); if (student is null) return;
        Console.WriteLine($"\nStudent: {student.Name}");
        Console.WriteLine("1. Submit progress check-in\n2. Book meeting with supervisor\n3. View my check-ins and meetings\n4. Back");
        switch (ReadInt("Choose: ", 1, 4))
        {
            case 1:
                var progress = ReadInt("Progress (0-100): ", 0, 100);
                Console.Write("How are you feeling? "); var feeling = Console.ReadLine() ?? "";
                Console.Write("Additional notes: "); var notes = Console.ReadLine() ?? "";
                Try(() => { Service.SubmitCheckIn(student.Id, progress, feeling, notes); Save(); Console.WriteLine("Check-in saved."); }); break;
            case 2:
                var when = ReadDate(); Console.Write("Meeting purpose: "); var purpose = Console.ReadLine() ?? "";
                Try(() => { Service.BookMeeting(student.Id, student.SupervisorId, when, "Student", purpose); Save(); Console.WriteLine("Meeting request saved."); }); break;
            case 3:
                foreach (var c in Service.CheckInsForStudent(student.Id)) Console.WriteLine($"Check-in {c.SubmittedAt:g}: {c.Progress}% – {c.Feeling}; {c.Notes}");
                foreach (var m in Service.MeetingsForStudent(student.Id)) Console.WriteLine($"Meeting {m.ScheduledAt:g}: {m.Purpose} (requested by {m.RequestedBy})"); break;
        }
    }

    private static void SupervisorMenu()
    {
        var supervisor = ChooseSupervisor(); if (supervisor is null) return;
        var students = Service.StudentsForSupervisor(supervisor.Id);
        Console.WriteLine($"\nStudents assigned to {supervisor.Name}:");
        foreach (var s in students)
        {
            var latest = Service.CheckInsForStudent(s.Id).FirstOrDefault();
            Console.WriteLine($"{s.Name} ({s.Email}) – {(latest is null ? "No check-in" : $"{latest.Progress}% progress, feeling: {latest.Feeling}")}");
        }
        Console.WriteLine("1. Book a meeting with a student\n2. Back");
        if (ReadInt("Choose: ", 1, 2) == 1)
        {
            var student = ChooseStudent(students); if (student is null) return;
            var when = ReadDate(); Console.Write("Purpose: "); var purpose = Console.ReadLine() ?? "";
            Try(() => { Service.BookMeeting(student.Id, supervisor.Id, when, "Personal Supervisor", purpose); Save(); Console.WriteLine("Meeting saved."); });
        }
    }

    private static void SeniorTutorMenu()
    {
        Console.WriteLine("\n=== Senior Tutor: engagement overview ===");
        foreach (var s in Service.AllStudents())
        {
            var latest = Service.CheckInsForStudent(s.Id).FirstOrDefault();
            var supervisor = Service.AllSupervisors().FirstOrDefault(x => x.Id == s.SupervisorId)?.Name ?? "Unassigned";
            Console.WriteLine($"{s.Name} | Supervisor: {supervisor} | {(latest is null ? "No check-in submitted" : $"Latest: {latest.SubmittedAt:g}, {latest.Progress}% progress, {latest.Feeling}")}");
        }
        Console.WriteLine($"\nTotal meetings: {Service.AllMeetings().Count}");
        foreach (var m in Service.AllMeetings())
        {
            var studentName = Service.AllStudents().FirstOrDefault(s => s.Id == m.StudentId)?.Name ?? "Unknown student";
            var supervisorName = Service.AllSupervisors().FirstOrDefault(s => s.Id == m.SupervisorId)?.Name ?? "Unknown supervisor";
            Console.WriteLine($"{m.ScheduledAt:g}: {studentName} / {supervisorName} – {m.Purpose} (by {m.RequestedBy})");
        }
    }

    private static Student? ChooseStudent(IReadOnlyList<Student>? candidates = null)
    {
        var list = candidates ?? Service.AllStudents();
        if (list.Count == 0) { Console.WriteLine("No students available."); return null; }
        for (var i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].Name} ({list[i].Email})");
        return list[ReadInt("Select student: ", 1, list.Count) - 1];
    }

    private static Supervisor? ChooseSupervisor()
    {
        var list = Service.AllSupervisors();
        if (list.Count == 0) { Console.WriteLine("No supervisors available."); return null; }
        for (var i = 0; i < list.Count; i++) Console.WriteLine($"{i + 1}. {list[i].Name}");
        return list[ReadInt("Select supervisor: ", 1, list.Count) - 1];
    }

    private static DateTime ReadDate()
    {
        while (true)
        {
            Console.Write("Meeting date/time (e.g. 16/12/2026 14:00): ");
            if (DateTime.TryParse(Console.ReadLine(), out var date) && date > DateTime.Now) return date;
            Console.WriteLine("Enter a valid future date and time.");
        }
    }

    private static int ReadInt(string prompt, int min, int max)
    {
        while (true) { Console.Write(prompt); if (int.TryParse(Console.ReadLine(), out var n) && n >= min && n <= max) return n; Console.WriteLine($"Enter a number from {min} to {max}."); }
    }

    private static void Try(Action action) { try { action(); } catch (Exception ex) { Console.WriteLine($"Unable to complete: {ex.Message}"); } }
    private static void Save() => Store.Save(_data);
}
