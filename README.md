# 💪 GymFit Webshop

Een **ASP.NET Core MVC webshop** met **Identity, Entity Framework Core** en **Bootstrap**.  
Bevat functionaliteiten voor gebruikersbeheer, productbeheer, bestellingen en rollen (**Admin/User**).

---

## 🚀 Features

### 🔑 Authenticatie & Autorisatie
- Login / Register via ASP.NET Core Identity  
- Rollen: **Admin** en **User**

### 🛠️ Admin functionaliteiten
- Beheer van **producten**, **categorieën**, **bestellingen** en **gebruikers**  
- Uploaden van **productafbeeldingen**

### 🛍️ User functionaliteiten
- Shoppen en producten bekijken  
- Winkelmandje en bestelhistoriek  

### 🌱 Seed data
- Standaard categorieën en producten  
- Automatisch **Admin-account** bij eerste run  

---

## ⚙️ Installatie

1. **Clone de repository**
   ```bash
   git clone https://github.com/jouw-username/jouw-repo.git
    ```
   cd jouw-repo

2. Database migreren
```bash
dotnet ef database update
```
3. Seed data laden
Wordt automatisch uitgevoerd via DbInitializer bij het starten van de applicatie.
➡️ Er wordt een Admin-account en enkele categorieën/producten toegevoegd.

4. Start de applicatie

 ```bash
dotnet run
```
Of open de oplossing in Visual Studio en druk op F5.

🔑 Default Admin Account
Email: admin@gymfit.com

Wachtwoord: Admin123!

👨‍💻 Rollen & Toegang
Admin
Toegang tot Admin Dashboard

CRUD voor producten, categorieën, gebruikers en orders

User
Shoppen, winkelmandje gebruiken en bestellingen plaatsen

🛠️ Tech Stack
ASP.NET Core 7 MVC

Entity Framework Core

Identity (User + Roles)

Bootstrap 5

SQL Server (LocalDB)

📸 Screenshots
### Homepagina
![Homepagina](/screenshots/screenshot%20homepage.png)

### Shoppagina
![Shoppagina](/screenshots/screenshot%20shop.png)

### Productbeheer (Admin)
![Productbeheer](/screenshots/screenshot%20admin%20products.png)

### Winkelmandje
![Winkelmandje](/screenshots/screenshot%20winkelmandje.png)