import { useState } from "react";
import { Link } from "react-router-dom";
import "./Login.css";
import api from "../api/client";

export default function Login() {
  const [formData, setFormData] = useState({
    email: '',
    password: ''
  });
  const [isLoading, setIsLoading] = useState(false);
  const [error, setError] = useState('');

  const handleInputChange = (e) => {
    setFormData({
      ...formData,
      [e.target.name]: e.target.value
    });
    setError(''); // Clear error when user types
  };

  const handleSubmit = async (e) => {
    e.preventDefault();
    setIsLoading(true);
    setError('');

    try {
      const response = await api.loginEmployee(formData.email, formData.password);
      console.log('Login successful:', response);
      // Redirect to home
      window.location.href = '/';
    } catch (err) {
      console.error('Login error:', err);
      setError(err.message || 'Login failed. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleSSOLogin = (provider) => {
    console.log(`SSO login with ${provider}`);
    // Handle SSO login logic here
    // Simulate successful SSO login - redirect to home
    window.location.href = '/';
  };

  return (
    <div className="login-page">
      <div className="login-container">
        <div className="login-header">
          <h1 className="login-title">InfoSphere</h1>
          <p className="login-subtitle">Employee Portal</p>
        </div>

        {error && (
          <div className="alert alert-danger" style={{ marginBottom: '1rem', padding: '0.75rem', backgroundColor: '#f8d7da', color: '#721c24', border: '1px solid #f5c6cb', borderRadius: '0.25rem' }}>
            {error}
          </div>
        )}

        <form className="login-form" onSubmit={handleSubmit}>
          <div className="form-group">
            <label htmlFor="email" className="form-label">Email Address</label>
            <input
              type="email"
              id="email"
              name="email"
              className="form-input"
              value={formData.email}
              onChange={handleInputChange}
              placeholder="Enter your email"
              required
              disabled={isLoading}
            />
          </div>

          <div className="form-group">
            <label htmlFor="password" className="form-label">Password</label>
            <input
              type="password"
              id="password"
              name="password"
              className="form-input"
              value={formData.password}
              onChange={handleInputChange}
              placeholder="Enter your password"
              required
              disabled={isLoading}
            />
          </div>

          <button 
            type="submit" 
            className="btn btn-primary login-btn"
            disabled={isLoading}
          >
            {isLoading ? 'Signing In...' : 'Sign In'}
          </button>
        </form>

        <div className="divider">
          <span>or</span>
        </div>

        <div className="sso-options">
          <h3 className="sso-title">Single Sign-On</h3>
          <div className="sso-buttons">
            <button 
              className="sso-btn sso-google"
              onClick={() => handleSSOLogin('google')}
            >
              <span className="sso-icon">G</span>
              Continue with Google
            </button>
            <button 
              className="sso-btn sso-microsoft"
              onClick={() => handleSSOLogin('microsoft')}
            >
              <span className="sso-icon">M</span>
              Continue with Microsoft
            </button>
            <button 
              className="sso-btn sso-azure"
              onClick={() => handleSSOLogin('azure')}
            >
              <span className="sso-icon">A</span>
              Continue with Azure AD
            </button>
          </div>
        </div>

        <div className="login-footer">
          <p>Don't have an account? <Link to="/register">Register</Link></p>
          <p><Link to="/forgot-password">Forgot your password?</Link></p>
        </div>
      </div>
    </div>
  );
}
