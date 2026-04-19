# Task Management API

This is a layered ASP.NET Core Web API for managing tasks and tags.

## Features
- **Layered Architecture**: Controller-Service-Repository pattern.
- **DTOs**: Data Transfer Objects for all API endpoints.
- **Validation**: Input validation using FluentValidation.
- **Error Handling**: Global exception handling middleware.
- **Filtering**: Filter tasks by status, priority, and tags.
- **Pagination & Sorting**: Built-in support for listing tasks.
- **Documentation**: Swagger/OpenAPI documentation.

## Prerequisites
- .NET 8.0 SDK or later.

## How to Run

1. **Navigate to the project directory**:
   ```bash
   cd TaskManagement.Api
   ```

2. **Run the application**:
   ```bash
   dotnet run --urls=http://localhost:5000
   ```

3. **Access the API**:
   - **Swagger UI**: [http://localhost:5000/swagger](http://localhost:5000/swagger)
   - **Base API**: [http://localhost:5000/api/tasks](http://localhost:5000/api/tasks)

## Database Configuration
- The API is configured to use **SQL Server** as the primary database.
- For development and ease of use in this environment, it automatically falls back to **SQLite** (`tasks.db`) if no SQL Server connection is detected or if running in Development mode.
- See `appsettings.json` for connection strings.

## API Usage Examples

### Get all tasks (Paginated)
`GET /api/tasks?pageNumber=1&pageSize=10`

### Filter tasks
`GET /api/tasks?status=InProgress&priority=High&tag=Work`

### Sort tasks
`GET /api/tasks?sortBy=priority&isDescending=true`
