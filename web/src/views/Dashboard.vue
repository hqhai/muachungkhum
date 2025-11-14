<template>
  <div class="container">
    <div class="welcome-section">
      <div class="welcome-card card">
        <div class="welcome-shiba">
          <ShibaMascot />
        </div>
        <div class="welcome-content">
          <h2>Xin chào, {{ authStore.user?.displayName || 'Bạn' }}! 👋</h2>
          <p>Chúc bạn một ngày mua sắm vui vẻ!</p>
        </div>
      </div>
    </div>

    <div class="stats">
      <div class="stat-card card">
        <div class="stat-icon">👥</div>
        <div class="stat-content">
          <h3>{{ groups.length }}</h3>
          <p>Nhóm</p>
        </div>
      </div>
      <div class="stat-card card">
        <div class="stat-icon">🛒</div>
        <div class="stat-content">
          <h3>{{ sessions.length }}</h3>
          <p>Phiên mua</p>
        </div>
      </div>
    </div>

    <div class="recent-section">
      <h2>🌟 Phiên mua gần đây</h2>
      <div v-if="sessions.length === 0" class="empty-state">
        <div class="empty-shiba">🐕💤</div>
        <p>Chưa có phiên mua chung nào</p>
        <router-link to="/groups" class="btn btn-primary">Tạo nhóm mới</router-link>
      </div>
      <div v-else class="sessions-list">
        <div
          v-for="session in sessions.slice(0, 5)"
          :key="session.id"
          class="session-item card"
          @click="goToSession(session.id)"
        >
          <div class="session-icon">🛍️</div>
          <div class="session-info">
            <h3>{{ session.name }}</h3>
            <div class="session-meta">
              <span class="meta-tag">
                <span>👥</span>
                {{ session.group?.name }}
              </span>
              <span class="meta-tag">
                <span>🙋</span>
                {{ session.buyer?.displayName }}
              </span>
            </div>
            <div class="session-status" :class="'status-' + session.status?.toLowerCase()">
              {{ getStatusText(session.status) }}
            </div>
          </div>
          <div class="session-arrow">›</div>
        </div>
      </div>
    </div>

    <div class="quick-actions">
      <h2>⚡ Hành động nhanh</h2>
      <div class="action-grid">
        <router-link to="/groups?action=create" class="action-card card">
          <div class="action-icon">🎯</div>
          <h3>Tạo nhóm</h3>
          <p>Tạo nhóm mới</p>
        </router-link>
        <router-link to="/sessions/create" class="action-card card">
          <div class="action-icon">🛒</div>
          <h3>Mua chung</h3>
          <p>Tạo phiên mua</p>
        </router-link>
        <router-link to="/groups?action=invite" class="action-card card">
          <div class="action-icon">📧</div>
          <h3>Mời bạn</h3>
          <p>Thêm thành viên</p>
        </router-link>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRouter } from 'vue-router'
import { useAuthStore } from '../stores/auth'
import { groupsAPI, sessionsAPI } from '../services/api'
import ShibaMascot from '../components/ShibaMascot.vue'

const router = useRouter()
const authStore = useAuthStore()
const groups = ref([])
const sessions = ref([])

const goToSession = (sessionId) => {
  router.push(`/sessions/${sessionId}`)
}

const getStatusText = (status) => {
  const statusMap = {
    'Active': '🟢 Đang hoạt động',
    'Completed': '✅ Hoàn thành',
    'Cancelled': '❌ Đã hủy'
  }
  return statusMap[status] || status
}

onMounted(async () => {
  try {
    const [groupsRes, sessionsRes] = await Promise.all([
      groupsAPI.getAll(),
      sessionsAPI.getAll()
    ])
    groups.value = groupsRes.data
    sessions.value = sessionsRes.data
  } catch (error) {
    console.error('Error loading dashboard data:', error)
  }
})
</script>

<style scoped>
.welcome-section {
  margin-bottom: 25px;
}

.welcome-card {
  display: flex;
  align-items: center;
  gap: 20px;
  background: linear-gradient(135deg, var(--shiba-light-6) 0%, var(--shiba-light-8) 100%);
  border: 3px solid var(--shiba-primary);
  padding: 25px;
}

.welcome-shiba {
  flex-shrink: 0;
}

.welcome-content h2 {
  font-size: 22px;
  color: var(--shiba-primary);
  margin-bottom: 8px;
}

.welcome-content p {
  color: var(--shiba-text);
  font-size: 14px;
}

/* Stats */
.stats {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
  gap: 15px;
  margin-bottom: 30px;
}

.stat-card {
  display: flex;
  align-items: center;
  gap: 15px;
  padding: 20px;
  background: linear-gradient(135deg, var(--shiba-light-9) 0%, var(--shiba-white) 100%);
}

.stat-icon {
  font-size: 48px;
}

.stat-content h3 {
  font-size: 36px;
  color: var(--shiba-primary);
  margin-bottom: 5px;
}

.stat-content p {
  font-size: 14px;
  color: var(--shiba-text-light);
}

/* Recent Section */
.recent-section {
  margin-bottom: 30px;
}

.recent-section h2 {
  font-size: 20px;
  color: var(--shiba-primary);
  margin-bottom: 15px;
}

.empty-state {
  text-align: center;
  padding: 60px 20px;
}

.empty-shiba {
  font-size: 60px;
  margin-bottom: 15px;
}

.empty-state p {
  margin-bottom: 20px;
  color: var(--shiba-text-light);
  font-size: 16px;
}

/* Sessions List */
.sessions-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.session-item {
  display: flex;
  align-items: center;
  gap: 15px;
  padding: 16px;
  cursor: pointer;
  transition: all 0.3s ease;
}

.session-item:hover {
  transform: translateX(8px);
  box-shadow: 0 8px 25px var(--shiba-shadow);
}

.session-item:active {
  transform: translateX(8px) scale(0.98);
}

.session-icon {
  font-size: 36px;
  width: 55px;
  height: 55px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, var(--shiba-light-7) 0%, var(--shiba-light-8) 100%);
  border-radius: 15px;
  flex-shrink: 0;
}

.session-info {
  flex: 1;
}

.session-info h3 {
  font-size: 17px;
  color: var(--shiba-text);
  margin-bottom: 8px;
}

.session-meta {
  display: flex;
  gap: 10px;
  flex-wrap: wrap;
  margin-bottom: 8px;
}

.meta-tag {
  display: inline-flex;
  align-items: center;
  gap: 4px;
  font-size: 12px;
  color: var(--shiba-text-light);
  background: var(--shiba-light-9);
  padding: 4px 10px;
  border-radius: 10px;
}

.session-status {
  font-size: 13px;
  font-weight: bold;
  display: inline-block;
}

.status-active {
  color: var(--shiba-success);
}

.status-completed {
  color: var(--shiba-primary);
}

.status-cancelled {
  color: var(--shiba-text-light);
}

.session-arrow {
  font-size: 32px;
  color: var(--shiba-light-4);
  font-weight: bold;
}

/* Quick Actions */
.quick-actions h2 {
  font-size: 20px;
  color: var(--shiba-primary);
  margin-bottom: 15px;
}

.action-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(120px, 1fr));
  gap: 12px;
}

.action-card {
  text-align: center;
  padding: 20px 15px;
  text-decoration: none;
  background: linear-gradient(135deg, var(--shiba-light-9) 0%, var(--shiba-white) 100%);
  cursor: pointer;
}

.action-card:hover {
  transform: translateY(-8px) scale(1.02);
  box-shadow: 0 12px 30px var(--shiba-shadow);
}

.action-icon {
  font-size: 48px;
  margin-bottom: 10px;
}

.action-card h3 {
  font-size: 16px;
  color: var(--shiba-primary);
  margin-bottom: 5px;
}

.action-card p {
  font-size: 12px;
  color: var(--shiba-text-light);
}
</style>
