# 🔥 Pokémon Review App

<div align="center">

![Pokemon](https://img.shields.io/badge/Pokemon-API-red?style=for-the-badge&logo=pokemon)
![.NET Core](https://img.shields.io/badge/.NET%20Core-512BD4?style=for-the-badge&logo=dotnet)
![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp)
![License](https://img.shields.io/badge/License-MIT-green?style=for-the-badge)
![Status](https://img.shields.io/badge/Status-Active-brightgreen?style=for-the-badge)

**🚀 A Blazingly Fast RESTful API for Managing Pokémon, Categories, Owners & Reviews**

[Features](#-features) • [Tech Stack](#-tech-stack) • [Quick Start](#-quick-start) • [API Docs](#-api-endpoints) • [Contributing](#-contributing)

</div>

---

## ✨ Features

### 🎮 Pokémon Management
- ⚡ Create, read, and update Pokémon entries
- 🎂 Track Pokémon birth dates
- 📊 Manage multiple categories per Pokémon
- 🔗 Link Pokémon to multiple owners

### 👥 Ownership System
- 🏢 Manage Pokémon owners and gyms
- 🌍 Track owner locations by country
- 🤝 Handle complex ownership relationships
- 📍 Multi-owner support per Pokémon

### ⭐ Review Engine
- 💬 Post detailed Pokémon reviews
- 👤 Track reviewer information
- 🎯 Link reviews to specific Pokémon
- 📝 Edit and manage reviews

### 🏗️ Architecture Excellence
- 🎯 Repository Pattern Implementation
- 🔄 Automatic Data Mapping (AutoMapper)
- 💉 Dependency Injection
- 📦 Entity Framework Core ORM

---

## 🛠️ Tech Stack

| Layer | Technology |
|-------|-----------|
| **Framework** | ASP.NET Core 6.0+ |
| **Language** | C# |
| **Database** | Entity Framework Core + SQL Server |
| **Mapping** | AutoMapper |
| **Architecture** | Repository Pattern |
| **API Style** | RESTful with JSON |

---

## 📁 Project Structure

```
🎮 PokemonReviewApp/
├── 🎮 Controller/
│   ├── CategoryController.cs           # Manage Pokémon categories
│   ├── CountryController.cs            # Manage countries & owners
│   ├── OwnerController.cs              # Owner management
│   ├── PokemonController.cs            # Core Pokémon CRUD
│   ├── PokemonCategoryController.cs    # Category associations
│   ├── ReviewController.cs             # Review management
│   └── ReviewersController.cs          # Reviewer information
│
├── 💾 Models/
│   ├── Pokemon.cs                      # Main Pokémon model
│   ├── Category.cs                     # Category model
│   ├── Owner.cs                        # Owner model
│   ├── Review.cs                       # Review model
│   ├── Reviewer.cs                     # Reviewer model
│   ├── Country.cs                      # Country model
│   ├── PokemonCategory.cs              # Junction table
│   └── PokemonOwner.cs                 # Junction table
│
├── 📦 Repository/
│   ├── CategoryRepository.cs
│   ├── CountryRepo.cs
│   ├── OwnerRepo.cs
│   ├── PokemonRepository.cs
│   ├── PokemonCategoryRepo.cs
│   ├── ReviewRepo.cs
│   └── ReviewerRepo.cs
│
├── 🔌 Interface/
│   ├── ICategoryRepository.cs
│   ├── ICountryRepo.cs
│   ├── IOwnerRepo.cs
│   └── (Other repository interfaces)
│
├── 🗺️ DTO/
│   ├── CategoryDto/
│   ├── Country/
│   ├── Owner/
│   ├── Pokemon/
│   ├── ReviewDto/
│   └── ReviewerDto/
│
├── 🔄 Mapper/
│   └── AutoMapper configurations
│
└── 💾 Data/
    └── DataContext.cs
```

---

## 🚀 Quick Start

### 📋 Prerequisites

```
✅ .NET 6.0 or higher
✅ SQL Server
✅ Visual Studio / VS Code
✅ Git
✅ Postman (for testing - optional)
```

### 📥 Installation

**1️⃣ Clone the Repository**
```bash
git clone https://github.com/yourusername/PokemonReviewApp.git
cd PokemonReviewApp
```

**2️⃣ Restore Dependencies**
```bash
dotnet restore
```

**3️⃣ Configure Database**

Update `appsettings.json`:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=PokemonReviewApp;Trusted_Connection=true;"
  }
}
```

**4️⃣ Create & Migrate Database**
```bash
dotnet ef migrations add InitialCreate
dotnet ef database update
```

**5️⃣ Build & Run**
```bash
dotnet build
dotnet run
```

🎉 **API is running at:** `https://localhost:5001` or `http://localhost:5000`

---

## 📡 API Endpoints

### 🎮 Pokémon Endpoints

```http
GET    /api/pokemon              # Get all Pokémon
GET    /api/pokemon/{id}         # Get Pokémon by ID
GET    /api/pokemon/PokemonExists/{id}  # Check if exists
POST   /api/pokemon              # Create new Pokémon
PUT    /api/pokemon/{id}         # Update Pokémon
DELETE /api/pokemon/{id}         # Delete Pokémon
```

**Example Request:**
```bash
curl -X GET "https://localhost:5001/api/pokemon/1" \
  -H "Content-Type: application/json"
```

---

### 📂 Category Endpoints

```http
GET    /api/category                    # Get all categories
GET    /api/category/{id}               # Get category by ID
GET    /api/category/pokemon/{categoryid}  # Get Pokémon in category
POST   /api/category                    # Create new category
PUT    /api/category/{id}               # Update category
```

---

### 🌍 Country Endpoints

```http
GET    /api/country                     # Get all countries
GET    /api/country/{id}                # Get country by ID
GET    /api/country/GetCountryByOwnerId/{id}     # Get by owner
GET    /api/country/GetOwnerFromCountry/{id}     # Get owners
POST   /api/country                     # Create new country
PUT    /api/country/{id}                # Update country
```

---

### 👤 Owner Endpoints

```http
GET    /api/owner                       # Get all owners
GET    /api/owner/{id}                  # Get owner by ID
GET    /api/owner/GetOwnerByPokemonId/{id}      # Owners of Pokémon
GET    /api/owner/GetPokemonByOwnerId/{id}      # Pokémon of owner
POST   /api/owner?CountryId={id}        # Create owner
PUT    /api/owner/{id}                  # Update owner
DELETE /api/owner/{id}                  # Delete owner
```

---

### ⭐ Review Endpoints

```http
GET    /api/review                      # Get all reviews
GET    /api/review/{id}                 # Get review by ID
GET    /api/review/GetReviewsByPokemonId/{id}   # Reviews by Pokémon
POST   /api/review?PokemonId={id}&ReviewerId={id}  # Create review
PUT    /api/review/{id}                 # Update review
DELETE /api/review/{id}                 # Delete review
```

---

### 👥 Reviewer Endpoints

```http
GET    /api/reviewers                   # Get all reviewers
GET    /api/reviewers/{id}              # Get reviewer by ID
GET    /api/reviewers/GetReviewerByreviewID/{id} # Get by review
POST   /api/reviewers                   # Create reviewer
PUT    /api/reviewers/{id}              # Update reviewer
DELETE /api/reviewers/{id}              # Delete reviewer
```

---

### 🔗 Pokémon-Category Endpoints

```http
GET    /api/pokemoncategory             # Get all associations
POST   /api/pokemoncategory?CategoryId={id}&PokemonID={id}  # Link Pokémon to category
```

---

## 📊 Core Models

### 🎮 Pokémon Model
```csharp
public class Pokemon
{
    public int id { get; set; }
    public string Name { get; set; }
    public DateTime Birthday { get; set; }
    public ICollection<Review> Reviews { get; set; }
    public ICollection<PokemonCategory> PokemonCategories { get; set; }
    public ICollection<PokemonOwner> PokemonOwners { get; set; }
}
```

### 📂 Category Model
```csharp
public class Category
{
    public int id { get; set; }
    public string Name { get; set; }
    public ICollection<PokemonCategory> PokemonCategories { get; set; }
}
```

### 👤 Owner Model
```csharp
public class Owner
{
    public int id { get; set; }
    public string Name { get; set; }
    public string Gym { get; set; }
    public Country Country { get; set; }
    public ICollection<PokemonOwner> PokemonOwners { get; set; }
}
```

### ⭐ Review Model
```csharp
public class Review
{
    public int id { get; set; }
    public string Title { get; set; }
    public string Text { get; set; }
    public Reviewer Reviewer { get; set; }
    public Pokemon Pokemon { get; set; }
}
```

### 👥 Reviewer Model
```csharp
public class Reviewer
{
    public int id { get; set; }
    public string FirstName { get; set; }
    public string LastName { get; set; }
    public ICollection<Review> Reviews { get; set; }
}
```

### 🌍 Country Model
```csharp
public class Country
{
    public int id { get; set; }
    public string Name { get; set; }
    public ICollection<Owner> Owners { get; set; }
}
```

---

## 🔧 Configuration

### 📝 Startup Configuration

Add to your `Program.cs` or `Startup.cs`:

```csharp
// Register repositories
services.AddScoped<ICategoryRepository, CategoryRepository>();
services.AddScoped<ICountryRepo, CountryRepo>();
services.AddScoped<IOwnerRepo, OwnerRepo>();
services.AddScoped<IPokemonRepository, PokemonRepository>();
services.AddScoped<IReviewRepo, ReviewRepo>();
services.AddScoped<IReviewerRepo, ReviewerRepo>();

// Register AutoMapper
services.AddAutoMapper(AppDomain.CurrentDomain.GetAssemblies());

// Add DbContext
services.AddDbContext<DataContext>(options =>
    options.UseSqlServer(Configuration.GetConnectionString("DefaultConnection")));
```

---

## 📚 Example Usage

### Create a Pokémon
```bash
POST /api/pokemon
Content-Type: application/json

{
  "name": "Pikachu",
  "birthday": "2020-05-15"
}
```

### Get All Pokémon
```bash
GET /api/pokemon
Content-Type: application/json
```

### Create a Review
```bash
POST /api/review?PokemonId=1&ReviewerId=1
Content-Type: application/json

{
  "title": "Amazing Pokemon!",
  "text": "Pikachu is the best pokemon ever!"
}
```

### Create an Owner
```bash
POST /api/owner?CountryId=1
Content-Type: application/json

{
  "name": "Ash Ketchum",
  "gym": "Pallet Town Gym"
}
```

---

## 🤝 Contributing

We ❤️ contributions! Here's how to get started:

### 1️⃣ Fork the Repository
```bash
Click the "Fork" button on GitHub
```

### 2️⃣ Create a Feature Branch
```bash
git checkout -b feature/YourAmazingFeature
```

### 3️⃣ Commit Your Changes
```bash
git commit -m '✨ Add YourAmazingFeature'
```

### 4️⃣ Push to Branch
```bash
git push origin feature/YourAmazingFeature
```

### 5️⃣ Open a Pull Request
- Write a clear description
- Link any related issues
- Request reviewers

### 📋 Contribution Guidelines
- ✅ Follow C# naming conventions
- ✅ Write meaningful commit messages
- ✅ Add comments for complex logic
- ✅ Test your changes thoroughly
- ✅ Update documentation

---

## 🐛 Known Issues & Roadmap

### 🔴 Current Issues
- [ ] DELETE endpoints not fully implemented
- [ ] Error messages need improvement
- [ ] Add input validation
- [ ] Error handling enhancement

### 🚀 Roadmap (Future Features)
- [ ] Implement complete DELETE operations
- [ ] Add JWT Authentication
- [ ] Add Authorization (Roles & Permissions)
- [ ] Implement pagination & filtering
- [ ] Add Swagger/OpenAPI documentation
- [ ] Add comprehensive unit tests
- [ ] Implement caching strategies
- [ ] Add API rate limiting
- [ ] Docker support
- [ ] CI/CD pipeline with GitHub Actions
- [ ] Add logging system
- [ ] Performance optimization

---

## 🏆 Best Practices Implemented

✅ **Repository Pattern** - Clean data access layer
✅ **Dependency Injection** - Loosely coupled components
✅ **DTO Pattern** - Separation of concerns
✅ **AutoMapper** - Efficient object mapping
✅ **Entity Framework Core** - Modern ORM
✅ **RESTful Architecture** - Standard API design
✅ **Async Operations** - Improved performance
✅ **Exception Handling** - Graceful error management

---

## 📄 License

This project is licensed under the **MIT License** - see the LICENSE file for details.

The MIT License permits:
- ✅ Commercial use
- ✅ Modification
- ✅ Distribution
- ✅ Private use

The only requirement is to include a copy of the license.

---

## 💬 Support & Contact

**Got Questions?** 🤔

📧 **Email:** your-email@example.com
🐛 **Report Issues:** Open an issue on GitHub
💬 **Discussions:** Use GitHub Discussions for questions

---

## 👨‍💻 Author

**Your Name**

- GitHub: [@yourusername](https://github.com/yourusername)
- LinkedIn: [Your Profile](https://linkedin.com/in/yourprofile)
- Twitter: [@yourhandle](https://twitter.com/yourhandle)

---

## 🎯 Project Goals

This project demonstrates:
- Modern ASP.NET Core development practices
- Clean architecture principles
- RESTful API design patterns
- Entity Framework Core expertise
- C# best practices
- Scalable application structure

---

## 📞 Troubleshooting

### Database Connection Issues
```
Make sure SQL Server is running
Check your connection string in appsettings.json
Verify database permissions
```

### Port Already in Use
```bash
netstat -ano | findstr :5001
taskkill /PID <PID> /F
```

### Migration Errors
```bash
dotnet ef migrations remove
dotnet ef migrations add InitialCreate
dotnet ef database update
```

---

## 🚀 Performance Tips

1. Use pagination for large datasets
2. Implement caching for frequently accessed data
3. Add indexes to frequently queried columns
4. Use async/await throughout the application
5. Monitor database query performance

---

## 📚 Resources

- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core)
- [Entity Framework Core Docs](https://docs.microsoft.com/en-us/ef/core)
- [AutoMapper Wiki](https://docs.automapper.org)
- [RESTful API Best Practices](https://restfulapi.net)

---

<div align="center">

### ⭐ If you found this project useful, please give it a star! ⭐

**Made with ❤️ and dedication**

</div>
