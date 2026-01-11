## Packages installed
```bash
- Microsoft.EntityFrameWorkCore.Sqlite
- dotnet ef
- Microsoft.EntityFrameWorkCore.Design

For migration
dotnet ef migrations add initialCreate --output-dir Data/Migrations

dotnet ef database update

To remove
dotnet ef migrations remove

To add environment variable for production
$env:ConnectionStrings__GameStore="Data Source=GameStore.db"
$env:ConnectionStrings__GameStore="Data Source=Production.db"

On Mac
export ConnectionStrings__GameStore="Data Source=Production.db"
Verify it's set
echo $ConnectionStrings__GameStore
```

Tutorial
[https://www.youtube.com/watch?v=YbRe4iIVYJk&t=249s]