<template>
  <div class="vocabulary-page">
    <div class="page-header">
      <h1>Vocabulary Terms</h1>
      <p class="page-subtitle">
        Terms and their weights used to calculate intent scores for contact requests
      </p>
    </div>

    <div v-if="loading" class="loading-message">Loading vocabulary...</div>
    <div v-else-if="error" class="error-message">{{ error }}</div>

    <div v-else class="vocabulary-container">
      <div class="stats-row">
        <div class="stat-card">
          <div class="stat-value">{{ statistics.totalTerms }}</div>
          <div class="stat-label">Total Terms</div>
        </div>
        <div class="stat-card">
          <div class="stat-value">{{ statistics.superIntent }}</div>
          <div class="stat-label">Super Intent</div>
        </div>
        <div class="stat-card">
          <div class="stat-value">{{ statistics.intent }}</div>
          <div class="stat-label">Intent</div>
        </div>
        <div class="stat-card">
          <div class="stat-value">{{ statistics.neutral }}</div>
          <div class="stat-label">Neutral</div>
        </div>
        <div class="stat-card">
          <div class="stat-value">{{ statistics.negative }}</div>
          <div class="stat-label">Negative</div>
        </div>
        <div class="stat-card">
          <div class="stat-value">{{ statistics.superNegative }}</div>
          <div class="stat-label">Super Negative</div>
        </div>
      </div>

      <div class="search-box">
        <input 
          type="text" 
          v-model="searchQuery" 
          placeholder="Search vocabulary terms..."
          class="search-input"
        />
      </div>

      <div class="table-container">
        <table>
          <thead>
            <tr>
              <th>#</th>
              <th class="sortable" @click="sort('Term')">
                <span>Term<span class="sort-indicator">{{ getSortIndicator('Term') }}</span></span>
              </th>
              <th class="sortable" @click="sort('Weight')">
                <span>Weight<span class="sort-indicator">{{ getSortIndicator('Weight') }}</span></span>
              </th>
              <th class="sortable" @click="sort('CategoryDisplay')">
                <span>Category<span class="sort-indicator">{{ getSortIndicator('CategoryDisplay') }}</span></span>
              </th>
            </tr>
          </thead>
          <tbody>
            <tr v-for="(term, index) in sortedVocabulary" :key="term.Term">
              <td>{{ (currentPage - 1) * pageSize + index + 1 }}</td>
              <td class="term-cell">{{ term.Term }}</td>
              <td>
                <span :class="['weight-pill', getWeightClass(term.Intent.Weight)]">
                  {{ term.Intent.Weight.toFixed(2) }}
                </span>
              </td>
              <td>
                <span :class="['intent-badge', getCategoryClass(term.Intent.CategoryDisplay)]">{{ term.Intent.CategoryDisplay }}</span>
              </td>
            </tr>
          </tbody>
        </table>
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
          <span class="item-count">{{ totalCount }} total terms</span>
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
</template>

<script>
import { ref, computed, onMounted } from 'vue';

export default {
  name: 'Vocabulary',
  setup() {
    const vocabulary = ref([]);
    const loading = ref(false);
    const error = ref(null);
    const searchQuery = ref('');
    const sortKey = ref('Weight');
    const sortDirection = ref('desc');
    
    // Pagination state
    const currentPage = ref(1);
    const pageSize = ref(5);
    const totalCount = ref(0);
    const totalPages = ref(0);
    const hasNextPage = ref(false);
    const hasPreviousPage = ref(false);

    // Statistics state
    const statistics = ref({
      totalTerms: 0,
      superIntent: 0,
      intent: 0,
      neutral: 0,
      negative: 0,
      superNegative: 0
    });

    // API Configuration - uses environment variable
    const API_BASE_URL = import.meta.env.VITE_API_BASE_URL || '/api';
    
    // Fetch statistics from API
    const fetchStatistics = async () => {
      try {
        const API_URL = `${API_BASE_URL}/vocabulary/statistics`;
        const response = await fetch(API_URL);
        
        if (!response.ok) {
          console.error('Failed to fetch statistics');
          return;
        }
        
        const data = await response.json();
        statistics.value = {
          totalTerms: data.TotalTerms || 0,
          superIntent: data.SuperIntent || 0,
          intent: data.Intent || 0,
          neutral: data.Neutral || 0,
          negative: data.Negative || 0,
          superNegative: data.SuperNegative || 0
        };
      } catch (err) {
        console.error('Error fetching statistics:', err);
      }
    };
    
    // Fetch vocabulary from API with pagination and sorting
    const fetchVocabulary = async (page = 1) => {
      loading.value = true;
      error.value = null;
      
      try {
        // Map CategoryDisplay to Weight for sorting since they're correspondent
        const sortField = sortKey.value === 'CategoryDisplay' ? 'Weight' : sortKey.value;
        const sortOrder = sortDirection.value === 'asc' ? 'Ascending' : 'Descending';
        
        const API_URL = `${API_BASE_URL}/vocabulary?page=${page}&pageSize=${pageSize.value}&sortBy=${sortField}&sortOrder=${sortOrder}`;
        const response = await fetch(API_URL);
        
        if (!response.ok) {
          throw new Error(`HTTP error! status: ${response.status}`);
        }
        
        const data = await response.json();
        
        // Handle paginated response - ensure vocabulary is always an array
        if (Array.isArray(data)) {
          // Old format - array of items directly
          vocabulary.value = data;
          currentPage.value = 1;
          totalCount.value = data.length;
          totalPages.value = 1;
          hasNextPage.value = false;
          hasPreviousPage.value = false;
        } else if (data.Items && Array.isArray(data.Items)) {
          // Paginated format
          vocabulary.value = data.Items;
          currentPage.value = data.Page || 1;
          totalCount.value = data.TotalCount || data.Items.length;
          totalPages.value = data.TotalPages || 1;
          hasNextPage.value = data.HasNextPage || false;
          hasPreviousPage.value = data.HasPreviousPage || false;
        } else {
          // Fallback - ensure it's always an array
          vocabulary.value = [];
          currentPage.value = 1;
          totalCount.value = 0;
          totalPages.value = 1;
          hasNextPage.value = false;
          hasPreviousPage.value = false;
        }
      } catch (err) {
        error.value = `Failed to load vocabulary: ${err.message}`;
        console.error('Error fetching vocabulary:', err);
      } finally {
        loading.value = false;
      }
    };

    // Navigate to a specific page
    const goToPage = (page) => {
      if (page >= 1 && page <= totalPages.value) {
        fetchVocabulary(page);
      }
    };

    // Filter vocabulary by search query
    const filteredVocabulary = computed(() => {
      if (!searchQuery.value) return vocabulary.value;
      
      const query = searchQuery.value.toLowerCase();
      return vocabulary.value.filter(term => 
        term.Term.toLowerCase().includes(query)
      );
    });

    // Note: Sorting is now done server-side via API
    // Just return filtered vocabulary (server already sorted it)
    const sortedVocabulary = computed(() => {
      return filteredVocabulary.value;
    });

    // Get weight class for styling
    const getWeightClass = (weight) => {
      if (weight >= 0.6) return 'weight-super-intent';
      if (weight >= 0.1) return 'weight-intent';
      if (weight === 0.0) return 'weight-neutral';
      if (weight > -0.5) return 'weight-negative';
      return 'weight-super-negative';
    };

    // Get category class for styling
    const getCategoryClass = (category) => {
      const classes = {
        'Super Intent': 'category-super-intent',
        'Intent': 'category-intent',
        'Neutral': 'category-neutral',
        'Negative': 'category-negative',
        'Super Negative': 'category-super-negative'
      };
      return classes[category] || '';
    };

    // Sort function - triggers server-side sort by fetching with new parameters
    const sort = (key) => {
      if (sortKey.value === key) {
        sortDirection.value = sortDirection.value === 'asc' ? 'desc' : 'asc';
      } else {
        sortKey.value = key;
        sortDirection.value = 'desc';
      }
      // Fetch data with new sort parameters
      fetchVocabulary(currentPage.value);
    };

    // Get sort indicator
    const getSortIndicator = (key) => {
      if (sortKey.value !== key) return '▲▼';
      return sortDirection.value === 'asc' ? '▲' : '▼';
    };

    onMounted(() => {
      fetchVocabulary();
      fetchStatistics();
    });

    return {
      vocabulary,
      loading,
      error,
      searchQuery,
      currentPage,
      pageSize,
      totalCount,
      totalPages,
      hasNextPage,
      hasPreviousPage,
      statistics,
      goToPage,
      sortedVocabulary,
      getWeightClass,
      getCategoryClass,
      sort,
      getSortIndicator
    };
  }
};
</script>

<style scoped>
.vocabulary-page {
  max-width: 1200px;
  margin: 0 auto;
}

.page-header {
  margin-bottom: 24px;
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

.stats-row {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
  gap: 16px;
  margin-bottom: 24px;
}

.stat-card {
  background: #ffffff;
  border-radius: 10px;
  padding: 20px;
  box-shadow: 0 1px 3px rgba(15, 23, 42, 0.08);
  text-align: center;
}

.stat-value {
  font-size: 32px;
  font-weight: 700;
  color: #1d4ed8;
  margin-bottom: 4px;
}

.stat-label {
  font-size: 13px;
  color: #6b7280;
  font-weight: 500;
}

.search-box {
  margin-bottom: 16px;
}

.search-input {
  width: 100%;
  padding: 12px 16px;
  border-radius: 10px;
  border: 1px solid #d1d5db;
  font: inherit;
  font-size: 14px;
  box-sizing: border-box;
  background: #ffffff;
}

.search-input:focus {
  outline: none;
  border-color: #2563eb;
  box-shadow: 0 0 0 1px rgba(37, 99, 235, 0.2);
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

.vocabulary-container {
  background-color: #ffffff;
  border-radius: 10px;
  box-shadow: 0 1px 3px rgba(15, 23, 42, 0.08);
  overflow: hidden;
}

.table-container {
  overflow-x: auto;
}

table {
  width: 100%;
  border-collapse: collapse;
}

thead {
  background-color: #f9fafb;
}

th,
td {
  padding: 12px 16px;
  text-align: left;
  border-bottom: 1px solid #e5e7eb;
  font-size: 13px;
}

th {
  font-weight: 600;
  color: #4b5563;
  user-select: none;
}

th.sortable {
  cursor: pointer;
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

th.sortable:hover .sort-indicator {
  opacity: 1;
}

td {
  color: #111827;
}

.term-cell {
  font-weight: 500;
}

tbody tr:hover {
  background-color: #f9fafb;
}

.weight-pill {
  display: inline-flex;
  align-items: center;
  justify-content: center;
  min-width: 50px;
  padding: 4px 10px;
  border-radius: 999px;
  font-size: 12px;
  font-weight: 600;
}

.weight-super-intent {
  background-color: #dcfce7;
  color: #166534;
}

.weight-intent {
  background-color: #dbeafe;
  color: #1e40af;
}

.weight-neutral {
  background-color: #f3f4f6;
  color: #4b5563;
}

.weight-negative {
  background-color: #fed7aa;
  color: #9a3412;
}

.weight-super-negative {
  background-color: #fee2e2;
  color: #b91c1c;
}

.intent-badge {
  display: inline-flex;
  padding: 4px 10px;
  border-radius: 999px;
  font-size: 11px;
  font-weight: 600;
}

.category-super-intent {
  background-color: #dcfce7;
  color: #166534;
  border: 1px solid #bbf7d0;
}

.category-intent {
  background-color: #dbeafe;
  color: #1e40af;
  border: 1px solid #bfdbfe;
}

.category-neutral {
  background-color: #f3f4f6;
  color: #4b5563;
  border: 1px solid #e5e7eb;
}

.category-negative {
  background-color: #fed7aa;
  color: #9a3412;
  border: 1px solid #fdba74;
}

.category-super-negative {
  background-color: #fee2e2;
  color: #b91c1c;
  border: 1px solid #fecaca;
}

/* Pagination */
.pagination {
  display: flex;
  align-items: center;
  justify-content: space-between;
  padding: 16px;
  border-top: 1px solid #e5e7eb;
  margin-top: 16px;
}

.pagination-btn {
  padding: 8px 16px;
  border-radius: 6px;
  border: 1px solid #d1d5db;
  background-color: #ffffff;
  color: #374151;
  font-size: 14px;
  font-weight: 500;
  cursor: pointer;
  transition: all 0.2s;
}

.pagination-btn:hover:not(:disabled) {
  background-color: #f3f4f6;
  border-color: #9ca3af;
}

.pagination-btn:disabled {
  opacity: 0.4;
  cursor: not-allowed;
}

.pagination-info {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;
}

.page-number {
  font-size: 14px;
  font-weight: 600;
  color: #111827;
}

.item-count {
  font-size: 12px;
  color: #6b7280;
}
</style>
