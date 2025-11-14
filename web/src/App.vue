<template>
  <div id="app">
    <!-- SHIBA Header -->
    <header v-if="isAuthenticated" class="shiba-header">
      <div class="header-content">
        <ShibaMascot class="header-mascot" />
        <div class="header-title">
          <h1>🐕 Mua Chung Khum</h1>
          <p class="subtitle">Cùng nhau mua sắm!</p>
        </div>
      </div>
    </header>

    <router-view />

    <!-- Bottom Navigation -->
    <nav v-if="isAuthenticated" class="bottom-nav">
      <router-link to="/dashboard" class="nav-item">
        <span class="nav-icon">🏠</span>
        <span class="nav-label">Trang chủ</span>
      </router-link>

      <router-link to="/groups" class="nav-item">
        <span class="nav-icon">👥</span>
        <span class="nav-label">Nhóm</span>
      </router-link>

      <button @click="showAddMenu = !showAddMenu" class="nav-item nav-add">
        <span class="nav-icon-add">+</span>
      </button>

      <router-link to="/profile" class="nav-item">
        <span class="nav-icon">👤</span>
        <span class="nav-label">Cá nhân</span>
      </router-link>

      <button @click="logout" class="nav-item">
        <span class="nav-icon">🚪</span>
        <span class="nav-label">Thoát</span>
      </button>
    </nav>

    <!-- Add Menu -->
    <div v-if="showAddMenu" class="add-menu-overlay" @click="showAddMenu = false">
      <div class="add-menu" @click.stop>
        <h3>Tạo mới</h3>
        <button @click="createGroup" class="add-menu-item">
          <span class="menu-icon">🎯</span>
          <span>Tạo nhóm mới</span>
        </button>
        <button @click="createSession" class="add-menu-item">
          <span class="menu-icon">🛒</span>
          <span>Tạo phiên mua</span>
        </button>
        <button @click="inviteMember" class="add-menu-item">
          <span class="menu-icon">📧</span>
          <span>Mời thành viên</span>
        </button>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, computed } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from './stores/auth'
import ShibaMascot from './components/ShibaMascot.vue'

const router = useRouter()
const authStore = useAuthStore()
const showAddMenu = ref(false)

const isAuthenticated = computed(() => authStore.isAuthenticated)

const logout = () => {
  authStore.logout()
  router.push('/login')
}

const createGroup = () => {
  showAddMenu.value = false
  router.push('/groups?action=create')
}

const createSession = () => {
  showAddMenu.value = false
  router.push('/sessions/create')
}

const inviteMember = () => {
  showAddMenu.value = false
  router.push('/groups?action=invite')
}
</script>

<style scoped>
/* SHIBA Header */
.shiba-header {
  background: linear-gradient(135deg, var(--shiba-primary) 0%, var(--shiba-light-3) 100%);
  padding: 15px 20px;
  box-shadow: 0 4px 15px var(--shiba-shadow);
  border-bottom: 4px solid var(--shiba-light-1);
  position: sticky;
  top: 0;
  z-index: 100;
}

.header-content {
  max-width: 800px;
  margin: 0 auto;
  display: flex;
  align-items: center;
  gap: 15px;
}

.header-mascot {
  flex-shrink: 0;
}

.header-title h1 {
  font-size: 24px;
  color: white;
  text-shadow: 2px 2px 4px rgba(0, 0, 0, 0.2);
  margin: 0;
}

.subtitle {
  font-size: 12px;
  color: var(--shiba-light-9);
  margin: 0;
}

/* Bottom Navigation */
.bottom-nav {
  position: fixed;
  bottom: 0;
  left: 0;
  right: 0;
  background: white;
  border-top: 4px solid var(--shiba-light-4);
  box-shadow: 0 -4px 15px var(--shiba-shadow);
  display: flex;
  justify-content: space-around;
  padding: 10px 5px;
  z-index: 1000;
}

.nav-item {
  display: flex;
  flex-direction: column;
  align-items: center;
  gap: 4px;
  padding: 8px 12px;
  border-radius: 15px;
  text-decoration: none;
  color: var(--shiba-text-light);
  transition: all 0.3s ease;
  background: none;
  border: none;
  cursor: pointer;
  font-family: inherit;
}

.nav-item:hover {
  background: var(--shiba-light-8);
  transform: translateY(-3px);
}

.nav-item.router-link-active {
  color: var(--shiba-primary);
  background: var(--shiba-light-8);
}

.nav-icon {
  font-size: 24px;
}

.nav-label {
  font-size: 11px;
  font-weight: bold;
}

/* Add Button */
.nav-add {
  position: relative;
  margin-top: -25px;
}

.nav-icon-add {
  display: flex;
  align-items: center;
  justify-content: center;
  width: 56px;
  height: 56px;
  background: linear-gradient(135deg, var(--shiba-accent) 0%, var(--shiba-primary) 100%);
  border-radius: 50%;
  font-size: 32px;
  color: white;
  box-shadow: 0 4px 15px rgba(234, 182, 118, 0.4);
  transition: all 0.3s ease;
}

.nav-add:hover .nav-icon-add {
  transform: rotate(90deg) scale(1.1);
  box-shadow: 0 6px 20px rgba(234, 182, 118, 0.6);
}

/* Add Menu */
.add-menu-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  z-index: 2000;
  display: flex;
  align-items: flex-end;
  animation: fadeIn 0.3s ease;
}

@keyframes fadeIn {
  from {
    opacity: 0;
  }
  to {
    opacity: 1;
  }
}

.add-menu {
  background: white;
  border-radius: 25px 25px 0 0;
  padding: 25px;
  width: 100%;
  max-width: 500px;
  margin: 0 auto;
  box-shadow: 0 -4px 20px var(--shiba-shadow);
  animation: slideUp 0.3s ease;
}

@keyframes slideUp {
  from {
    transform: translateY(100%);
  }
  to {
    transform: translateY(0);
  }
}

.add-menu h3 {
  color: var(--shiba-primary);
  margin-bottom: 20px;
  text-align: center;
  font-size: 20px;
}

.add-menu-item {
  display: flex;
  align-items: center;
  gap: 15px;
  width: 100%;
  padding: 15px 20px;
  margin-bottom: 10px;
  background: var(--shiba-light-9);
  border: 3px solid var(--shiba-light-5);
  border-radius: 15px;
  cursor: pointer;
  transition: all 0.3s ease;
  font-family: inherit;
  font-size: 16px;
  color: var(--shiba-text);
}

.add-menu-item:hover {
  background: var(--shiba-light-7);
  transform: translateX(5px);
  border-color: var(--shiba-primary);
}

.menu-icon {
  font-size: 28px;
}
</style>
