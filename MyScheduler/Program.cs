using MyScheduler;

public class Program
{
    static void Main(string[] args)
    {
        Program program = new Program();
        program.Start();
    }

    void Start()
    {
        SchedulingService schedulingService = new([], [], new());
        Lecture lecture1 = new Lecture(1, "Math", "1A", new DateTime(2026, 1, 22, 9, 0, 0), new DateTime(2026, 1, 22, 10, 0, 0), "H1.1", 30);
        Lecture lecture2 = new Lecture(2, "NL", "1b", new DateTime(2026, 1, 23, 9, 0, 0), new DateTime(2026, 1, 23, 10, 0, 0), "H2.1", 20);
        Practicum practicum = new Practicum(3, "PC", "2a", new DateTime(2026, 1, 24, 9, 0, 0), new DateTime(2024, 1, 23, 10, 0, 0), "Cisco lab", true);
        Practicum practicum2 = new Practicum(4, "PC", "2a", new DateTime(2026, 1, 24, 9, 0, 0), new DateTime(2024, 1, 23, 10, 0, 0), "Cisco lab", true);

        schedulingService.AddSession(lecture1);
        schedulingService.AddSession(lecture2);
        schedulingService.AddSession(practicum);
        schedulingService.AddSession(practicum2);

        schedulingService.RescheduleSession(1, DateTime.Now);
        schedulingService.RescheduleSession(5, DateTime.Now);
    }
}