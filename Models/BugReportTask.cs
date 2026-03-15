namespace TaskTracker.Models;

public enum Severity { Low, Medium, High }

public class BugReportTask : BaseTask
{
    public Severity SeverityLevel { get; set; }
}
