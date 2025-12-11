# Volunteer Management System

A comprehensive WPF desktop application for managing volunteer organizations. Features smart call assignment, real-time simulation, and efficient volunteer coordination with a modern N-Tier architecture.

## ✨ Features

- **Call Management** - Create, view, edit, and delete service calls with detailed information
- **Volunteer Database** - Complete volunteer profile management and history tracking
- **Smart Assignment** - Intelligent volunteer-to-call matching system
- **Real-time Simulator** - Live system activity simulation with dynamic updates
- **Advanced Filtering** - Search and filter capabilities for calls and volunteers
- **Flexible Storage** - Support for both in-memory (List) and XML file storage
- **Modern UI** - Clean, responsive interface following WPF best practices
- **Observer Pattern** - Event-driven architecture for real-time updates

## 🏗️ Architecture

Built with **N-Tier Architecture** for clear separation of concerns:

- **Presentation Layer (PL)** - WPF user interface and user interactions
- **Business Logic (BL)** - Core business rules and validation logic
- **Data Access Layer (DAL)** - Abstracted data storage with multiple implementations
- **Factory Pattern** - Dynamic layer selection for flexible architecture

## 💻 Technologies

- **Language:** C# (.NET 5)
- **UI Framework:** WPF (Windows Presentation Foundation) with XAML
- **Architecture:** N-Tier, MVVM pattern, Factory & Observer patterns
- **Data Storage:** XML files or in-memory collections
- **IDE:** Visual Studio 2019+

## 🚀 Getting Started

### Prerequisites
- Visual Studio 2019 or later
- .NET 5 SDK or later
- Windows 10/11

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   ```

2. **Open in Visual Studio**
   - Open the `.sln` solution file

3. **Set Startup Project**
   - Right-click on `PL` project → Set as Startup Project

4. **Build and Run**
   - Press `F5` or click the Start button

## 📁 Project Structure

```
dotNet5785_1652_9845/
├── PL/                    # Presentation Layer (WPF UI)
│   ├── MainWindow.xaml    # Main application window
│   ├── ChooseCallWindow   # Call selection interface
│   ├── Assignment/        # Assignment UI components
│   ├── Call/              # Call management UI
│   ├── Volunteer/         # Volunteer management UI
│   └── Controls/          # Reusable WPF controls
├── BL/                    # Business Logic Layer
│   ├── BlApi/             # Interfaces for business logic
│   ├── BlImplementation/  # Business logic implementations
│   ├── BO/                # Business objects (models)
│   ├── Helpers/           # Business logic helpers
│   │   ├── CallManager
│   │   ├── VolunteerManager
│   │   ├── AssignmentManager
│   │   └── AdminManager
│   └── obj/               # Build artifacts
├── DalFacade/             # Data Access Facade
│   └── DalApi/            # Data access interfaces
├── DalList/               # In-memory List implementation
│   ├── DataSource.cs
│   ├── CallImplementation.cs
│   ├── VolunteerImplementation.cs
│   └── AssignmentImplementation.cs
├── DalXml/                # XML file storage implementation
│   ├── XmlTools.cs
│   ├── callImplementation.cs
│   ├── VolunteerImplementation.cs
│   └── AssignmentImplementation.cs
├── BlTest/                # Business Logic Tests
├── DalTest/               # Data Access Tests
├── xml/                   # Data files
│   ├── assignments.xml
│   ├── calls.xml
│   ├── volunteers.xml
│   └── data-config.xml
└── README.md
```

## 🔑 Key Components

| Component | Purpose |
|-----------|---------|
| **Main Dashboard** | Central hub for calls and volunteers management |
| **Call Assignment Engine** | Intelligent matching algorithm for volunteer assignments |
| **Activity Simulator** | Real-time system simulation |
| **Data Management** | Flexible storage options (Memory/XML) |
| **Search & Filter** | Advanced data filtering capabilities |
| **Admin Panel** | System administration and configuration |

## ⭐ Highlights

- **Smart Matching** - Automatic volunteer assignment based on availability and qualifications
- **Real-time Updates** - Live simulation of system activities with observer pattern
- **Flexible Architecture** - Easy to extend and maintain with dependency injection
- **Data Persistence** - Multiple storage options for different deployment scenarios
- **Professional UI** - Modern WPF interface with smooth interactions
- **Observer Pattern** - Event-driven system for reactive updates

## 👥 Authors

- **Bashy Yacob**
- **Rivky Rozin**

## 📝 License

This project is created for educational purposes as part of a software engineering curriculum.
Key Components
Main Dashboard - Central hub for calls and volunteers management
Call Assignment Engine - Intelligent matching algorithm
Activity Simulator - Real-time system simulation
Data Management - Flexible storage options (Memory/XML)
Search & Filter - Advanced data filtering capabilities
Highlights
Smart Matching - Automatic volunteer assignment based on availability
Real-time Updates - Live simulation of system activities
Flexible Architecture - Easy to extend and maintain
Data Persistence - Multiple storage options for different needs
Professional UI - Modern WPF interface with smooth interactions
Screenshots
Add your screenshots here