# Pizza API (ASP.NET Core 8 Web API)

## Description
A RESTful API built with **ASP.NET Core 8** and **Entity Framework Core (In-Memory Database)** for managing **pizzas** and **toppings**.  
Supports full **CRUD operations**, **input validation**, **duplicate prevention**, and uses **Swagger UI** for testing.

---

## Features
- Manage **Toppings** (CRUD + prevent duplicate names)
- Manage **Pizzas** (CRUD + prevent duplicate names)
- Many-to-Many relationship between Pizzas and Toppings
- Input validation with meaningful error messages
- RESTful API design with proper HTTP status codes
- No frontend required; fully testable via Swagger UI or Postman

---

## Requirements
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- Visual Studio 2022 / Visual Studio Code

---

## Installation & Setup

1. Clone the repository:
   ```bash
   git clone https://github.com/GreatSausage/PizzaApi.git
   cd pizza-api
   ```

2. Restore Dependencies:
   ```bash
   dotnet restore
   ```

3. Run the API:
   ```bash
   dotnet run
   ```

4. Open Swagger UI to test:
   ```
   http://localhost:5114/swagger/index.html
   ```

---

## API Endpoints

### **Toppings**

#### 1. Get All Toppings
```http
GET /api/toppings
```
**Response:**
```json
[
  { "id": 1, "name": "Cheese" },
  { "id": 2, "name": "Pepperoni" }
]
```

#### 2. Add Topping
```http
POST /api/toppings
Content-Type: application/json
```
**Request:**
```json
{ "name": "Mushrooms" }
```
**Response (201 Created):**
```json
{ "id": 3, "name": "Mushrooms" }
```
**Validation Errors:**
```json
{ "error": "Topping name cannot be empty." }
{ "error": "Topping 'Mushrooms' already exists." }
```

#### 3. Update Topping
```http
PUT /api/toppings/3
Content-Type: application/json
```
**Request:**
```json
{ "name": "Black Olives" }
```
**Response:**
```json
{ "id": 3, "name": "Black Olives" }
```

#### 4. Delete Topping
```http
DELETE /api/toppings/1
```

---

### **Pizzas**

#### 1. Get All Pizzas (with toppings)
```http
GET /api/pizzas
```
**Response:**
```json
[
  {
    "id": 1,
    "name": "Pepperoni Pizza",
    "toppings": [
      { "id": 1, "name": "Cheese" },
      { "id": 2, "name": "Pepperoni" }
    ]
  }
]
```

#### 2. Add New Pizza With Toppings
```http
POST /api/pizzas
Content-Type: application/json
```
**Request:**
```json
{
  "name": "Veggie Delight",
  "toppingIds": [1, 3]
}
```
**Response (201 Created):**
```json
{
  "id": 2,
  "name": "Veggie Delight",
  "toppings": [
    { "id": 1, "name": "Cheese" },
    { "id": 3, "name": "Mushrooms" }
  ]
}
```
**Validation Errors:**
```json
{ "error": "Pizza name cannot be empty." }
{ "error": "Pizza 'Veggie Delight' already exists." }
```

#### 3. Update Pizza Details
```http
PUT /api/pizzas/2
Content-Type: application/json
```
**Request:**
```json
{
  "name": "Deluxe Veggie",
  "toppingIds": [1, 3, 4]
}
```
**Response:**
```json
{
  "id": 2,
  "name": "Deluxe Veggie",
  "toppings": [
    { "id": 1, "name": "Cheese" },
    { "id": 3, "name": "Mushrooms" },
    { "id": 4, "name": "Black Olives" }
  ]
}
```

#### 4. Delete Pizza
```http
DELETE /api/pizzas/2
```

---

## Error Handling

All validation errors return proper HTTP status codes with meaningful messages:
- **400 Bad Request** – Invalid input (empty name, invalid IDs, etc.)
- **404 Not Found** – Resource not found (pizza/topping doesn’t exist)
- **409 Conflict** – Duplicate resource (duplicate pizza/topping name)

---

## Notes
- Data is stored in **In-Memory Database**, so it resets on restart.
- Fully testable via **Swagger UI** or **Postman**.
- No external database configuration required.

