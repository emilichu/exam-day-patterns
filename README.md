# ExamDay

A small C# console program that simulates exam day at a fictional university,
built around four classic GoF design patterns.

## Design patterns

| Pattern   | Role in the program                | Where to look                    |
|-----------|-------------------------------------|----------------------------------|
| Singleton | The one and only University         | `src/ExamDay/Singleton/`         |
| Factory   | Creates an exam task per student    | `src/ExamDay/Factory/`           |
| Decorator | Stackable student superpowers       | `src/ExamDay/Decorator/`         |
| Strategy  | How each student arrives at the uni | `src/ExamDay/Strategy/`          |

## Layout

```
.
├── ExamDay.sln
└── src/
    └── ExamDay/
        ├── ExamDay.csproj
        ├── Program.cs
        ├── StudentType.cs
        ├── Singleton/
        ├── Factory/
        ├── Decorator/
        └── Strategy/
```

## Requirements

- .NET SDK 8.0 or newer

## Build and run

```bash
dotnet build
dotnet run --project src/ExamDay
```
