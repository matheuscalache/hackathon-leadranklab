<template>
  <div class="tfidf-page">
    <div class="page-header">
      <h1>Understanding TF-IDF</h1>
      <p class="page-subtitle">
        Learn how Term Frequency-Inverse Document Frequency scoring works
      </p>
    </div>

    <div class="content-section">
      <h2>What is Natural Language Processing?</h2>
      <p>
        Natural Language Processing (NLP) is defined as the interaction between computers and human language. 
        Human language is messy, and there are many different ways of saying the same thing. NLP helps computers 
        understand, interpret, and generate human language in a way that is meaningful and useful.
      </p>
      <p>
        In this lead triage system, NLP techniques are applied to analyze and prioritize incoming contact requests 
        based on the content of their messages.
      </p>
    </div>

    <div class="content-section">
      <h2>What is TF-IDF?</h2>
      <p>
        TF-IDF (Term Frequency-Inverse Document Frequency) is a numerical statistic that reflects how important 
        a word is to a document in a collection or corpus. It is commonly used in information retrieval and text mining.
      </p>
      <p>
        The TF-IDF value increases proportionally to the number of times a word appears in the document, but is 
        offset by the frequency of the word in the corpus. This helps to adjust for the fact that some words 
        appear more frequently in general.
      </p>
    </div>

    <div class="content-section">
      <h2>The Mathematics Behind TF-IDF</h2>
      
      <div class="formula-block">
        <h3>1. Term Frequency (TF)</h3>
        <p>Measures how frequently a term appears in a document:</p>
        <div class="formula">
          $$ \text{TF}(t, d) = \frac{\text{Number of times term } t \text{ appears in document } d}{\text{Total number of terms in document } d} $$
        </div>
      </div>

      <div class="formula-block">
        <h3>2. Inverse Document Frequency (IDF)</h3>
        <p>Measures how important a term is across all documents:</p>
        <div class="formula">
          $$ \text{IDF}(t, D) = \log\left(\frac{\text{Total number of documents } |D|}{\text{Number of documents containing term } t}\right) $$
        </div>
        <p class="formula-note">
          Terms that appear in many documents have lower IDF values, while rare terms have higher IDF values.
        </p>
      </div>

      <div class="formula-block">
        <h3>3. TF-IDF Score</h3>
        <p>The final TF-IDF score is calculated by multiplying TF and IDF:</p>
        <div class="formula">
          $$ \text{TF-IDF}(t, d, D) = \text{TF}(t, d) \times \text{IDF}(t, D) $$
        </div>
      </div>
    </div>

    <div class="content-section">
      <h2>How TF-IDF is Applied in Lead Triage</h2>
      
      <div class="application-steps">
        <div class="step-card">
          <div class="step-number">1</div>
          <div class="step-content">
            <h4>Vocabulary Building</h4>
            <p>
              A predefined vocabulary of terms is created with associated weights and intent levels. 
              Terms like "purchase", "buy", "pricing" indicate high intent, while generic terms have lower weights.
            </p>
          </div>
        </div>

        <div class="step-card">
          <div class="step-number">2</div>
          <div class="step-content">
            <h4>Message Analysis</h4>
            <p>
              Each incoming contact request message is analyzed to identify which vocabulary terms appear 
              and how frequently they occur.
            </p>
          </div>
        </div>

        <div class="step-card">
          <div class="step-number">3</div>
          <div class="step-content">
            <h4>Score Calculation</h4>
            <p>
              For each message, a TF-IDF based intent score is calculated using the term frequencies 
              and the predefined vocabulary weights. The formula becomes:
            </p>
            <div class="inline-formula">
              $$ \text{Intent Score} = \sum_{t \in \text{vocabulary}} \text{TF-IDF}(t, d, D) \times \text{Weight}(t) $$
            </div>
            <p class="formula-note">
              where <em>d</em> is the message (document), <em>D</em> are all the messages (documents), and <em>Weight(t)</em> is the predefined weight for term <em>t</em>.
            </p>
          </div>
        </div>

        <div class="step-card">
          <div class="step-number">4</div>
          <div class="step-content">
            <h4>Prioritization</h4>
            <p>
              Leads are ranked by their intent scores. Higher scores indicate messages with more 
              high-intent terms, suggesting the contact is more likely to convert into a customer.
            </p>
          </div>
        </div>
      </div>
    </div>

    <div class="content-section">
      <h2>Example Calculation</h2>
      <div class="example-box">
        <p><strong>Sample Message:</strong> "I want to purchase your product. Can you send me pricing information?"</p>
        
        <p><strong>Identified Terms:</strong></p>
        <ul>
          <li>"purchase" - <span class="vocab-term">Weight: 0.95</span>, Frequency: 1</li>
          <li>"product" - <span class="vocab-term">Weight: 0.60</span>, Frequency: 1</li>
          <li>"pricing" - <span class="vocab-term">Weight: 0.90</span>, Frequency: 1</li>
          <li>"information" - <span class="vocab-term">Weight: 0.30</span>, Frequency: 1</li>
          <li>"want" - <span class="non-vocab-term">Weight: 0.00</span> (not in vocabulary), Frequency: 1</li>
          <li>"send" - <span class="non-vocab-term">Weight: 0.00</span> (not in vocabulary), Frequency: 1</li>
        </ul>

        <p><strong>Intent Score Calculation:</strong></p>
        <div class="calculation">
          $$ \text{Intent Score} = (1 \times 0.95) + (1 \times 0.60) + (1 \times 0.90) + (1 \times 0.30) $$
          $$ \text{Intent Score} = 2.75 $$
        </div>

        <p class="result">
          This high intent score would prioritize this lead near the top of the list, 
          indicating a strong likelihood of conversion. Note that terms not in the vocabulary 
          (like "want" and "send") are still identified but don't contribute to the score.
          Additionally, function words like "I", "to", "your", "Can", "you", and "me" 
          (pronouns, prepositions, and auxiliary verbs) are typically filtered out as "stop words" 
          during NLP processing because they provide grammatical structure but carry little semantic meaning 
          for intent classification.
        </p>
      </div>
    </div>

    <div class="content-section">
      <h2>Why TF-IDF for Lead Triage?</h2>
      <div class="benefits-grid">
        <div class="benefit-card">
          <div class="benefit-icon">⚡</div>
          <h4>Fast to Implement</h4>
          <p>Simple algorithm that can be deployed quickly without extensive training data</p>
        </div>
        <div class="benefit-card">
          <div class="benefit-icon">🎯</div>
          <h4>No Training Required</h4>
          <p>Works with predefined vocabulary, no need for labeled training data</p>
        </div>
        <div class="benefit-card">
          <div class="benefit-icon">📈</div>
          <h4>Linear Scalability</h4>
          <p>Easy to integrate with scoring systems and scales linearly</p>
        </div>
        <div class="benefit-card">
          <div class="benefit-icon">🔍</div>
          <h4>Transparent Results</h4>
          <p>Results can be easily interpreted, explained, and demonstrated</p>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { onMounted, onUnmounted } from 'vue';

export default {
  name: 'TfIdf',
  setup() {
    const loadMathJax = () => {
      if (!window.MathJax) {
        const script = document.createElement('script');
        script.src = 'https://cdn.jsdelivr.net/npm/mathjax@3/es5/tex-mml-chtml.js';
        script.async = true;
        document.head.appendChild(script);
      } else {
        window.MathJax.typesetPromise();
      }
    };

    onMounted(() => {
      loadMathJax();
    });

    onUnmounted(() => {
      // Cleanup if needed
    });

    return {};
  }
};
</script>

<style scoped>
.tfidf-page {
  max-width: 900px;
  margin: 0 auto;
}

.page-header {
  margin-bottom: 32px;
}

.page-header h1 {
  font-size: 32px;
  font-weight: 700;
  margin: 0 0 8px;
  color: #111827;
}

.page-subtitle {
  font-size: 14px;
  color: #6b7280;
  margin: 0;
}

.content-section {
  background: #ffffff;
  border-radius: 10px;
  padding: 32px;
  margin-bottom: 24px;
  box-shadow: 0 1px 3px rgba(15, 23, 42, 0.08);
}

.content-section h2 {
  font-size: 24px;
  font-weight: 600;
  margin: 0 0 16px;
  color: #111827;
}

.content-section p {
  font-size: 14px;
  line-height: 1.7;
  color: #374151;
  margin: 0 0 16px;
}

.content-section p:last-child {
  margin-bottom: 0;
}

.content-section ul {
  margin: 16px 0;
  padding-left: 24px;
}

.content-section li {
  font-size: 14px;
  line-height: 1.7;
  color: #374151;
  margin-bottom: 8px;
}

.formula-block {
  margin: 24px 0;
  padding: 20px;
  background: #f9fafb;
  border-radius: 8px;
  border-left: 4px solid #1d4ed8;
}

.formula-block h3 {
  font-size: 18px;
  font-weight: 600;
  margin: 0 0 12px;
  color: #111827;
}

.formula-block p {
  margin-bottom: 12px;
}

.formula {
  padding: 16px;
  background: #ffffff;
  border-radius: 6px;
  text-align: center;
  font-size: 16px;
  overflow-x: auto;
}

.inline-formula {
  padding: 12px;
  background: #ffffff;
  border-radius: 6px;
  text-align: center;
  margin: 12px 0;
  overflow-x: auto;
}

.formula-note {
  font-size: 13px;
  color: #6b7280;
  font-style: italic;
  margin-top: 8px;
}

.application-steps {
  display: grid;
  gap: 20px;
  margin-top: 24px;
}

.step-card {
  display: flex;
  gap: 20px;
  padding: 20px;
  background: #f9fafb;
  border-radius: 8px;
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
  font-size: 16px;
  font-weight: 600;
  margin: 0 0 8px;
  color: #111827;
}

.step-content p {
  margin: 0;
  font-size: 14px;
}

.example-box {
  background: #eff6ff;
  border: 1px solid #bfdbfe;
  border-radius: 8px;
  padding: 24px;
  margin-top: 16px;
}

.example-box p {
  margin-bottom: 12px;
}

.example-box strong {
  color: #1e40af;
}

.calculation {
  padding: 16px;
  background: #ffffff;
  border-radius: 6px;
  text-align: center;
  margin: 16px 0;
}

.result {
  padding: 12px;
  background: #dcfce7;
  border: 1px solid #86efac;
  border-radius: 6px;
  color: #166534;
  font-weight: 500;
  margin-top: 16px;
}

.benefits-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 16px;
  margin-top: 24px;
}

.benefit-card {
  padding: 20px;
  background: #f9fafb;
  border-radius: 8px;
  text-align: center;
}

.benefit-icon {
  font-size: 32px;
  margin-bottom: 12px;
}

.benefit-card h4 {
  font-size: 14px;
  font-weight: 600;
  margin: 0 0 8px;
  color: #111827;
}

.benefit-card p {
  font-size: 13px;
  color: #6b7280;
  margin: 0;
  line-height: 1.5;
}

.vocab-term {
  color: #1e40af;
  font-weight: 600;
}

.non-vocab-term {
  color: #6b7280;
  font-weight: 600;
}

@media (max-width: 768px) {
  .content-section {
    padding: 24px 20px;
  }

  .step-card {
    flex-direction: column;
    align-items: center;
    text-align: center;
  }

  .benefits-grid {
    grid-template-columns: 1fr;
  }
}
</style>
