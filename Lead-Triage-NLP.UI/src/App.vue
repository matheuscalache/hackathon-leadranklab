<template>
  <div id="app">
    <nav class="sidebar" :class="{ collapsed: isCollapsed }">
      <div class="sidebar-header">
        <h2 v-show="!isCollapsed">Lead Triage NLP</h2>
        <button @click="toggleSidebar" class="toggle-btn" :title="isCollapsed ? 'Expand sidebar' : 'Collapse sidebar'">
          <svg v-if="isCollapsed" xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <line x1="3" y1="12" x2="21" y2="12"></line>
            <line x1="3" y1="6" x2="21" y2="6"></line>
            <line x1="3" y1="18" x2="21" y2="18"></line>
          </svg>
          <svg v-else xmlns="http://www.w3.org/2000/svg" width="24" height="24" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round">
            <line x1="18" y1="6" x2="6" y2="18"></line>
            <line x1="6" y1="6" x2="18" y2="18"></line>
          </svg>
        </button>
      </div>
      <ul class="nav-menu">
        <li>
          <router-link to="/" class="nav-link">
            <span class="nav-icon">🏠</span>
            <span class="nav-label" v-show="!isCollapsed">Home</span>
          </router-link>
        </li>
        <li>
          <router-link to="/contact-leads" class="nav-link">
            <span class="nav-icon">📊</span>
            <span class="nav-label" v-show="!isCollapsed">Contact Leads</span>
          </router-link>
        </li>
        <li>
          <router-link to="/vocabulary" class="nav-link">
            <span class="nav-icon">📚</span>
            <span class="nav-label" v-show="!isCollapsed">Vocabulary</span>
          </router-link>
        </li>
        <li>
          <router-link to="/tfidf" class="nav-link">
            <span class="nav-icon">🧮</span>
            <span class="nav-label" v-show="!isCollapsed">TF-IDF</span>
          </router-link>
        </li>
      </ul>
    </nav>

    <main class="main-content" :class="{ 'sidebar-collapsed': isCollapsed }">
      <router-view />
    </main>
  </div>
</template>

<script>
export default {
  name: 'App',
  data() {
    return {
      isCollapsed: false
    };
  },
  methods: {
    toggleSidebar() {
      this.isCollapsed = !this.isCollapsed;
    }
  },
  mounted() {
    // Restore sidebar state from localStorage
    const savedState = localStorage.getItem('sidebarCollapsed');
    if (savedState !== null) {
      this.isCollapsed = savedState === 'true';
    }
  },
  watch: {
    isCollapsed(newValue) {
      // Save sidebar state to localStorage
      localStorage.setItem('sidebarCollapsed', newValue);
    }
  }
};
</script>

<style>
:root {
  font-family: system-ui, -apple-system, BlinkMacSystemFont, "Segoe UI", sans-serif;
  font-size: 14px;
  background-color: #f5f5f7;
  color: #1f2933;
}

* {
  box-sizing: border-box;
}

body {
  margin: 0;
  padding: 0;
}

#app {
  display: flex;
  min-height: 100vh;
}

.sidebar {
  width: 240px;
  background-color: #ffffff;
  border-right: 1px solid #e5e7eb;
  padding: 0;
  position: fixed;
  height: 100vh;
  overflow-y: auto;
  z-index: 100;
  transition: width 0.3s ease;
}

.sidebar.collapsed {
  width: 72px;
}

.sidebar-header {
  padding: 24px 20px;
  border-bottom: 1px solid #e5e7eb;
  display: flex;
  align-items: center;
  justify-content: space-between;
  gap: 12px;
  min-height: 72px;
}

.sidebar.collapsed .sidebar-header {
  justify-content: center;
  padding: 24px 12px;
}

.sidebar-header h2 {
  margin: 0;
  font-size: 18px;
  font-weight: 700;
  background: linear-gradient(135deg, #1d4ed8 0%, #7c3aed 100%);
  -webkit-background-clip: text;
  -webkit-text-fill-color: transparent;
  background-clip: text;
  white-space: nowrap;
  overflow: hidden;
}

.toggle-btn {
  background: none;
  border: none;
  padding: 6px;
  cursor: pointer;
  color: #6b7280;
  display: flex;
  align-items: center;
  justify-content: center;
  border-radius: 6px;
  transition: all 0.2s;
  flex-shrink: 0;
}

.toggle-btn:hover {
  background-color: #f3f4f6;
  color: #111827;
}

.toggle-btn svg {
  display: block;
}

.nav-menu {
  list-style: none;
  padding: 16px 12px;
  margin: 0;
}

.nav-menu li {
  margin-bottom: 4px;
}

.nav-link {
  display: flex;
  align-items: center;
  gap: 12px;
  padding: 10px 12px;
  border-radius: 8px;
  text-decoration: none;
  color: #4b5563;
  font-size: 14px;
  font-weight: 500;
  transition: all 0.2s;
  white-space: nowrap;
}

.sidebar.collapsed .nav-link {
  justify-content: center;
  padding: 10px;
}

.nav-link:hover {
  background-color: #f3f4f6;
  color: #111827;
}

.nav-link.router-link-active {
  background-color: #eff6ff;
  color: #1d4ed8;
}

.nav-icon {
  font-size: 18px;
  width: 24px;
  text-align: center;
  flex-shrink: 0;
}

.nav-label {
  flex: 1;
  overflow: hidden;
}

.main-content {
  flex: 1;
  margin-left: 240px;
  padding: 24px 16px 40px;
  min-height: 100vh;
  transition: margin-left 0.3s ease;
}

.main-content.sidebar-collapsed {
  margin-left: 72px;
}

@media (max-width: 768px) {
  .sidebar,
  .sidebar.collapsed {
    width: 100%;
    height: auto;
    position: relative;
    border-right: none;
    border-bottom: 1px solid #e5e7eb;
  }

  .main-content,
  .main-content.sidebar-collapsed {
    margin-left: 0;
    padding: 16px;
  }

  .nav-menu {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
  }

  .nav-menu li {
    margin-bottom: 0;
    flex: 1 1 calc(50% - 8px);
    min-width: 150px;
  }

  .sidebar.collapsed .sidebar-header {
    justify-content: space-between;
    padding: 24px 20px;
  }

  .nav-label {
    display: block !important;
  }
}
</style>
