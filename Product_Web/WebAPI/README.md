
1./ Generate model from database with entity framework core
Syntax:   Scaffold-DbContext [-Connection] [-Provider] [-OutputDir] [-Context] [-Schemas>] [-Tables>] [-DataAnnotations] [-Force] [-Project] [-StartupProject] [<CommonParameters>]
Executed : Scaffold-DbContext "Server=HHNAM-PC\SQLEXPRESS;Database=Product;Trusted_Connection=True;" Microsoft.EntityFrameworkCore.SqlServer -OutputDir Entities -Context ApplicationDbContext
Executed : dotnet ef dbcontext scaffold "Server=192.168.1.188;Initial Catalog=Product_Refactor;User ID=sa;Password=hds123456@;" Microsoft.EntityFrameworkCore.SqlServer -p WebAPI -f -o DataAccess -c ApplicationDbContext