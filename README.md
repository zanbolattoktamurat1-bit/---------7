# Campus Capstone QA

Қазақ тіліндегі ASP.NET Core MVC оқу платформасы: Identity тіркелуі, рөлдер, студент CRUD, SQLite, іздеу/беттеу, сурет жүктеу, QA сценарийлер журналы және Release нұсқаулығы.

## Технологиялар және талаптар
.NET 8 SDK, ASP.NET Core MVC, EF Core 8.0.11, SQLite, ASP.NET Core Identity. Windows-та IIS/әкімші құқықтарынсыз Kestrel арқылы localhost-та іске қосылады.

## Іске қосу
```powershell
dotnet restore --ignore-failed-sources
dotnet run --no-launch-profile --urls http://127.0.0.1:5080
```
Браузер: http://127.0.0.1:5080 . Порт бос болмаса, 5081 сияқты бос порт беріңіз. Алғашқы іске қосқанда `campus.db` автоматты жасалады (`EnsureCreated`). Миграция қосу керек болса, EF Core Tools орнатып, `dotnet ef migrations add InitialCreate`, кейін `dotnet ef database update` орындап, `EnsureCreated` орнына `Migrate` қолданыңыз.

## Аккаунт және рөл
`/Account/Register` арқылы тіркеліңіз; жаңа аккаунтқа Student рөлі автоматты тағайындалады. Жергілікті Admin жасау үшін PowerShell-де `$env:CAPSTONE_ADMIN_EMAIL="admin@localhost"` және `$env:CAPSTONE_ADMIN_PASSWORD="ұзын-құпиясөз"` орнатып, содан кейін қосымшаны іске қосыңыз; Admin автоматты құрылады. Құпиясөзді кодқа жазбаңыз. Student тек оқу құқығына ие; Admin CRUD құқығын сервердегі `[Authorize(Roles="Admin")]` қорғайды.

## Қауіпсіздік және файлдар
Connection string `appsettings.json` ішінде; онда құпия мән сақтамаңыз, құпияларды User Secrets/environment variable арқылы беріңіз. Production-та `ASPNETCORE_ENVIRONMENT=Production`; stack trace пайдаланушыға көрсетілмейді. Суреттер `wwwroot/uploads` ішіне, GUID атауымен сақталады; JPG/JPEG/PNG, 2 МБ шегі. Өндірістік жүйеде MIME/signature тексеру және CSRF/virus scanning қосыңыз.

## Release
```powershell
dotnet publish -c Release -o ./publish
dotnet .\publish\CampusCapstone.dll --urls http://127.0.0.1:5080
```
Publish бумасын жоба ішінде ұстайды. Report: QA бетіндегі CSV экспорты. QA экрандағы PASS/FAIL әрекеті оператор енгізген нәтижені сақтайды; автоматтандырылған end-to-end тест раннері бұл оқу жобасына кірмейді.

