import { useState, useEffect } from "react";
import "./Policies.css";
import api from "../api/client";

export default function Policies() {
  const [policies, setPolicies] = useState([]);
  const [categories, setCategories] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  const [showCreateModal, setShowCreateModal] = useState(false);
  const [editingPolicy, setEditingPolicy] = useState(null);

  // Load data on component mount
  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setIsLoading(true);
      const [policiesData, categoriesData] = await Promise.all([
        api.getPolicies(),
        api.getCategories()
      ]);
      setPolicies(policiesData);
      setCategories(categoriesData);
    } catch (err) {
      console.error('Error loading data:', err);
      setError('Failed to load data. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  const handleCreatePolicy = () => {
    setShowCreateModal(true);
  };

  const handleEditPolicy = (policy) => {
    setEditingPolicy(policy);
    setShowCreateModal(true);
  };

  const handleDeletePolicy = async (id) => {
    if (window.confirm("Are you sure you want to delete this policy?")) {
      try {
        await api.deletePolicy(id);
        setPolicies(policies.filter(p => p.policyId !== id));
      } catch (err) {
        console.error('Error deleting policy:', err);
        setError('Failed to delete policy. Please try again.');
      }
    }
  };

  const handleTogglePublish = async (id) => {
    try {
      await api.togglePublishPolicy(id);
      setPolicies(policies.map(p => 
        p.policyId === id ? { ...p, isPublished: !p.isPublished } : p
      ));
    } catch (err) {
      console.error('Error toggling publish status:', err);
      setError('Failed to update policy status. Please try again.');
    }
  };

  return (
    <div className="policies">
      <div className="page-header">
        <h1 className="page-title">Policies</h1>
        <p className="page-subtitle">Manage company policies and procedures</p>
      </div>

      {error && (
        <div className="alert alert-danger" style={{ marginBottom: '1rem', padding: '0.75rem', backgroundColor: '#f8d7da', color: '#721c24', border: '1px solid #f5c6cb', borderRadius: '0.25rem' }}>
          {error}
        </div>
      )}

      <div className="card">
        <div className="card-header">
          <h3 className="card-title">All Policies</h3>
          <button className="btn btn-primary" onClick={handleCreatePolicy}>
            Create Policy
          </button>
        </div>

        <div className="table-container">
          {isLoading ? (
            <div style={{ textAlign: 'center', padding: '2rem' }}>
              <div>Loading policies...</div>
            </div>
          ) : (
            <table className="table">
              <thead>
                <tr>
                  <th>Title</th>
                  <th>Category</th>
                  <th>Version</th>
                  <th>Status</th>
                  <th>Effective Date</th>
                  <th>Last Updated</th>
                  <th>Actions</th>
                </tr>
              </thead>
              <tbody>
                {policies.map((policy) => (
                  <tr key={policy.policyId}>
                    <td>
                      <div>
                        <div className="policy-title">{policy.title}</div>
                        <div className="policy-url">{policy.policyUrl}</div>
                      </div>
                    </td>
                    <td>
                      <span className="category-badge">{policy.categoryName}</span>
                    </td>
                    <td>{policy.version}</td>
                    <td>
                      <span className={`status-badge ${policy.isPublished ? 'status-approved' : 'status-pending'}`}>
                        {policy.isPublished ? 'Published' : 'Draft'}
                      </span>
                    </td>
                    <td>{policy.effectiveDate ? new Date(policy.effectiveDate).toLocaleDateString() : '-'}</td>
                    <td>{new Date(policy.updatedAt).toLocaleDateString()}</td>
                    <td>
                      <div className="action-buttons">
                        <button 
                          className="btn btn-sm btn-secondary"
                          onClick={() => handleEditPolicy(policy)}
                        >
                          Edit
                        </button>
                        <button 
                          className={`btn btn-sm ${policy.isPublished ? 'btn-secondary' : 'btn-success'}`}
                          onClick={() => handleTogglePublish(policy.policyId)}
                        >
                          {policy.isPublished ? 'Unpublish' : 'Publish'}
                        </button>
                        <button 
                          className="btn btn-sm btn-danger"
                          onClick={() => handleDeletePolicy(policy.policyId)}
                        >
                          Delete
                        </button>
                      </div>
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          )}
        </div>
      </div>

      {/* Create/Edit Modal */}
      {showCreateModal && (
        <div className="modal-overlay">
          <div className="modal">
            <div className="modal-header">
              <h3>{editingPolicy ? 'Edit Policy' : 'Create Policy'}</h3>
              <button 
                className="modal-close"
                onClick={() => {
                  setShowCreateModal(false);
                  setEditingPolicy(null);
                }}
              >
                ×
              </button>
            </div>
            <div className="modal-body">
              <form>
                <div className="form-group">
                  <label className="form-label">Title</label>
                  <input 
                    type="text" 
                    className="form-input"
                    defaultValue={editingPolicy?.title || ''}
                    placeholder="Enter policy title"
                  />
                </div>
                <div className="form-group">
                  <label className="form-label">Category</label>
                  <select className="form-input form-select" defaultValue={editingPolicy?.categoryId || ''}>
                    <option value="">Select a category</option>
                    {categories.map(category => (
                      <option key={category.categoryId} value={category.categoryId}>
                        {category.name}
                      </option>
                    ))}
                  </select>
                </div>
                <div className="form-group">
                  <label className="form-label">Policy URL</label>
                  <input 
                    type="url" 
                    className="form-input"
                    defaultValue={editingPolicy?.url || ''}
                    placeholder="https://company.com/policies/..."
                  />
                </div>
                <div className="form-group">
                  <label className="form-label">Version</label>
                  <input 
                    type="text" 
                    className="form-input"
                    defaultValue={editingPolicy?.version || ''}
                    placeholder="1.0"
                  />
                </div>
                <div className="form-group">
                  <label className="form-label">Effective Date</label>
                  <input 
                    type="date" 
                    className="form-input"
                    defaultValue={editingPolicy?.effectiveDate || ''}
                  />
                </div>
                <div className="form-group">
                  <label className="form-label">Summary</label>
                  <textarea 
                    className="form-input form-textarea"
                    placeholder="Brief description of the policy"
                  ></textarea>
                </div>
              </form>
            </div>
            <div className="modal-footer">
              <button 
                className="btn btn-secondary"
                onClick={() => {
                  setShowCreateModal(false);
                  setEditingPolicy(null);
                }}
              >
                Cancel
              </button>
              <button className="btn btn-primary">
                {editingPolicy ? 'Update Policy' : 'Create Policy'}
              </button>
            </div>
          </div>
        </div>
      )}
    </div>
  );
}
