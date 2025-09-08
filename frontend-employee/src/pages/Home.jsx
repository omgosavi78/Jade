import { useState, useEffect } from "react";
import "./Home.css";
import api from "../api/client";

export default function Home() {
  // 🔍 Search state
  const [search, setSearch] = useState("");
  const [categories, setCategories] = useState([]);
  const [faqs, setFaqs] = useState([]);
  const [isLoading, setIsLoading] = useState(true);
  const [error, setError] = useState('');

  // Load data on component mount
  useEffect(() => {
    loadData();
  }, []);

  const loadData = async () => {
    try {
      setIsLoading(true);
      const [categoriesData, faqsData] = await Promise.all([
        api.getCategories(),
        api.getFaqs()
      ]);
      setCategories(categoriesData);
      setFaqs(faqsData);
    } catch (err) {
      console.error('Error loading data:', err);
      setError('Failed to load data. Please try again.');
    } finally {
      setIsLoading(false);
    }
  };

  // 🆕 Enhanced updates with more details
  const updates = [
    { 
      id: 1, 
      title: "Travel Policy Updated", 
      description: "New guidelines for business travel expenses",
      date: "2 days ago",
      type: "policy"
    },
    { 
      id: 2, 
      title: "Remote Work Guidelines", 
      description: "Updated hybrid work arrangements",
      date: "1 week ago",
      type: "guideline"
    },
    { 
      id: 3, 
      title: "New Employee Onboarding", 
      description: "Streamlined process for new hires",
      date: "2 weeks ago",
      type: "process"
    }
  ];

  // Toggle FAQ expand
  const [openFaq, setOpenFaq] = useState(null);

  return (
    <div className="home-container">
      {/* Hero Section */}
      <div className="hero-section">
        <h1 className="hero-title">InfoSphere</h1>
        <p className="hero-subtitle">Policies, procedures, and resources in one place</p>
        
        {/* Enhanced Search */}
        <div className="search-container">
          <div className="search-bar">
            <input
              type="text"
              placeholder="Search policies, FAQs, procedures..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
            <button className="search-btn">Search</button>
          </div>
        </div>
      </div>

      {/* Quick Stats */}
      <div className="stats-grid">
        <div className="stat-card">
          <div className="stat-number">24</div>
          <div className="stat-label">Active Policies</div>
        </div>
        <div className="stat-card">
          <div className="stat-number">156</div>
          <div className="stat-label">FAQs</div>
        </div>
        <div className="stat-card">
          <div className="stat-number">8</div>
          <div className="stat-label">Departments</div>
        </div>
        <div className="stat-card">
          <div className="stat-number">12</div>
          <div className="stat-label">Recent Updates</div>
        </div>
      </div>

      {/* Categories Section */}
      <section className="section">
        <h2 className="section-title">Browse by Category</h2>
        {isLoading ? (
          <div style={{ textAlign: 'center', padding: '2rem' }}>
            <div>Loading categories...</div>
          </div>
        ) : (
          <div className="categories-grid">
            {categories.map((cat) => (
              <div key={cat.categoryId} className="category-card" style={{'--card-color': '#E5E7EB'}}>
                <h3 className="category-name">{cat.name}</h3>
                <p className="category-description">{cat.description}</p>
              </div>
            ))}
          </div>
        )}
      </section>

      {/* Recent Updates Section */}
      <section className="section">
        <h2 className="section-title">Recent Updates</h2>
        <div className="updates-grid">
          {updates.map((update) => (
            <div key={update.id} className="update-card">
              <div className="update-header">
                <span className={`update-type ${update.type}`}>{update.type}</span>
                <span className="update-date">{update.date}</span>
              </div>
              <h3 className="update-title">{update.title}</h3>
              <p className="update-description">{update.description}</p>
              <button className="update-btn">Read More</button>
            </div>
          ))}
        </div>
      </section>

      {/* FAQ Section */}
      <section className="section">
        <h2 className="section-title">Frequently Asked Questions</h2>
        {isLoading ? (
          <div style={{ textAlign: 'center', padding: '2rem' }}>
            <div>Loading FAQs...</div>
          </div>
        ) : (
          <div className="faq-container">
            {faqs.map((faq) => (
              <div
                key={faq.faqId}
                className={`faq-card ${openFaq === faq.faqId ? 'expanded' : ''}`}
                onClick={() => setOpenFaq(openFaq === faq.faqId ? null : faq.faqId)}
              >
                <div className="faq-header">
                  <div className="faq-question">
                    <span className="faq-category">{faq.categoryName}</span>
                    <strong>{faq.question}</strong>
                  </div>
                  <span className="faq-toggle">{openFaq === faq.faqId ? '−' : '+'}</span>
                </div>
                {openFaq === faq.faqId && (
                  <div className="faq-answer">
                    <div dangerouslySetInnerHTML={{ __html: faq.answerHtml }} />
                  </div>
                )}
              </div>
            ))}
          </div>
        )}
      </section>

      {/* Contribution Section */}
      <section className="contribute-section">
        <div className="contribute-card">
          <h3>Have a Suggestion?</h3>
          <p>Help us improve InfoSphere by suggesting new articles or policy updates</p>
          <button className="contribute-btn" onClick={() => alert("Redirect to Contribution Page")}>Suggest Content</button>
        </div>
      </section>
    </div>
  );
}
