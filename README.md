# Agri Energy Connect

The C# MVC ASP.NET Agri Energy Connect Web App application is a website that provides a hub for farmers to post their products to sell to other users.

## Video Link
This video will contain a user called vik@gmail.com who has been previously created as an admin user in the database which will allow for verifying the user as a farmer by setting changing the level.
[Watch the Demo](https://youtu.be/5ZXyG9xNl8c)

## Table of Contents
1. [Installation and Prerequisites](#installation-and-prerequisites)
2. [Changelog](#Changelog)
3. [App Functionality](#app-functionality)
   - [Roles](#Roles)
   - [Login](#login)
   - [Register Page](#register)
   - [Navigation Bar](#Navigation-Bar)
   - [Market](#Market)
   - [Add Product](#Add-Product)
   - [Shopping Cart](#Shopping-Cart)
   - [Cart Items](#Cart-Items)
   - [Order History](#Order-History)
   - [Users](#Users)
4. [License](#license)
5. [Acknowledgments](#acknowledgments)
6. [Contributing](#contributing)

## Installation and Prerequisites
To run Agri Energy Connect Web App, you'll need:

- **Visual Studio 2022:** Ensure you have Visual Studio 2022 installed with the .NET desktop development package.
- **C# Language:** The app is developed using C#.
- **.NET 8.0:** It's built using .NET 8.0 Framework.
- **Imperative Programming:** The code follows an imperative programming style.
- **SQL Server Management Studio 2019:** Install the latest version of SQL Server Management Studio 2019.
- **Internet Browser:** Use Google Chrome, Mozilla Firefox, or Microsoft Edge.
- **Firebase:** Firebase Authentication

### Steps to get started:
1. Clone the repository from GitHub.
2. Open the project in Visual Studio.
3. Configure the connection string in the models folder under AgriEnergyContext in line 28 for your SSMS database to connect.
4. Create a project in firebase and add a web app.
5. Add authentication to your firebase web app and get the web api key from your project settings.
6. Add your web api key from firebase into your enviromental variable and name it AgriEnergyConnect.
   
## Changelog
- Implemented feedback by add screenshots of the App to the ReadMe
- Implemented feedback and added sample data to the Database
- Implemented unique styling based on customer(white) and admin(green)

## App Functionality
Agri Energy Connect Web App offers the following features:

### Roles
There are 3 levels of users:
- level = 0 is a admin role.
- level = 1 is a farmer in waiting.
- level = 2 is a farmer who has been approved by an admin.
  
Only an admin can change the levels of a user

### Login
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/711062d6-7842-4099-9622-739737ed8d10)

Users must create an account and log in to gain access. A valid email and password are required to log in.

### Register 
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/83cd411b-bce8-4d2a-b440-aca7b049afa6)

If a user does not have an account, they need to register by providing a valid email and password. Successful registration requires an admin/employee to approve of the farmer account by
changing the level of access to access all features. By default a user who registers is by default level 1

- After you register a user for the first time you will have to go to the database and set the user level as 0 to make them an admin to verify future accounts that register.

- Email and password will be stored in firebase authentication 

### Logout
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/13598f48-4e37-4a33-9155-5894bd007295)

This will allow any user to logout if they have logged in or registered.

### Navigation Bar
The Navigation displays information on various the AgriEnergyConenct pages based on the current user logged in.

This will display for users who have not logged in:
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/c9ade09b-f7bb-4dca-8739-dde2211f700c)

- Home
- Login
- Register

When a user first registers the view will only display the following until they have been approved by an Admin/employee:
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/805dfcf3-8dfd-4a59-b4da-5a542049c2a3)

- Home
- Logout

Once an Admin/Employee approves of a user as a farmer they will gain access to:
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/11ffc058-512e-4628-88c8-ff3e378186c9)

- Home
- Market
- Add Product
- Shopping Cart
- Order History
- Logout


An admin will gain access to the following if they are logged in:
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/2c5ea0e4-4a76-4f80-8fee-b2c5125ac699)

- Home
- Market
- Add Product
- Users
- Cart Items
- Orders
- Logout

### Home
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/c5630151-f69a-4ac9-86f4-983d814d3cdc)

The home page has information regarding AgriEnergyConnect such as the contact information and the about us.

### Market
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/c80e1625-06b1-4c8b-9af0-c3caa0b53c3b)

The market is where Farmers can view products listed for sale by other farmers and they can add to the cart whichever available product is there and view the details of a product.

There is a search bar that lets the user search for the following categories:
- Product Name
- Product Type
- Date
- Price

Admins can also view the market for any possible violations a farmer might make when posting a product

### Add Product
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/1176ac13-21e9-4915-b037-3abe22c8de75)

This page allows a farmer to create a listing for their product that will appear in the market page. The user will need to enter the following information.
- Product Name
- Description
- Price
- Type of product
- Available Quantity
- ImageUrl this will be the image that will display in the market


### Shopping Cart
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/7d832856-998f-493b-bb37-af52982f4c6b)
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/38aa2e53-3d11-4cc5-afe9-39e22699a718)

Once the farmer has added a product from the market they can view the product on their cart and allow them to delete it from their cart or pay which will take them to the payment gate.

### Cart Items
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/2430d2d1-6418-4dd8-9bec-bc326641b96d)

For the Admin/employee this will allow them to see all purchases made and allow them to delete from the cart.

### Order History
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/dc3bf609-4b65-4fc4-bb08-412592ce0b54)

The order history for the farmer will display any previous purchases they have made.

### Users
![image](https://github.com/VCDN-2024/prog7311-poe-ST10083666/assets/104209123/424d0261-896b-47ec-8bcd-51a7d2a3fcdd)

This page is for the Admin/Employee only which allows them to change the levels of those who have registered and create new users.


## License
This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments
The code for this app is adapted from tutorials by freeCodeCamp on YouTube and Scott Dellinger on Stack Overflow. Thanks to these resources for their valuable contributions.

## Contributing
Please feel free to contribute, report issues, or suggest improvements to make this app even better. Enjoy using Agri Energy Connect Web App for effective energy management!
