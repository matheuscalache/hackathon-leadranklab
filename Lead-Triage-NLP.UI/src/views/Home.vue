<template>
  <div class="home-page">
    <div class="hero">
      <h1>Welcome to Lead Triage NLP</h1>
      <p class="hero-subtitle">
        Intelligent lead prioritization using Natural Language Processing and TF-IDF scoring
      </p>
    </div>

    <div class="cards">
      <div class="card">
        <div class="card-icon">📊</div>
        <h3>Contact Requests</h3>
        <p>View and manage incoming leads with AI-powered priority scoring based on message content and sentiment analysis.</p>
        <router-link to="/contact-leads" class="card-link">View Leads →</router-link>
      </div>

      <div class="card">
        <div class="card-icon">📚</div>
        <h3>Vocabulary</h3>
        <p>Explore the vocabulary terms and weights used to calculate intent scores and prioritize contact requests.</p>
        <router-link to="/vocabulary" class="card-link">Browse Vocabulary →</router-link>
      </div>

      <div class="card">
        <div class="card-icon">🧮</div>
        <h3>TF-IDF Scoring</h3>
        <p>Learn how TF-IDF (Term Frequency-Inverse Document Frequency) works and how it's applied to lead triage.</p>
        <router-link to="/tfidf" class="card-link">Learn More →</router-link>
      </div>
    </div>

    <div class="info-section">
      <h2>How It Works</h2>
      <div class="steps">
        <div class="step">
          <div class="step-number">1</div>
          <div class="step-content">
            <h4>Message Analysis</h4>
            <p>Contact requests are analyzed using NLP techniques to extract meaningful terms and assess sentiment.</p>
          </div>
        </div>
        <div class="step">
          <div class="step-number">2</div>
          <div class="step-content">
            <h4>Intent Scoring</h4>
            <p>TF-IDF scoring calculates the relevance and intent level of each message based on vocabulary weights.</p>
          </div>
        </div>
        <div class="step">
          <div class="step-number">3</div>
          <div class="step-content">
            <h4>Prioritization</h4>
            <p>Leads are automatically prioritized, helping your team focus on high-intent prospects first.</p>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
export default {
  name: 'Home'
};
</script>

<style scoped>
.home-page {
  max-width: 1200px;
  margin: 0 auto;
}

.hero {
  text-align: center;
  padding: 60px 20px 40px;
}

.hero h1 {
  font-size: 48px;
  font-weight: 700;
  margin: 0 0 16px;
  background: linear-gradient(135deg, #1d4ed8 0%, #7c3aed 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
}

.hero-subtitle {
  font-size: 18px;
  color: #6b7280;
  max-width: 600px;
  margin: 0 auto;
  line-height: 1.6;
}

.cards {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(300px, 1fr));
  gap: 24px;
  padding: 20px 0 40px;
}

.card {
  background: #ffffff;
  border-radius: 12px;
  padding: 32px 24px;
  box-shadow: 0 1px 3px rgba(15, 23, 42, 0.08);
  transition: transform 0.2s, box-shadow 0.2s;
}

.card:hover {
  transform: translateY(-4px);
  box-shadow: 0 4px 12px rgba(15, 23, 42, 0.15);
}

.card-icon {
  font-size: 48px;
  margin-bottom: 16px;
}

.card h3 {
  font-size: 20px;
  font-weight: 600;
  margin: 0 0 12px;
  color: #111827;
}

.card p {
  font-size: 14px;
  color: #6b7280;
  line-height: 1.6;
  margin: 0 0 16px;
}

.card-link {
  display: inline-flex;
  align-items: center;
  color: #1d4ed8;
  font-size: 14px;
  font-weight: 500;
  text-decoration: none;
}

.card-link:hover {
  text-decoration: underline;
}

.info-section {
  background: #ffffff;
  border-radius: 12px;
  padding: 40px 32px;
  margin-bottom: 40px;
  box-shadow: 0 1px 3px rgba(15, 23, 42, 0.08);
}

.info-section h2 {
  font-size: 28px;
  font-weight: 600;
  margin: 0 0 32px;
  text-align: center;
  color: #111827;
}

.steps {
  display: grid;
  gap: 24px;
}

.step {
  display: flex;
  gap: 20px;
  align-items: flex-start;
}

.step-number {
  flex-shrink: 0;
  width: 40px;
  height: 40px;
  border-radius: 50%;
  background: linear-gradient(135deg, #1d4ed8 0%, #7c3aed 100%);
  color: #ffffff;
  display: flex;
  align-items: center;
  justify-content: center;
  font-size: 18px;
  font-weight: 600;
}

.step-content h4 {
  font-size: 18px;
  font-weight: 600;
  margin: 0 0 8px;
  color: #111827;
}

.step-content p {
  font-size: 14px;
  color: #6b7280;
  margin: 0;
  line-height: 1.6;
}

@media (max-width: 768px) {
  .hero h1 {
    font-size: 32px;
  }

  .hero-subtitle {
    font-size: 16px;
  }

  .cards {
    grid-template-columns: 1fr;
  }

  .info-section {
    padding: 32px 20px;
  }
}
</style>
