# Development Setup

## ER Diagram

ER Diagram link:  
https://drive.google.com/file/d/1VkEx7GrcLrd65vXv6RnB8e2syNDGMAb2/view?usp=sharing

---
## Demo

Demo link:  
https://drive.google.com/file/d/11Y8A5x02Fyt9zJC_8hQQTQzyp2xZIWGN/view?usp=sharing

---

## Database Setup

1. Open the database script from the following link:  
   https://github.com/IT21222740/DeptEmpPortal/blob/main/backend/Infra/Migrations/Script.txt

2. Copy the script and execute it in **SQL Server Management Studio (SSMS)**.

3. This script will:
   - Create the database **DeptEmpPortal**
   - Create required tables and constraints

4. After executing the script, update the connection string in `appsettings.json` is API project:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER_NAME;Database=DeptEmpPortal;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

---

## Backend Setup

### Open Backend in Visual Studio

1. Navigate to the backend directory:

```bash
cd backend
```

2. Open the solution file in Visual Studio:

- Locate: `backend.sln`
- Double-click it OR open via Visual Studio

---

## ▶️ Run the Backend

1. Set the **API project as Startup Project**
2. Run the project using:

- ▶️ Run button in Visual Studio
- Ensure it runs with **HTTPS**

---


The backend API base URL will be similar to:

```text
https://localhost:7230/api
```

If the port number is different, update the frontend base URL in:

```text
src/api/client.js
```

Example:

```javascript
baseURL: "https://localhost:7230/api"
```

---

## Frontend Setup

Navigate to the frontend folder:

```bash
cd frontend
```

Install dependencies:

```bash
npm install
```

Run the frontend:

```bash
npm run dev
```

The frontend should run on:

```text
http://localhost:5173
```

---

## CORS Configuration

If the frontend cannot connect to the backend, update CORS in `Program.cs`:

```csharp
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

app.UseCors("AllowFrontend");
```

---

## Notes

- Ensure SQL Server is running before executing the script
- Update connection string based on your environment
- Run backend before starting frontend
- Update frontend API base URL if backend port changes
