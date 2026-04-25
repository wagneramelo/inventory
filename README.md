# What this app does
This app simulates a Inventory inside a store. The user can create a account and insert a item inside the application with it price and quantity. It was create using .NET 9 as the backend framework and react as the frontend. I should to use shacdn for the design because I like a lot this library and I think that it make the app cleaner with the pre-made components. I decide to use sqlite as the database because it is light and as this app is just for demo purpouse, it can handle the traffic and demand.

## How to run
### Prerequisites
- [.net 9](https://dotnet.microsoft.com/download)
- [node](https://nodejs.org) 

### Backend
- go to backend/InventoryApp.API
- dotnet run

API runs at http://localhost:5283

### Frontend
- go to /frontend
- run "npm install" and then "npm run dev"

You should be able to runs the app on the http://localhost:5173.
I create a seed user who credential is login: admin@admin.com and the password: admin@123
You can login with this user or if you want to create one, you can.