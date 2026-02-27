WongaAuth – Monolithic Authentication System (Dockerized)

Overview
WongaAuth is a Dockerized monolithic authentication system built using ASP.NET Core (.NET 8), Entity Framework Core, PostgreSQL, and React (Vite).
The system allows users to register, login securely using JWT authentication, and access protected endpoints such as the MyDetails page.

Architecture
The project follows Clean Architecture principles with clear separation of concerns:
• API Layer – Controllers, Middleware, JWT Authentication, Swagger
• Application Layer – Business logic, DTOs, Validation
• Domain Layer – Core Entities
• Infrastructure Layer – EF Core, Repository Pattern, Unit of Work
• ClientApp – React Frontend
• Tests – Unit and Integration Tests

Technologies & Tools
Backend:
• ASP.NET Core (.NET 8)
• Entity Framework Core
• PostgreSQL
• JWT Authentication
• FluentValidation
• Serilog
• Swagger

Frontend:
• React (Vite)
• Axios library

DevOps:
• Docker
• Docker Compose
• Git & GitHub

Testing:
• xUnit
• Moq

Authentication Flow

Registration:
Frontend => POST /api/auth/register => Validation => Password Hashing => Save to PostgreSQL => Success Response

Login:
Frontend => POST /api/auth/login => Validate Credentials => Generate JWT => Return Token => Redirect to MyDetails

MyDetails (Protected):
Frontend => GET /api/users/mydetails => JWT Validation => Extract Email Claim => Return User Details

Testing Strategy
Unit Testing:
• Service layer tested independently
• Repository mocked using Moq
• Validation and business logic verified

Integration Testing:
• API endpoints tested
• JWT authentication tested
• Database interactions validated

**Running the Application (Docker Only)**
1. Clone the repository:
  **git clone https://github.com/munda703/WongaAuth.git**
   
   **cd WongaAuth**

3.**Build Docker images:**
   docker compose build

4. **Run containers:**
   docker compose up

Docker will start PostgreSQL, ASP.NET Core API, and React frontend containers.
**Accessing the Application**
Frontend:
**http://localhost:3000** hit enter on the browser takes you to login page as default landing page, i will advise to register bif is your first time.

**Usage:**
• Register a new user
• Login with credentials
• After successful login, system redirects to /mydetails page
• MyDetails page displays authenticated user information

**Source Control**
**This project is version controlled using Git and hosted on GitHub:**
**https://github.com/munda703/WongaAuth**

**Final System Flow**
**Browser => React Frontend (Docker) => ASP.NET Core API (Docker) => PostgreSQL (Docker)**

**After login:**
**JWT issued => Stored => Used for protected endpoints**
