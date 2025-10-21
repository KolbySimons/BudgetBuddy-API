# BudgetBuddy API Endpoints

## Authentication Endpoints

`AuthController`

- `POST /api/auth/register` - Register a new user
  ```json
  {
    "email": "string",
    "userName": "string",
    "firstName": "string",
    "lastName": "string",
    "displayName": "string",
    "password": "string",
    "confirmPassword": "string"
  }
  ```
- `POST /api/auth/login` - Login
  ```json
  {
    "emailOrUsername": "string",
    "password": "string",
    "rememberMe": boolean
  }
  ```
- `POST /api/auth/logout` - Logout (requires authentication)
- `GET /api/auth/me` - Get current user profile (requires authentication)

## Budget Endpoints

`BudgetsController` - All endpoints require authentication

- `GET /api/budgets` - Get all budgets for current user
- `GET /api/budgets/active` - Get active budgets only
- `GET /api/budgets/{id}` - Get single budget by ID
- `GET /api/budgets/{id}/visualization` - Get budget with visualization data
- `POST /api/budgets` - Create new budget
  ```json
  {
    "name": "string",
    "totalAmount": number,
    "period": number,
    "startDate": "date",
    "endDate": "date",
    "description": "string",
    "isActive": boolean,
    "categoryAllocations": [
      {
        "categoryId": "uuid",
        "allocatedAmount": number
      }
    ]
  }
  ```
- `PUT /api/budgets/{id}` - Update budget
- `DELETE /api/budgets/{id}` - Delete budget
- `POST /api/budgets/{id}/recalculate` - Recalculate spent amounts

## Category Endpoints

`CategoriesController` - All endpoints require authentication

- `GET /api/categories` - Get all categories
- `GET /api/categories/type/{type}` - Get categories by type (expense or income)
- `GET /api/categories/expenses` - Get expense categories only
- `GET /api/categories/income` - Get income categories only
- `GET /api/categories/system` - Get system categories
- `GET /api/categories/custom` - Get custom categories
- `GET /api/categories/{id}` - Get single category by ID
- `POST /api/categories` - Create new custom category
  ```json
  {
    "name": "string",
    "type": number,
    "icon": "string",
    "color": "string"
  }
  ```
- `PUT /api/categories/{id}` - Update custom category
- `DELETE /api/categories/{id}` - Delete custom category
- `GET /api/categories/{id}/in-use` - Check if category is in use

## Transaction Endpoints

`TransactionsController` - All endpoints require authentication

- `GET /api/transactions` - Get all transactions for current user
- `GET /api/transactions/recent` - Get recent transactions
- `POST /api/transactions/filter` - Get filtered transactions with pagination
  ```json
  {
    "budgetId": "uuid?",
    "categoryId": "uuid?",
    "type": number?,
    "startDate": "date?",
    "endDate": "date?",
    "pageNumber": number,
    "pageSize": number
  }
  ```
- `GET /api/transactions/{id}` - Get single transaction by ID
- `POST /api/transactions` - Create new transaction
  ```json
  {
    "budgetId": "uuid?",
    "categoryId": "uuid",
    "amount": number,
    "description": "string",
    "transactionDate": "date",
    "type": number,
    "notes": "string?"
  }
  ```
- `PUT /api/transactions/{id}` - Update transaction
- `DELETE /api/transactions/{id}` - Delete transaction
- `GET /api/transactions/stats` - Get transaction statistics

## Dashboard Endpoints

`DashboardController` - All endpoints require authentication

- `GET /api/dashboard` - Get complete dashboard data
- `GET /api/dashboard/stats` - Get dashboard statistics
- `GET /api/dashboard/spending-by-category` - Get spending by category
  - Optional query params: `startDate`, `endDate`
- `GET /api/dashboard/monthly-trend` - Get monthly spending trend
  - Optional query param: `months` (default: 6)
- `GET /api/dashboard/budget-health` - Get budget health summary

## Notes

- All endpoints return data in the following format:
  ```json
  {
    "success": boolean,
    "message": "string?",
    "error": "string?",
    "data": T
  }
  ```
- Authentication is handled via cookies
- All dates should be in UTC format
- Amounts are decimal numbers with 2 decimal places
- IDs are UUIDs (GUID format)

## Response Status Codes

- 200: Success
- 201: Created
- 400: Bad Request
- 401: Unauthorized
- 403: Forbidden
- 404: Not Found
- 409: Conflict
- 500: Internal Server Error
