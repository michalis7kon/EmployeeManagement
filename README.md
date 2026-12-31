# Employee Management API

Web API για τη διαχείριση υπαλλήλων, τμημάτων και projects.

## Τεχνολογίες

- .NET 10 (LTS), ASP.NET Core Web API
- Entity Framework Core με SQLite
- FluentValidation
- Swagger UI
- xUnit
- Docker

## Εκτέλεση

Χρειάζεται το .NET 10 SDK. Από τον φάκελο του solution:

```
dotnet run --project EmployeeManagement.Api --launch-profile https
```

Το Swagger είναι στο https://localhost:7085/swagger

Η βάση δημιουργείται αυτόματα στην πρώτη εκκίνηση, με τα migrations και αρχικά δεδομένα.

## Εκτέλεση με Docker

```
docker build -t employee-management .
docker run -p 8080:8080 employee-management
```

Το Swagger είναι στο http://localhost:8080/swagger

## Tests

```
dotnet test
```

Κάθε test χρησιμοποιεί δική του βάση SQLite στη μνήμη.

## Endpoints

Τα `/api/employees`, `/api/departments` και `/api/projects` έχουν GET, GET με id, POST, PUT και DELETE.

Αναζήτηση:

- `GET /api/employees?search=maria&page=1&pageSize=10` (με σελιδοποίηση)
- `GET /api/departments?search=it`
- `GET /api/projects?search=website`

## Αποφάσεις

- **SQLite:** το project τρέχει χωρίς εγκατάσταση βάσης.
- **DTOs:** το API δεν εκθέτει απευθείας τα entities.
- **Χωρίς ξεχωριστά services:** οι controllers χρησιμοποιούν απευθείας το DbContext, γιατί η λογική είναι μικρή.
- **Soft delete στους υπαλλήλους:** η διαγραφή βάζει `IsDeleted = true` και ένα query filter τους κρύβει.
- **Διαγραφή τμήματος:** δεν επιτρέπεται όσο έχει υπαλλήλους, ακόμα και διαγραμμένους με soft delete.
- **Σφάλματα:** ένα middleware πιάνει τα απρόβλεπτα σφάλματα και επιστρέφει απλό μήνυμα με κωδικό 500.

## Γνωστός περιορισμός

Η SQLite αγνοεί τα κεφαλαία μόνο στα λατινικά, οπότε στα ελληνικά η αναζήτηση ξεχωρίζει κεφαλαία και μικρά.