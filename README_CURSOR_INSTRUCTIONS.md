# InfoSphere Backend Integration - Cursor Instructions

This document describes the changes made to integrate the InfoSphere frontends with the backend API using feature flags.

## Overview

The integration was implemented with a feature flag system (`VITE_USE_BACKEND`) that allows toggling between mock data and real API calls without changing the UI behavior.

## Files Changed

### Backend Changes

#### New Files Created:
- `backend/InfoSphere/Models/` - Entity Framework models for all database tables
- `backend/InfoSphere/DTOs/` - Data Transfer Objects for API requests/responses
- `backend/InfoSphere/Services/` - Business logic services
- `backend/InfoSphere/Controllers/` - API controllers
- `backend/InfoSphere/Data/InfoSphereContext.cs` - Entity Framework DbContext

#### Modified Files:
- `backend/InfoSphere/Program.cs` - Added JWT auth, CORS, EF Core, and services
- `backend/InfoSphere/InfoSphere.csproj` - Added required NuGet packages
- `backend/InfoSphere/appsettings.json` - Added connection string and JWT settings
- `backend/InfoSphere/appsettings.Development.json` - Added development settings

### Frontend Changes

#### Admin Frontend:
- `frontend-admin/src/api/client.js` - API client with feature flag support
- `frontend-admin/src/pages/Login.jsx` - Updated to use API client
- `frontend-admin/src/pages/Policies.jsx` - Updated to use API client
- `frontend-admin/package.json` - Added axios dependency
- `frontend-admin/.env` - Environment variables

#### Employee Frontend:
- `frontend-employee/src/api/client.js` - API client with feature flag support
- `frontend-employee/src/pages/Login.jsx` - Updated to use API client
- `frontend-employee/src/pages/Home.jsx` - Updated to use API client
- `frontend-employee/package.json` - Added axios dependency
- `frontend-employee/.env` - Environment variables

## Feature Flag System

### Environment Variables

Both frontends use these environment variables:
- `VITE_API_BASE_URL` - Backend API URL (default: http://localhost:5000)
- `VITE_USE_BACKEND` - Enable/disable backend integration (default: false)

### How It Works

When `VITE_USE_BACKEND=false`:
- All API calls return mock data
- No network requests are made
- UI behavior remains exactly the same

When `VITE_USE_BACKEND=true`:
- All API calls hit the real backend
- JWT tokens are stored in localStorage
- 401 errors redirect to login

## Database Schema

The backend uses the provided MySQL schema with these tables:
- `employees` - Employee accounts
- `admins` - Admin accounts with roles
- `categories` - Policy categories
- `policies` - Company policies
- `faqs` - Frequently asked questions
- `contributions` - Employee suggestions
- `employee_activity` - Activity tracking

## API Endpoints

### Authentication
- `POST /api/auth/admin/login` - Admin login
- `POST /api/auth/employee/login` - Employee login

### Categories
- `GET /api/categories` - List categories
- `GET /api/categories/{id}` - Get category by ID
- `POST /api/categories` - Create category (Admin only)
- `PUT /api/categories/{id}` - Update category (Admin only)
- `DELETE /api/categories/{id}` - Delete category (Super Admin only)

### Policies
- `GET /api/policies` - List policies (with optional categoryId and q filters)
- `GET /api/policies/{id}` - Get policy by ID
- `POST /api/policies` - Create policy (Admin only)
- `PUT /api/policies/{id}` - Update policy (Admin only)
- `DELETE /api/policies/{id}` - Delete policy (Super Admin only)
- `PATCH /api/policies/{id}/toggle-publish` - Toggle publish status (Admin only)

### FAQs
- `GET /api/faqs` - List published FAQs
- `GET /api/faqs/{id}` - Get FAQ by ID
- `POST /api/faqs` - Create FAQ (Admin only)
- `PUT /api/faqs/{id}` - Update FAQ (Admin only)
- `DELETE /api/faqs/{id}` - Delete FAQ (Super Admin only)

### Contributions
- `GET /api/contributions` - List contributions (Admin only)
- `GET /api/contributions/{id}` - Get contribution by ID
- `POST /api/contributions` - Create contribution (Employee only)
- `PUT /api/contributions/{id}` - Update contribution (Employee only)
- `PATCH /api/contributions/{id}/review` - Review contribution (Admin only)
- `DELETE /api/contributions/{id}` - Delete contribution (Employee only)

## How to Enable Backend Integration

### 1. Set up the Database
1. Create MySQL database named `infosphere`
2. Run the provided SQL schema to create tables
3. Update connection string in `appsettings.Development.json`

### 2. Start the Backend
```bash
cd backend/InfoSphere
dotnet restore
dotnet run
```

### 3. Enable Frontend Integration
Update `.env` files in both frontends:
```
VITE_USE_BACKEND=true
VITE_API_BASE_URL=http://localhost:5000
```

### 4. Install Dependencies
```bash
# Admin frontend
cd frontend-admin
npm install

# Employee frontend
cd frontend-employee
npm install
```

### 5. Start Frontends
```bash
# Admin frontend
cd frontend-admin
npm run dev

# Employee frontend
cd frontend-employee
npm run dev
```

## Testing

### Backend Smoke Test
Use the `DevSmokeTest.http` file in VS Code with REST Client extension.

### Frontend Sanity Tests
```bash
# Admin frontend
cd frontend-admin
node tests/sanity.test.js

# Employee frontend
cd frontend-employee
node tests/sanity.test.js
```

## Rollback Procedure

If something breaks, you can restore from backups:

1. All modified files are backed up in `.cursor_backups/2025-09-06T23-23-51/`
2. Copy files back from the backup directory
3. Set `VITE_USE_BACKEND=false` in both frontend `.env` files
4. Restart the frontend applications

## Security Notes

- JWT tokens are stored in localStorage
- Passwords are hashed using BCrypt
- CORS is configured for localhost development
- All admin endpoints require authentication
- Employee endpoints have role-based access control

## Troubleshooting

### Common Issues

1. **Backend won't start**: Check connection string and ensure MySQL is running
2. **CORS errors**: Verify CORS configuration in Program.cs
3. **401 errors**: Check JWT token expiration and secret key
4. **Frontend not loading data**: Check if `VITE_USE_BACKEND=true` and backend is running

### Logs

- Backend logs are in the console output
- Frontend errors are in browser console
- Check network tab for API call failures

## Next Steps

1. Add proper error handling and user feedback
2. Implement proper form validation
3. Add loading states for better UX
4. Implement proper logout functionality
5. Add password reset functionality
6. Implement proper admin role management
7. Add audit logging for admin actions
