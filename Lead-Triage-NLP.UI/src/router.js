import { createRouter, createWebHistory } from 'vue-router';
import Home from './views/Home.vue';
import ContactLeads from './views/ContactLeads.vue';
import Vocabulary from './views/Vocabulary.vue';
import TfIdf from './views/TfIdf.vue';

const routes = [
  {
    path: '/',
    name: 'Home',
    component: Home
  },
  {
    path: '/contact-leads',
    name: 'ContactLeads',
    component: ContactLeads
  },
  {
    path: '/vocabulary',
    name: 'Vocabulary',
    component: Vocabulary
  },
  {
    path: '/tfidf',
    name: 'TfIdf',
    component: TfIdf
  }
];

const router = createRouter({
  history: createWebHistory(),
  routes
});

export default router;
