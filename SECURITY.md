# BuyCats API Security Guide

## 🔒 Security Implementation Summary

This document outlines the security measures implemented in the BuyCats API to ensure safe production deployment.

## ✅ Security Issues Fixed

### 1. **Hard-coded Credentials Removed**
- ❌ **Before**: Passwords hard-coded in multiple files
- ✅ **After**: Environment variables used throughout
- **Files Updated**: 
  - `docker-compose.yml`
  - `BuyCats.Data/docker-compose.yml`
  - `database.sh`
  - `BuyCats.Data/db-manage.sh`
  - `BuyCats.Data/README.md`

### 2. **Secure CORS Configuration**
- ❌ **Before**: `AllowAnyOrigin()` - dangerous open access
- ✅ **After**: Specific allowed origins with fallback for localhost in development
- **Implementation**: Environment-based origin whitelist

### 3. **JWT Authentication Added**
- ✅ **New**: Full JWT Bearer token authentication
- ✅ **New**: Configurable token expiry
- ✅ **New**: Secure token validation
- **Endpoints**: 
  - `POST /api/auth/login` - Get JWT token
  - `POST /api/auth/validate` - Validate token

### 4. **Authorization Implementation**
- ✅ **Read Operations**: Public access (GET endpoints)
- ✅ **Write Operations**: Require authentication (POST, PUT, DELETE)
- **Protected Endpoints**:
  - `POST /api/cats` - Create cat
  - `PUT /api/cats/{id}` - Update cat  
  - `DELETE /api/cats/{id}` - Delete cat

### 5. **Rate Limiting Added**
- ✅ **API Rate Limiting**: 100 requests per minute per client
- ✅ **Queue Management**: 10 queued requests max
- **Protection**: Against API abuse and DoS attacks

### 6. **Production Security**
- ✅ **Swagger Disabled**: Only available in development
- ✅ **HSTS Enabled**: HTTP Strict Transport Security in production
- ✅ **Exception Handling**: Secure error responses in production

## 🔧 Configuration Setup

### Environment Variables Required

Create a `.env` file in the project root:

```bash
# Database Configuration
DB_SERVER=localhost
DB_NAME=BuyCatsDb
DB_USER=sa
DB_PASSWORD=YourStrong!Passw0rd

# API Configuration
ALLOWED_ORIGINS=http://localhost:3000,https://yourdomain.com
JWT_SECRET_KEY=your-super-secret-jwt-key-here-minimum-32-characters
JWT_ISSUER=BuyCatsApi
JWT_AUDIENCE=BuyCatsClient
JWT_EXPIRY_MINUTES=60

# Environment
ASPNETCORE_ENVIRONMENT=Development
```

### Production Configuration

For production deployment:

1. **Use Azure Key Vault or AWS Secrets Manager**
2. **Set strong JWT secret** (minimum 32 characters)
3. **Configure specific CORS origins** (no wildcards)
4. **Use strong database passwords**
5. **Enable HTTPS everywhere**

## 🛡️ Security Features

### JWT Authentication
- **Algorithm**: HMAC-SHA256
- **Claims**: Username, NameIdentifier
- **Validation**: Issuer, Audience, Lifetime, Signature
- **Zero Clock Skew**: Strict expiry validation

### CORS Policy
```csharp
// Secure CORS - specific origins only
policy.WithOrigins(allowedOrigins)
      .AllowAnyMethod()
      .AllowAnyHeader()
      .AllowCredentials();

// Development fallback - localhost only
policy.SetIsOriginAllowed(origin => 
    origin.StartsWith("http://localhost") || 
    origin.StartsWith("https://localhost"))
```

### Rate Limiting
- **Window**: 1 minute
- **Limit**: 100 requests per window
- **Queue**: 10 requests
- **Policy**: Applied to all API endpoints

## 🔑 Authentication Usage

### Getting a Token
```bash
curl -X POST http://localhost:5274/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username": "admin", "password": "password123"}'
```

Response:
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresIn": 3600
}
```

### Using the Token
```bash
curl -X POST http://localhost:5274/api/cats \
  -H "Authorization: Bearer YOUR_TOKEN_HERE" \
  -H "Content-Type: application/json" \
  -d '{"name": "Fluffy", "breed": "Persian", "age": 2, "price": 500}'
```

## 🚨 Security Checklist for Production

### ✅ Pre-deployment Checklist

- [ ] **Environment Variables Set**: All sensitive data in environment variables
- [ ] **JWT Secret Generated**: Strong, unique secret key (32+ characters)
- [ ] **CORS Configured**: Specific allowed origins only
- [ ] **Database Secured**: Strong passwords, SSL connections
- [ ] **HTTPS Enabled**: All communications encrypted
- [ ] **Secrets Management**: Using Azure Key Vault/AWS Secrets Manager
- [ ] **Logging Configured**: Security events logged
- [ ] **Rate Limiting Tuned**: Appropriate limits for your traffic
- [ ] **Error Handling**: No sensitive data in error responses

### 🔍 Security Monitoring

Monitor these endpoints and events:
- Authentication failures (`/api/auth/login`)
- Rate limit violations
- Unauthorized access attempts
- Token validation failures
- Database connection errors

### 🛠️ Recommended Enhancements

For enterprise deployment, consider adding:

1. **Multi-factor Authentication (MFA)**
2. **OAuth2/OpenID Connect integration**
3. **API Key authentication for service-to-service**
4. **Request/Response logging**
5. **IP whitelisting**
6. **Web Application Firewall (WAF)**
7. **Regular security audits**

## 🔄 Development vs Production

### Development Environment
- Swagger UI enabled
- Localhost CORS allowed
- Simple username/password auth
- Detailed error messages
- Local database with simple password

### Production Environment  
- Swagger UI disabled
- Specific CORS origins only
- External authentication provider recommended
- Generic error messages
- Managed database with strong authentication
- HSTS enabled
- Exception handler enabled

## 📞 Support

If you encounter security issues:

1. **Never commit credentials** to version control
2. **Use environment variables** for all configuration
3. **Rotate secrets regularly**
4. **Monitor authentication logs**
5. **Keep dependencies updated**

## 🔗 Additional Resources

- [OWASP API Security Top 10](https://owasp.org/www-project-api-security/)
- [JWT Best Practices](https://tools.ietf.org/html/rfc8725)
- [ASP.NET Core Security](https://docs.microsoft.com/en-us/aspnet/core/security/)
- [Azure Key Vault](https://docs.microsoft.com/en-us/azure/key-vault/)