using Microsoft.AspNetCore.Mvc;
using TaskTracker.Models;
using TaskTracker.Services;

namespace TaskTracker.Controllers;

[ApiController]
[Route("api/tasks")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _repo;

    public TasksController(ITaskRepository repo)
    {
        _repo = repo;
    }

    // GET /api/tasks
    [HttpGet]
    public IActionResult GetAll() => Ok(_repo.GetAll());

    // GET /api/tasks/bugs/high-severity
    [HttpGet("bugs/high-severity")]
    public IActionResult GetHighSeverityBugs()
    {
        var bugs = TaskFilterService.GetHighSeverityIncompleteBugs(_repo.GetAll());
        return Ok(bugs);
    }

    // GET /api/tasks/features/estimated-hours
    [HttpGet("features/estimated-hours")]
    public IActionResult GetTotalEstimatedHours()
    {
        var total = TaskFilterService.GetTotalEstimatedHoursForIncompleteFeatures(_repo.GetAll());
        return Ok(new { totalEstimatedHours = total });
    }

    // POST /api/tasks/bug
    [HttpPost("bug")]
    public IActionResult CreateBug([FromBody] CreateBugRequest request)
    {
        var task = new BugReportTask
        {
            Title = request.Title,
            SeverityLevel = request.SeverityLevel
        };
        _repo.Add(task);
        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    // POST /api/tasks/feature
    [HttpPost("feature")]
    public IActionResult CreateFeature([FromBody] CreateFeatureRequest request)
    {
        var task = new FeatureRequestTask
        {
            Title = request.Title,
            EstimatedHours = request.EstimatedHours
        };
        _repo.Add(task);
        return CreatedAtAction(nameof(GetAll), new { id = task.Id }, task);
    }

    // PUT /api/tasks/{id}/complete
    [HttpPut("{id}/complete")]
    public IActionResult Complete(Guid id)
    {
        var task = _repo.GetById(id);
        if (task is null) return NotFound(new { message = $"Task {id} not found" });

        task.OnTaskCompleted += t =>
            Console.WriteLine($"[EVENT] Task completed: '{t.Title}' | Id: {t.Id} | Time: {DateTime.UtcNow}");

        task.CompleteTask();
        return Ok(task);
    }
}

public record CreateBugRequest(string Title, Severity SeverityLevel);
public record CreateFeatureRequest(string Title, double EstimatedHours);
