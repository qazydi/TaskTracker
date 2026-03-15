# TaskTracker API — Midterm Assignment

## Project Structure
```
TaskTracker/
├── Models/
│   ├── BaseTask.cs            # Abstract base class with event
│   ├── BugReportTask.cs       # Derived class with SeverityLevel
│   └── FeatureRequestTask.cs  # Derived class with EstimatedHours
├── Services/
│   ├── ITaskRepository.cs         # Repository interface (DI)
│   ├── InMemoryTaskRepository.cs  # In-memory implementation
│   └── TaskFilterService.cs       # Static LINQ filter service
├── Controllers/
│   └── TasksController.cs    # Web API controller
├── Program.cs
├── Dockerfile                # Multi-stage Docker build
├── docker-compose.yml
└── Architecture.txt          # Block 3 answer
```

## Run locally
```bash
dotnet run
```

## API Endpoints

| Method | Endpoint                          | Description                  |
|--------|-----------------------------------|------------------------------|
| GET    | /api/tasks                        | Get all tasks                |
| GET    | /api/tasks/bugs/high-severity     | Get high severity bugs       |
| GET    | /api/tasks/features/estimated-hours | Total hours for features   |
| POST   | /api/tasks/bug                    | Create a bug report          |
| POST   | /api/tasks/feature                | Create a feature request     |
| PUT    | /api/tasks/{id}/complete          | Complete a task (fires event)|

## Example requests

### Create a bug
```bash
curl -X POST http://localhost:5000/api/tasks/bug \
  -H "Content-Type: application/json" \
  -d '{"title":"Login crash","severityLevel":2}'
```
SeverityLevel: 0=Low, 1=Medium, 2=High

### Create a feature
```bash
curl -X POST http://localhost:5000/api/tasks/feature \
  -H "Content-Type: application/json" \
  -d '{"title":"Dark mode","estimatedHours":8.5}'
```

### Complete a task
```bash
curl -X PUT http://localhost:5000/api/tasks/{GUID}/complete
```

## Run with Docker
```bash
docker-compose up --build
```
App will be available at http://localhost:5000
