# HotelMangementApplication

# 🏨 Hotel Management & Booking System

A full-stack hotel management platform built with ASP.NET Core 8 and Angular 19, featuring secure authentication, real-time booking management, and comprehensive administrative controls.

![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-8-512BD4?style=for-the-badge&logo=.net)
![Angular](https://img.shields.io/badge/Angular-19-DD0031?style=for-the-badge&logo=angular)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?style=for-the-badge&logo=microsoft-sql-server)
![JWT](https://img.shields.io/badge/JWT-Authentication-000000?style=for-the-badge&logo=json-web-tokens)

## ✨ Overview

A production-ready hotel management solution that enables users to search, book, and manage hotel reservations with enterprise-grade security and real-time availability tracking. The system provides a seamless experience for both guests and administrators with robust backend APIs and an intuitive Angular frontend.

## 🚀 Live Demo

- **Frontend**: [localhost:4200](http://localhost:4200) (Angular 19)
- **Backend API**: [localhost:5000](http://localhost:5000) (ASP.NET Core 8)
- **API Documentation**: [Swagger UI](http://localhost:5000/swagger)

## 🏗️ Architecture

```mermaid
graph TB
    A[Angular Frontend] --> B[ASP.NET Core API]
    B --> C[SQL Server Database]
    B --> D[JWT Authentication]
    B --> E[Serilog Logging]
    C --> F[Stored Procedures]
    D --> G[Token Rotation]
    E --> H[Audit Trails]
```

## 🔐 Backend Features

### **Security & Authentication**
- **JWT-based Authentication** with access/refresh token rotation
- **Token Management**: 15-minute access tokens & 7-day refresh tokens
- **BCrypt Password Hashing** for secure credential storage
- **Role-Based Access Control (RBAC)** for user permissions
- **Token Revocation Tracking** to prevent replay attacks

### **Booking & Reservation Engine**
- 📅 **Real-time availability search** with conflict detection
- 🔄 **Reservation management** (create, update, cancel)
- 💰 **Dynamic pricing** based on room types and occupancy
- ⚡ **Real-time booking validation** and room assignment logic
- 📊 **Refund tracking** for cancellations

### **Room Management**
- 🏠 **Room inventory system** with categorization
- 🛏️ **Amenity-based filtering** and sorting
- 📈 **Dynamic pricing algorithms**
- 🔍 **Advanced search capabilities**

### **Monitoring & Operations**
- 📝 **Structured logging** with Serilog
- 📁 **Daily log rotation** and audit trails
- 🐛 **Comprehensive error tracking**
- 📊 **Performance monitoring**

## 🎨 Frontend Features

### **User Experience**
- 🔐 **Secure authentication flow** with persistent sessions
- 📱 **Responsive dashboard** for booking management
- ✨ **Intuitive forms** with real-time validation
- 🎯 **Role-based navigation** and protected routes
- 🔄 **Seamless API integration** with RxJS observables

### **Architecture**
- 🏗️ **Modular component structure**
- 🎭 **Dedicated authentication layout**
- 📦 **Service-oriented architecture**
- 🔧 **Reusable service layer** for API communication
- 🧪 **Comprehensive unit testing** with Jasmine & Karma

## 🛠️ Tech Stack

### **Backend**
```yaml
Framework: ASP.NET Core 8
Language: C# 12
Database: SQL Server
Authentication: JWT, BCrypt
API: RESTful with CORS
Logging: Serilog with file rotation
Documentation: Swagger/OpenAPI
Patterns: Dependency Injection, Async/Await
```

### **Frontend**
```yaml
Framework: Angular 19
Language: TypeScript
State Management: RxJS Observables
Forms: Reactive & Template-Driven
Routing: Angular Router
HTTP: HttpClient
Testing: Jasmine, Karma
```

## 📁 Project Structure

```
hotel-management-system/
├── 📁 Backend/
│   ├── 📁 Controllers/     # API endpoints
│   ├── 📁 Services/        # Business logic
│   ├── 📁 Models/         # Data models
│   ├── 📁 Data/           # Database context
│   ├── 📁 Middleware/     # Custom middleware
│   └── 📁 Helpers/        # Utilities
│
├── 📁 Frontend/
│   ├── 📁 src/
│   │   ├── 📁 app/
│   │   │   ├── 📁 auth/          # Authentication modules
│   │   │   ├── 📁 dashboard/     # Main application
│   │   │   ├── 📁 shared/        # Shared components
│   │   │   └── 📁 services/      # API services
│   │   ├── 📁 assets/           # Static files
│   │   └── 📁 environments/     # Configuration
│   └── angular.json
│
└── 📄 README.md
```

## 🚀 Getting Started

### **Prerequisites**
- .NET 8 SDK
- Node.js 18+ & npm
- SQL Server
- Angular CLI 19

### **Backend Setup**
```bash
# Clone the repository
git clone https://github.com/yourusername/hotel-management-system.git

# Navigate to backend
cd backend

# Restore dependencies
dotnet restore

# Update connection string in appsettings.json
# Update database
dotnet ef database update

# Run the application
dotnet run
```

### **Frontend Setup**
```bash
# Navigate to frontend
cd frontend

# Install dependencies
npm install

# Configure API endpoint in environment.ts
# Serve the application
ng serve
```

## 📊 API Endpoints

| Method | Endpoint | Description |
|--------|----------|-------------|
| POST | `/api/auth/login` | User authentication |
| POST | `/api/auth/register` | New user registration |
| POST | `/api/auth/refresh` | Refresh JWT tokens |
| GET | `/api/rooms/available` | Search available rooms |
| POST | `/api/bookings` | Create new booking |
| GET | `/api/bookings/user/{id}` | Get user bookings |
| PUT | `/api/bookings/{id}/cancel` | Cancel booking |
| POST | `/api/feedback` | Submit feedback |

## 🎯 Impact & Outcomes

### **Security & Reliability**
- ✅ **Reduced authentication vulnerabilities** through token rotation
- ✅ **Secure credential handling** with BCrypt hashing
- ✅ **Prevented token replay attacks** with revocation tracking
- ✅ **Ensured data integrity** with SQL stored procedures

### **Performance & Scalability**
- ⚡ **Concurrent user session support**
- 📈 **Production-ready booking platform**
- 🔄 **Real-time availability tracking**
- 📊 **Structured logging for debugging**

### **Developer Experience**
- 📚 **Comprehensive API documentation** via Swagger
- 🛠️ **Clean architectural patterns** for easy expansion
- 🤝 **Seamless frontend-backend integration**
- 🧪 **Comprehensive testing infrastructure**

## 🤝 Contributing

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 👥 Authors

- **Rahul Mane** - *Full-stack Development*


<div align="center">

### ⭐ Star this repository if you find it helpful!

[![GitHub stars](https://img.shields.io/github/stars/yourusername/hotel-management-system?style=social)](https://github.com/yourusername/hotel-management-system)

**Happy Booking!** 🏨✨

</div>
