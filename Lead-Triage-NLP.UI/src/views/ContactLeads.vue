<template>
  <div class="page">
    <h1>Lead triage - TF-IDF scoring</h1>
    <p class="subheading">
      Prioritized list of incoming leads based on TF-IDF and rule based intent scoring.
    </p>

    <div class="filters">
      <div class="filter-group">
        <label>Sentiment</label>
        <select v-model="filters.sentiment">
          <option value="">All</option>
          <option value="0">High</option>
          <option value="1">Medium</option>
          <option value="2">Neutral</option>
          <option value="3">Medium Low</option>
          <option value="4">Low</option>
        </select>
      </div>

      <div class="filter-group">
        <label>Score range</label>
        <div class="filter-row">
          <input 
            type="number" 
            v-model.number="filters.scoreMin" 
            placeholder="Min" 
            min="0" 
            max="1" 
            step="0.01" 
          />
          <span>to</span>
          <input 
            type="number" 
            v-model.number="filters.scoreMax" 
            placeholder="Max" 
            min="0" 
            max="1" 
            step="0.01" 
          />
        </div>
      </div>

      <div class="filter-group">
        <label>Created from</label>
        <input type="date" v-model="filters.dateFrom" />
      </div>

      <div class="filter-group">
        <label>Created to</label>
        <input type="date" v-model="filters.dateTo" />
      </div>

      <div class="filter-group">
        <label>Status</label>
        <select v-model="filters.status">
          <option value="">All</option>
          <option value="open">Open</option>
          <option value="archived">Archived</option>
        </select>
      </div>

      <div class="filters-actions">
        <button class="btn secondary" @click="clearFilters">Clear filters</button>
        <button class="btn primary" @click="applyFilters">Apply filters</button>
      </div>
    </div>

    <div v-if="loading" class="loading-message">Loading leads...</div>
    <div v-else-if="error" class="error-message">{{ error }}</div>

    <div class="table-container" v-else>
      <table>
        <thead>
          <tr>
            <th>#</th>
            <th class="sortable" :class="{ active: sortKey === 'IntentScore' }" @click="sort('IntentScore')">
              <span>Score<span class="sort-indicator">{{ getSortIndicator('IntentScore') }}</span></span>
            </th>
            <th class="sortable" :class="{ active: sortKey === 'Sentiment' }" @click="sort('IntentScore')">
              <span>Sentiment<span class="sort-indicator">{{ getSortIndicator('IntentScore') }}</span></span>
            </th>
            <th class="sortable" :class="{ active: sortKey === 'Email' }" @click="sort('Email')">
              <span>Contact details<span class="sort-indicator">{{ getSortIndicator('Email') }}</span></span>
            </th>
            <th class="sortable" :class="{ active: sortKey === 'DateCreated' }" @click="sort('DateCreated')">
              <span>Created at<span class="sort-indicator">{{ getSortIndicator('DateCreated') }}</span></span>
            </th>
            <th>Message</th>
            <th>Actions</th>
          </tr>
        </thead>
        <tbody>
          <tr 
            v-for="(lead, index) in sortedLeads" 
            :key="`${lead.Id}-${index}`" 
            :class="{ archived: lead.IsArchived }"
          >
            <td>{{ (currentPage - 1) * pageSize + index + 1 }}</td>
            <td>
              <span :class="['score-pill', getScoreClass(lead.IntentScore)]">
                {{ lead.IntentScore != null ? lead.IntentScore.toFixed(2) : 'N/A' }}
              </span>
            </td>
            <td>
              <span :class="['badge', getSentimentClass(lead.Sentiment)]">{{ getSentimentDisplay(lead.Sentiment) }}</span>
            </td>
            <td>
              <div class="contact-details">
                <a 
                  :href="`mailto:${lead.Email}`" 
                  class="email-link" 
                  :class="{ disabled: lead.IsArchived }"
                >
                  {{ lead.Email }}
                </a>
                <span v-if="lead.PhoneNumber" class="phone-number">{{ lead.PhoneNumber }}</span>
              </div>
            </td>
            <td>{{ formatDate(lead.DateCreated) }}</td>
            <td>
              <button class="link-button" @click="openMessageModal(lead)">
                View message
              </button>
            </td>
            <td>
              <div class="actions-wrapper">
                <label class="archive-checkbox">
                  <input 
                    type="checkbox" 
                    :checked="lead.IsArchived"
                    @change="updateArchiveStatus(lead, $event.target.checked)"
                  />
                  <span>Archive</span>
                </label>
                <button 
                  class="action-btn" 
                  @click="openTermsModal(lead)"
                >
                  View terms
                </button>
                <div class="dropdown">
                  <button 
                    class="action-btn dropdown-toggle"
                    @click.stop="toggleDropdown(lead.Id)"
                  >
                    More actions ▾
                  </button>
                  <div 
                    v-if="openDropdownId === lead.Id" 
                    class="dropdown-menu"
                    @click.stop
                  >
                    <button 
                      class="dropdown-item"
                      :disabled="lead.IsArchived"
                      @click="replyToLead(lead)"
                    >
                      Reply
                    </button>
                  </div>
                </div>
              </div>
            </td>
          </tr>
        </tbody>
      </table>
      <div class="table-footer">
        <div>
          <span>{{ totalCount }} leads</span>
          <span class="summary-chip">High: {{ summaryStats.high }}</span>
          <span class="summary-chip">Medium: {{ summaryStats.medium }}</span>
          <span class="summary-chip">Neutral: {{ summaryStats.neutral }}</span>
          <span class="summary-chip">Medium Low: {{ summaryStats.mediumLow }}</span>
          <span class="summary-chip">Low: {{ summaryStats.low }}</span>
        </div>
      </div>

      <div class="pagination" v-if="totalPages > 1">
        <button 
          class="pagination-btn" 
          :disabled="!hasPreviousPage"
          @click="goToPage(currentPage - 1)"
        >
          ← Previous
        </button>
        
        <div class="pagination-info">
          <span class="page-number">Page {{ currentPage }} of {{ totalPages }}</span>
          <span class="item-count">{{ totalCount }} total leads</span>
        </div>
        
        <button 
          class="pagination-btn" 
          :disabled="!hasNextPage"
          @click="goToPage(currentPage + 1)"
        >
          Next →
        </button>
      </div>
    </div>
  </div>

  <!-- Message Modal -->
  <div 
    class="modal-backdrop" 
    v-if="selectedLead" 
    @click.self="closeMessageModal"
  >
    <div class="modal">
      <div class="modal-header">
        <div class="modal-title">Lead message</div>
        <button class="modal-close" @click="closeMessageModal" aria-label="Close message">×</button>
      </div>
      <div class="modal-body">
        <div class="modal-meta">
          {{ selectedLead.Email }} · {{ selectedLead.PhoneNumber }} · {{ formatDate(selectedLead.DateCreated) }} · 
          Score {{ selectedLead.IntentScore != null ? selectedLead.IntentScore.toFixed(2) : 'N/A' }}
        </div>
        <div>{{ selectedLead.Message }}</div>
      </div>
    </div>
  </div>

  <!-- Terms Modal -->
  <div 
    class="modal-backdrop" 
    v-if="selectedLeadTerms" 
    @click.self="closeTermsModal"
  >
    <div class="modal modal-wide">
      <div class="modal-header">
        <div class="modal-title">Identified Terms & TF-IDF Scores</div>
        <button class="modal-close" @click="closeTermsModal" aria-label="Close terms">×</button>
      </div>
      <div class="modal-body">
        <div class="modal-meta">
          {{ selectedLeadTerms.lead.Email }} · Score {{ selectedLeadTerms.lead.IntentScore != null ? selectedLeadTerms.lead.IntentScore.toFixed(2) : 'N/A' }}
        </div>
        
        <div class="highlighted-message">
          <div class="message-label">Message:</div>
          <div class="message-text" v-html="getHighlightedMessage(selectedLeadTerms.lead.Message, selectedLeadTerms.terms)"></div>
        </div>
        
        <div class="terms-section-title">Identified Terms</div>
        
        <div v-if="selectedLeadTerms.terms.length === 0" class="empty-terms">
          No terms data available for this lead.
        </div>
        <div v-else class="terms-list">
          <div 
            v-for="term in selectedLeadTerms.terms" 
            :key="term.Term"
            class="term-item"
            :class="[getTermCategoryClass(term), { 'in-vocabulary': term.IsVocabularyTerm }]"
          >
            <div class="term-header">
              <span class="term-name">{{ term.Term }}</span>
              <span v-if="term.IsVocabularyTerm" class="vocabulary-badge">In Vocabulary</span>
              <span v-if="term.TermIntent?.CategoryDisplay" :class="['category-badge', getCategoryBadgeClass(term)]">{{ term.TermIntent.CategoryDisplay }}</span>
            </div>
            <div class="term-stats">
              <div class="term-stat">
                <span class="stat-label">Weight:</span>
                <span class="stat-value">{{ formatWeight(term) }}</span>
              </div>
              <div class="term-stat">
                <span class="stat-label">TF-IDF:</span>
                <span class="stat-value">{{ term.TF_IDF_Score?.toFixed(4) || 'N/A' }}</span>
              </div>
              <div class="term-stat">
                <span class="stat-label">Sentiment Score:</span>
                <span class="stat-value">{{ term.SentimentScore?.toFixed(4) || 'N/A' }}</span>
              </div>
            </div>
          </div>
        </div>
      </div>
    </div>
  </div>
</template>

<script>
import { ref, computed, onMounted } from 'vue';

export default {
  name: 'ContactLeads',
  setup() {
    const leads = ref([]);
    const loading = ref(false);
    const error = ref(null);
    const selectedLead = ref(null);
    const selectedLeadTerms = ref(null);
    const openDropdownId = ref(null);
    
    const filters = ref({
      sentiment: '',
      scoreMin: null,
      scoreMax: null,
      dateFrom: '',
      dateTo: '',
      status: ''
    });

    const sortKey = ref('IntentScore');
    const sortDirection = ref('desc');

    // Pagination state
    const currentPage = ref(1);
    const pageSize = ref(10);
    const totalCount = ref(0);
    const totalPages = ref(0);
    const hasNextPage = ref(false);
    const hasPreviousPage = ref(false);

    // Statistics state
    const summaryStats = ref({
      high: 0,
      medium: 0,
      neutral: 0,
      mediumLow: 0,
      low: 0
    });

    // API Configuration - uses environment variable
    const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || '/api';
    const API_URL = `${API_BASE_URL}/contact-leads`;

    // Fetch statistics from API
    const fetchStatistics = async () => {
      try {
        const STATS_URL = `${API_BASE_URL}/contact-leads/statistics`;
        const response = await fetch(STATS_URL);
        
        if (!response.ok) {
          console.error('Failed to fetch statistics');
          return;
        }
        
        const data = await response.json();
        summaryStats.value = {
          high: data.HighSentiment || 0,
          medium: data.MediumSentiment || 0,
          neutral: data.NeutralSentiment || 0,
          mediumLow: data.MediumLowSentiment || 0,
          low: data.LowSentiment || 0
        };
      } catch (err) {
        console.error('Error fetching statistics:', err);
      }
    };

    // Fetch leads from API with pagination and sorting
    const fetchLeads = async (page = 1) => {
      loading.value = true;
      error.value = null;
      
      try {
        const sortField = sortKey.value;
        const sortOrder = sortDirection.value === 'asc' ? 'Ascending' : 'Descending';
        
        // Build query params with filters
        const params = new URLSearchParams({
          page: page.toString(),
          pageSize: pageSize.value.toString(),
          sortBy: sortField,
          sortOrder: sortOrder
        });
        
        // Add filter parameters if they have values
        if (filters.value.sentiment !== '') {
          // Map numeric sentiment to enum string
          const sentimentMap = {
            '0': 'High',
            '1': 'Medium',
            '2': 'Neutral',
            '3': 'MediumLow',
            '4': 'Low'
          };
          params.append('sentiment', sentimentMap[filters.value.sentiment]);
        }
        
        if (filters.value.scoreMin !== null && filters.value.scoreMin !== '') {
          params.append('scoreMin', filters.value.scoreMin.toString());
        }
        
        if (filters.value.scoreMax !== null && filters.value.scoreMax !== '') {
          params.append('scoreMax', filters.value.scoreMax.toString());
        }
        
        if (filters.value.dateFrom) {
          params.append('dateFrom', filters.value.dateFrom);
        }
        
        if (filters.value.dateTo) {
          params.append('dateTo', filters.value.dateTo);
        }
        
        if (filters.value.status === 'open') {
          params.append('isArchived', 'false');
        } else if (filters.value.status === 'archived') {
          params.append('isArchived', 'true');
        }
        
        const PAGINATED_URL = `${API_URL}?${params.toString()}`;
        const response = await fetch(PAGINATED_URL);
        
        if (!response.ok) {
          throw new Error(`HTTP error! status: ${response.status}`);
        }
        
        const data = await response.json();
        
        // Handle paginated response
        if (Array.isArray(data)) {
          // Old format - array of items directly
          leads.value = data.map(lead => ({ 
            ...lead, 
            IsArchived: lead.IsArchived || lead.isArchived || false,
            DateArchived: lead.DateArchived || lead.dateArchived || null
          }));
          currentPage.value = 1;
          totalCount.value = data.length;
          totalPages.value = 1;
          hasNextPage.value = false;
          hasPreviousPage.value = false;
        } else if (data.Items && Array.isArray(data.Items)) {
          // Paginated format
          leads.value = data.Items.map(lead => ({ 
            ...lead, 
            IsArchived: lead.IsArchived || lead.isArchived || false,
            DateArchived: lead.DateArchived || lead.dateArchived || null
          }));
          currentPage.value = data.Page || 1;
          totalCount.value = data.TotalCount || data.Items.length;
          totalPages.value = data.TotalPages || 1;
          hasNextPage.value = data.HasNextPage || false;
          hasPreviousPage.value = data.HasPreviousPage || false;
        } else {
          // Fallback
          leads.value = [];
          currentPage.value = 1;
          totalCount.value = 0;
          totalPages.value = 1;
          hasNextPage.value = false;
          hasPreviousPage.value = false;
        }
      } catch (err) {
        error.value = `Failed to load leads: ${err.message}`;
        console.error('Error fetching leads:', err);
      } finally {
        loading.value = false;
      }
    };

    // Navigate to a specific page
    const goToPage = (page) => {
      if (page >= 1 && page <= totalPages.value) {
        fetchLeads(page);
      }
    };

    const formatDate = (isoString) => {
      const d = new Date(isoString);
      const options = {
        year: 'numeric',
        month: 'short',
        day: '2-digit',
        hour: '2-digit',
        minute: '2-digit'
      };
      return d.toLocaleString(undefined, options);
    };

    const getScoreClass = (score) => {
      if (score == null) return 'score-neutral';
      if (score >= 20) return 'score-high';
      if (score >= 10) return 'score-medium';
      if (score >= 0) return 'score-neutral';
      if (score >= -30) return 'score-medium-low';
      return 'score-low';
    };

    const getSentimentDisplay = (sentiment) => {
      if (sentiment == null) return 'N/A';
      const sentimentMap = {
        0: 'High',
        1: 'Medium',
        2: 'Neutral',
        3: 'Medium Low',
        4: 'Low'
      };
      return sentimentMap[sentiment] || 'Unknown';
    };

    const getSentimentClass = (sentiment) => {
      if (sentiment == null) return 'score-neutral';
      const classMap = {
        0: 'score-high',
        1: 'score-medium',
        2: 'score-neutral',
        3: 'score-medium-low',
        4: 'score-low'
      };
      return classMap[sentiment] || '';
    };

    const filteredLeads = computed(() => {
      // Only apply client-side status filter (done/open) for now
      // All other filters are handled server-side
      return leads.value.filter(lead => {
        if (filters.value.status) {
          if (filters.value.status === 'done' && !lead.done) return false;
          if (filters.value.status === 'open' && lead.done) return false;
        }
        return true;
      });
    });

    const sortedLeads = computed(() => {
      // Sorting is handled server-side, just apply client-side status filter
      return filteredLeads.value;
    });

    const sort = (key) => {
      if (sortKey.value === key) {
        sortDirection.value = sortDirection.value === 'asc' ? 'desc' : 'asc';
      } else {
        sortKey.value = key;
        sortDirection.value = key === 'DateCreated' ? 'desc' : (key === 'IntentScore' ? 'desc' : 'asc');
      }
      // Fetch data with new sort parameters
      fetchLeads(currentPage.value);
    };

    const getSortIndicator = (key) => {
      if (sortKey.value !== key) return '▲▼';
      return sortDirection.value === 'asc' ? '▲' : '▼';
    };

    const clearFilters = () => {
      filters.value = {
        sentiment: '',
        scoreMin: null,
        scoreMax: null,
        dateFrom: '',
        dateTo: '',
        status: ''
      };
      // Fetch data with cleared filters
      fetchLeads(1);
    };

    const applyFilters = () => {
      // Reset to page 1 when applying filters
      fetchLeads(1);
    };

    const openMessageModal = (lead) => {
      selectedLead.value = lead;
    };

    const closeMessageModal = () => {
      selectedLead.value = null;
    };

    const openTermsModal = (lead) => {
      // Log the terms to debug the structure
      console.log('Lead Terms:', lead.Terms);
      if (lead.Terms && lead.Terms.length > 0) {
        console.log('First term structure:', lead.Terms[0]);
      }
      
      selectedLeadTerms.value = {
        lead: lead,
        terms: lead.Terms || []
      };
      openDropdownId.value = null;
    };

    const formatWeight = (term) => {
      // Try multiple ways to access the weight
      if (term.TermIntent && typeof term.TermIntent.Weight !== 'undefined') {
        return term.TermIntent.Weight.toFixed(4);
      }
      if (term.TermIntent && typeof term.TermIntent.weight !== 'undefined') {
        return term.TermIntent.weight.toFixed(4);
      }
      if (typeof term.Weight !== 'undefined') {
        return term.Weight.toFixed(4);
      }
      if (typeof term.weight !== 'undefined') {
        return term.weight.toFixed(4);
      }
      return 'N/A';
    };

    const getTermCategoryClass = (term) => {
      // Get the weight value
      let weight = 0;
      if (term.TermIntent && typeof term.TermIntent.Weight !== 'undefined') {
        weight = term.TermIntent.Weight;
      } else if (term.TermIntent && typeof term.TermIntent.weight !== 'undefined') {
        weight = term.TermIntent.weight;
      } else if (typeof term.Weight !== 'undefined') {
        weight = term.Weight;
      } else if (typeof term.weight !== 'undefined') {
        weight = term.weight;
      }

      // Return class based on weight ranges matching C# TermIntentCategory
      if (weight >= 0.6 && weight <= 1.0) return 'term-super-intent';
      if (weight >= 0.1 && weight < 0.6) return 'term-intent';
      if (weight === 0.0) return 'term-neutral';
      if (weight > -0.5 && weight < 0.0) return 'term-negative';
      if (weight >= -1.0 && weight <= -0.5) return 'term-super-negative';
      return 'term-neutral';
    };

    const getCategoryBadgeClass = (term) => {
      // Get the weight value
      let weight = 0;
      if (term.TermIntent && typeof term.TermIntent.Weight !== 'undefined') {
        weight = term.TermIntent.Weight;
      } else if (term.TermIntent && typeof term.TermIntent.weight !== 'undefined') {
        weight = term.TermIntent.weight;
      } else if (typeof term.Weight !== 'undefined') {
        weight = term.Weight;
      } else if (typeof term.weight !== 'undefined') {
        weight = term.weight;
      }

      // Return badge class matching sentiment/score colors
      if (weight >= 0.6 && weight <= 1.0) return 'badge-super-intent';
      if (weight >= 0.1 && weight < 0.6) return 'badge-intent';
      if (weight === 0.0) return 'badge-neutral';
      if (weight > -0.5 && weight < 0.0) return 'badge-negative';
      if (weight >= -1.0 && weight <= -0.5) return 'badge-super-negative';
      return 'badge-neutral';
    };

    const getHighlightedMessage = (message, terms) => {
      if (!message || !terms || terms.length === 0) return message;

      // Helper to escape regex special characters
      const escapeRegex = (str) => {
        return str.replace(/[.*+?^${}()|[\]\\]/g, '\\$&');
      };

      // Helper to escape HTML
      const escapeHtml = (str) => {
        return str
          .replace(/&/g, '&amp;')
          .replace(/</g, '&lt;')
          .replace(/>/g, '&gt;')
          .replace(/"/g, '&quot;')
          .replace(/'/g, '&#039;');
      };

      // Find all term positions in the message
      const termPositions = [];
      
      terms.forEach(term => {
        const escapedTerm = escapeRegex(term.Term);
        const regex = new RegExp(`\\b${escapedTerm}\\b`, 'gi');
        let match;
        
        while ((match = regex.exec(message)) !== null) {
          const categoryClass = getTermCategoryClass(term);
          termPositions.push({
            start: match.index,
            end: match.index + match[0].length,
            matchedText: match[0],
            categoryClass: categoryClass
          });
        }
      });

      // Sort by start position
      termPositions.sort((a, b) => a.start - b.start);

      // Remove overlapping terms (keep first occurrence)
      const filteredPositions = [];
      let lastEnd = -1;
      
      termPositions.forEach(pos => {
        if (pos.start >= lastEnd) {
          filteredPositions.push(pos);
          lastEnd = pos.end;
        }
      });

      // Build highlighted HTML
      let result = '';
      let lastIndex = 0;

      filteredPositions.forEach(pos => {
        // Add text before the term
        result += escapeHtml(message.substring(lastIndex, pos.start));
        // Add highlighted term
        result += `<span class="highlight-term ${pos.categoryClass}">${escapeHtml(pos.matchedText)}</span>`;
        lastIndex = pos.end;
      });

      // Add remaining text
      result += escapeHtml(message.substring(lastIndex));

      return result;
    };

    const closeTermsModal = () => {
      selectedLeadTerms.value = null;
    };

    const replyToLead = (lead) => {
      window.location.href = `mailto:${lead.Email}?subject=Re:%20Your%20inquiry`;
    };

    const toggleDropdown = (leadId) => {
      openDropdownId.value = openDropdownId.value === leadId ? null : leadId;
    };

    const updateArchiveStatus = async (lead, isArchived) => {
      try {
        const UPDATE_URL = `${API_BASE_URL}/contact-leads/${lead.Id}/archive`;
        const response = await fetch(UPDATE_URL, {
          method: 'PATCH',
          headers: {
            'Content-Type': 'application/json'
          },
          body: JSON.stringify({ isArchived: isArchived })
        });

        if (!response.ok) {
          const errorData = await response.json();
          throw new Error(errorData.error || 'Failed to update archive status');
        }

        // Update the local state
        lead.IsArchived = isArchived;
        lead.DateArchived = isArchived ? new Date().toISOString() : null;
        
        console.log(`Lead ${isArchived ? 'archived' : 'unarchived'} successfully`);
      } catch (err) {
        console.error('Error updating archive status:', err);
        alert(`Failed to update archive status: ${err.message}`);
      }
      fetchLeads(currentPage.value);
    };

    const closeDropdowns = () => {
      openDropdownId.value = null;
    };

    onMounted(() => {
      fetchLeads();
      fetchStatistics();
      // Close dropdowns when clicking outside
      document.addEventListener('click', closeDropdowns);
    });

    return {
      leads,
      loading,
      error,
      filters,
      sortKey,
      sortDirection,
      selectedLead,
      selectedLeadTerms,
      openDropdownId,
      sortedLeads,
      summaryStats,
      currentPage,
      pageSize,
      totalCount,
      totalPages,
      hasNextPage,
      hasPreviousPage,
      formatDate,
      getScoreClass,
      getSentimentDisplay,
      getSentimentClass,
      sort,
      getSortIndicator,
      clearFilters,
      applyFilters,
      openMessageModal,
      closeMessageModal,
      openTermsModal,
      closeTermsModal,
      replyToLead,
      toggleDropdown,
      updateArchiveStatus,
      goToPage,
      formatWeight,
      getTermCategoryClass,
      getCategoryBadgeClass,
      getHighlightedMessage
    };
  }
};
</script>

<style scoped>
.page {
  max-width: 1200px;
  margin: 0 auto;
}

h1 {
  font-size: 24px;
  margin: 0 0 4px;
}

.subheading {
  font-size: 13px;
  color: #6b7280;
  margin-bottom: 20px;
}

.filters {
  display: flex;
  flex-wrap: wrap;
  gap: 12px 24px;
  padding: 12px 16px;
  margin-bottom: 16px;
  background-color: #ffffff;
  border-radius: 10px;
  box-shadow: 0 1px 3px rgba(15, 23, 42, 0.08);
  align-items: flex-end;
}

.filter-group {
  display: flex;
  flex-direction: column;
  gap: 4px;
  min-width: 180px;
}

.filter-group label {
  font-size: 12px;
  font-weight: 500;
  color: #4b5563;
}

.filter-row {
  display: flex;
  gap: 8px;
  align-items: center;
}

.filter-row span {
  font-size: 12px;
  color: #6b7280;
}

input[type="number"],
input[type="date"],
select {
  padding: 6px 8px;
  border-radius: 6px;
  border: 1px solid #d1d5db;
  font: inherit;
  min-width: 0;
}

input[type="number"]:focus,
input[type="date"]:focus,
select:focus {
  outline: none;
  border-color: #2563eb;
  box-shadow: 0 0 0 1px rgba(37, 99, 235, 0.2);
}

.filters-actions {
  margin-left: auto;
}

.btn {
  padding: 6px 12px;
  border-radius: 999px;
  border: none;
  font: inherit;
  cursor: pointer;
  background-color: #1d4ed8;
  color: #ffffff;
  font-size: 13px;
  font-weight: 500;
}

.btn.secondary {
  background-color: #e5e7eb;
  color: #111827;
  margin-right: 8px;
}

.loading-message,
.error-message {
  background-color: #ffffff;
  border-radius: 10px;
  box-shadow: 0 1px 3px rgba(15, 23, 42, 0.08);
  padding: 40px;
  text-align: center;
  font-size: 14px;
}

.error-message {
  color: #b91c1c;
}

.table-container {
  background-color: #ffffff;
  border-radius: 10px;
  box-shadow: 0 1px 3px rgba(15, 23, 42, 0.08);
  overflow: hidden;
}

table {
  width: 100%;
  border-collapse: collapse;
  table-layout: fixed;
}

thead {
  background-color: #f9fafb;
}

th,
td {
  padding: 10px 12px;
  text-align: left;
  border-bottom: 1px solid #e5e7eb;
  font-size: 13px;
}

/* Column width adjustments */
/* # */
th:nth-child(1),
td:nth-child(1) {
  width: 50px;
  max-width: 50px;
}
/* Score */
th:nth-child(2),
td:nth-child(2) {
  width: 70px;
  max-width: 70px;
}
/* Sentiment */
th:nth-child(3),
td:nth-child(3) {
  width: 120px;
  max-width: 120px;
}
/* Email */
/* th:nth-child(4),
td:nth-child(4) {
  width: 100%;
  max-width: 150px;
} */
/* Created at */
th:nth-child(5),
td:nth-child(5) {
  width: 150px;
  max-width: 150px;
}
/* Message */
th:nth-child(6),
td:nth-child(6) {
  width: 200px;
  max-width: 200px;
}
/* Actions */
/* th:nth-child(7),
td:nth-child(7) {
  width: 300px;
  max-width: 300px;
} */

th {
  font-weight: 600;
  color: #4b5563;
  user-select: none;
  cursor: pointer;
  white-space: nowrap;
}

th.sortable span {
  display: inline-flex;
  align-items: center;
  gap: 4px;
}

th.sortable .sort-indicator {
  font-size: 10px;
  opacity: 0.4;
}

th.sortable.active .sort-indicator {
  opacity: 1;
}

td {
  color: #111827;
  vertical-align: middle;
}

.actions-wrapper {
  display: flex;
  align-items: center;
}

tbody tr:hover {
  background-color: #f9fafb;
}

tbody tr.done {
  background-color: #e5e7eb;
  opacity: 0.6;
}

tbody tr.done:hover {
  background-color: #d1d5db;
}

.archive-checkbox {
  display: inline-flex;
  align-items: center;
  gap: 6px;
  padding: 6px 10px;
  border-radius: 999px;
  border: 1px solid #d1d5db;
  background-color: #f9fafb;
  font-size: 12px;
  color: #111827;
  cursor: pointer;
  margin-right: 8px;
  height: 28px;
  box-sizing: border-box;
}

.archive-checkbox:hover {
  background-color: #e5e7eb;
}

.archive-checkbox input[type="checkbox"] {
  cursor: pointer;
  margin: 0;
}

.score-pill {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 40px;
  padding: 2px 8px;
  border-radius: 999px;
  font-size: 12px;
  font-weight: 600;
}

.score-high {
  background-color: #dcfce7;
  color: #166534;
}

.score-medium {
  background-color: #dbeafe;
  color: #1e40af;
}

.score-neutral {
  background-color: #f3f4f6;
  color: #4b5563;
}

.score-medium-low {
  background-color: #fed7aa;
  color: #9a3412;
}

.score-low {
  background-color: #fee2e2;
  color: #b91c1c;
}

.badge {
  display: inline-flex;
  padding: 2px 8px;
  border-radius: 999px;
  font-size: 11px;
  font-weight: 600;
}

.contact-details {
  display: flex;
  flex-direction: column;
  gap: 2px;
}

.email-link {
  color: #1d4ed8;
  text-decoration: none;
}

.email-link:hover {
  text-decoration: underline;
}

.email-link.disabled {
  color: #9ca3af;
  cursor: not-allowed;
  pointer-events: none;
}

.phone-number {
  font-size: 11px;
  color: #6b7280;
}

.action-btn {
  padding: 6px 10px;
  border-radius: 999px;
  border: 1px solid #d1d5db;
  background-color: #f9fafb;
  font-size: 12px;
  cursor: pointer;
  height: 28px;
  box-sizing: border-box;
  display: inline-flex;
  align-items: center;
}

.action-btn:hover {
  background-color: #e5e7eb;
}

.action-btn:disabled {
  background-color: #f3f4f6;
  color: #9ca3af;
  cursor: not-allowed;
  border-color: #e5e7eb;
}

.dropdown {
  position: relative;
  display: inline-block;
  margin-left: 8px;
}

.dropdown-toggle {
  padding-right: 8px;
}

.dropdown-menu {
  position: absolute;
  top: calc(100% + 4px);
  right: 0;
  background-color: #ffffff;
  border: 1px solid #d1d5db;
  border-radius: 6px;
  box-shadow: 0 4px 6px rgba(0, 0, 0, 0.1);
  z-index: 10;
  min-width: 140px;
}

.dropdown-item {
  display: block;
  width: 100%;
  padding: 8px 12px;
  border: none;
  background: none;
  text-align: left;
  font-size: 12px;
  color: #111827;
  cursor: pointer;
  transition: background-color 0.15s;
}

.dropdown-item:first-child {
  border-radius: 6px 6px 0 0;
}

.dropdown-item:last-child {
  border-radius: 0 0 6px 6px;
}

.dropdown-item:hover {
  background-color: #f3f4f6;
}

.link-button {
  border: none;
  padding: 0;
  background: none;
  color: #1d4ed8;
  cursor: pointer;
  font: inherit;
  font-size: 12px;
}

.link-button:hover {
  text-decoration: underline;
}

.table-footer {
  padding: 8px 12px;
  display: flex;
  justify-content: space-between;
  align-items: center;
  font-size: 12px;
  color: #6b7280;
}

.summary-chip {
  padding: 2px 8px;
  border-radius: 999px;
  background-color: #f3f4f6;
  margin-left: 6px;
  font-size: 11px;
  color: #4b5563;
}

/* Pagination */
.pagination {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 12px 16px;
  border-top: 1px solid #e5e7eb;
  background-color: #f9fafb;
}

.pagination-btn {
  padding: 8px 16px;
  border-radius: 6px;
  border: 1px solid #d1d5db;
  background-color: #ffffff;
  font-size: 13px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.pagination-btn:hover:not(:disabled) {
  background-color: #f3f4f6;
  border-color: #9ca3af;
}

.pagination-btn:disabled {
  opacity: 0.5;
  cursor: not-allowed;
}

.pagination-info {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 2px;
}

.page-number {
  font-size: 13px;
  font-weight: 500;
  color: #111827;
}

.item-count {
  font-size: 11px;
  color: #6b7280;
}

/* Modal */
.modal-backdrop {
  position: fixed;
  inset: 0;
  background-color: rgba(15, 23, 42, 0.35);
  display: flex;
  align-items: center;
  justify-content: center;
  z-index: 50;
}

.modal {
  background-color: #ffffff;
  border-radius: 10px;
  max-width: 640px;
  width: 100%;
  max-height: 80vh;
  display: flex;
  flex-direction: column;
  box-shadow: 0 10px 30px rgba(15, 23, 42, 0.25);
}

.modal-wide {
  max-width: 800px;
}

.modal-header {
  padding: 12px 16px;
  border-bottom: 1px solid #e5e7eb;
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.modal-title {
  font-size: 15px;
  font-weight: 600;
}

.modal-close {
  border: none;
  background: none;
  cursor: pointer;
  font-size: 18px;
  line-height: 1;
  color: #6b7280;
}

.modal-body {
  padding: 12px 16px 16px;
  overflow: auto;
  font-size: 13px;
  color: #111827;
  white-space: pre-wrap;
}

.modal-meta {
  margin-bottom: 12px;
  font-size: 12px;
  color: #6b7280;
}

.highlighted-message {
  margin-bottom: 20px;
  padding: 16px;
  background-color: #f9fafb;
  border-radius: 8px;
  border: 1px solid #e5e7eb;
}

.message-label {
  font-size: 11px;
  font-weight: 600;
  color: #6b7280;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  margin-bottom: 8px;
}

.message-text {
  font-size: 14px;
  line-height: 1.6;
  color: #111827;
  white-space: pre-wrap;
}

.message-text :deep(.highlight-term) {
  padding: 2px 4px;
  border-radius: 4px;
  font-weight: 600;
  transition: all 0.2s;
}

.message-text :deep(.highlight-term.term-super-intent) {
  background-color: #dcfce7;
  color: #166534;
}

.message-text :deep(.highlight-term.term-intent) {
  background-color: #dbeafe;
  color: #1e40af;
}

.message-text :deep(.highlight-term.term-neutral) {
  background-color: #f3f4f6;
  color: #4b5563;
}

.message-text :deep(.highlight-term.term-negative) {
  background-color: #fed7aa;
  color: #9a3412;
}

.message-text :deep(.highlight-term.term-super-negative) {
  background-color: #fee2e2;
  color: #b91c1c;
}

.terms-section-title {
  font-size: 12px;
  font-weight: 600;
  color: #6b7280;
  text-transform: uppercase;
  letter-spacing: 0.5px;
  margin-bottom: 12px;
}

.empty-terms {
  padding: 24px;
  text-align: center;
  color: #6b7280;
  font-size: 13px;
}

.terms-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.term-item {
  padding: 12px;
  border-radius: 8px;
  border: 1px solid #e5e7eb;
  background-color: #f9fafb;
  transition: all 0.2s;
}

.term-item.in-vocabulary {
  border-color: #93c5fd;
  background-color: #eff6ff;
}

/* Term Intent Category Colors */
.term-item.term-super-intent {
  border-color: #bbf7d0;
  background-color: #dcfce7;
}

.term-item.term-intent {
  border-color: #bfdbfe;
  background-color: #dbeafe;
}

.term-item.term-neutral {
  border-color: #d1d5db;
  background-color: #f9fafb;
}

.term-item.term-negative {
  border-color: #fdba74;
  background-color: #fed7aa;
}

.term-item.term-super-negative {
  border-color: #fecaca;
  background-color: #fee2e2;
}

.term-header {
  display: flex;
  align-items: center;
  gap: 8px;
  margin-bottom: 8px;
}

.term-name {
  font-weight: 600;
  font-size: 14px;
  color: #111827;
}

.vocabulary-badge {
  padding: 2px 8px;
  border-radius: 999px;
  background-color: #2563eb;
  color: #ffffff;
  font-size: 10px;
  font-weight: 600;
  text-transform: uppercase;
  letter-spacing: 0.5px;
}

.category-badge {
  padding: 2px 8px;
  border-radius: 999px;
  font-size: 10px;
  font-weight: 600;
  letter-spacing: 0.3px;
}

.category-badge.badge-super-intent {
  background-color: #dcfce7;
  color: #166534;
}

.category-badge.badge-intent {
  background-color: #dbeafe;
  color: #1e40af;
}

.category-badge.badge-neutral {
  background-color: #f3f4f6;
  color: #4b5563;
}

.category-badge.badge-negative {
  background-color: #fed7aa;
  color: #9a3412;
}

.category-badge.badge-super-negative {
  background-color: #fee2e2;
  color: #b91c1c;
}

.term-stats {
  display: flex;
  gap: 16px;
}

.term-stat {
  display: flex;
  align-items: center;
  gap: 6px;
}

.stat-label {
  font-size: 12px;
  color: #6b7280;
  font-weight: 500;
}

.stat-value {
  font-size: 13px;
  color: #111827;
  font-weight: 600;
  font-family: 'SF Mono', Monaco, Consolas, monospace;
}

@media (max-width: 768px) {
  .filters {
    flex-direction: column;
    align-items: stretch;
  }

  .filters-actions {
    margin-left: 0;
  }

  th,
  td {
    padding: 8px;
  }
}
</style>
