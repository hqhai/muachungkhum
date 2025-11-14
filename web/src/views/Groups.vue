<template>
  <div class="container">
    <div class="page-header">
      <h1>🎯 Nhóm của tôi</h1>
      <p class="subtitle">Quản lý các nhóm mua chung</p>
    </div>

    <ShibaLoading v-if="loading" />

    <div v-else-if="groups.length === 0" class="empty-state">
      <div class="empty-shiba">🐕</div>
      <h3>Chưa có nhóm nào</h3>
      <p>Tạo nhóm đầu tiên để bắt đầu mua chung!</p>
      <button @click="showCreateModal = true" class="btn btn-primary">Tạo nhóm đầu tiên</button>
    </div>

    <div v-else class="groups-list">
      <div v-for="group in groups" :key="group.id" class="group-item card" @click="goToGroup(group.id)">
        <div class="group-icon">👥</div>
        <div class="group-info">
          <h3>{{ group.name }}</h3>
          <div class="group-meta">
            <span class="meta-item">
              <span class="meta-icon">👤</span>
              {{ group.members?.length || 0 }} người
            </span>
            <span class="meta-item">
              <span class="meta-icon">📅</span>
              {{ formatDate(group.createdAt) }}
            </span>
          </div>
        </div>
        <div class="group-arrow">›</div>
      </div>
    </div>

    <!-- Create Group Modal -->
    <div v-if="showCreateModal" class="modal-overlay" @click="showCreateModal = false">
      <div class="modal-content card" @click.stop>
        <div class="modal-header">
          <h2>🎯 Tạo nhóm mới</h2>
          <p>Tạo nhóm để mua chung với bạn bè!</p>
        </div>
        <form @submit.prevent="createGroup">
          <div class="form-group">
            <label>Tên nhóm</label>
            <input
              type="text"
              v-model="newGroupName"
              required
              placeholder="VD: Nhóm mua đồ ăn"
              autofocus
            />
          </div>
          <div v-if="error" class="error">{{ error }}</div>
          <div class="modal-actions">
            <button type="button" @click="showCreateModal = false" class="btn btn-secondary">Hủy</button>
            <button type="submit" class="btn btn-primary" :disabled="creating">
              {{ creating ? 'Đang tạo...' : 'Tạo nhóm' }}
            </button>
          </div>
        </form>
      </div>
    </div>
  </div>
</template>

<script setup>
import { ref, onMounted, watch } from 'vue'
import { useRouter, useRoute } from 'vue-router'
import { groupsAPI } from '../services/api'
import ShibaLoading from '../components/ShibaLoading.vue'

const router = useRouter()
const route = useRoute()
const groups = ref([])
const loading = ref(true)
const showCreateModal = ref(false)
const newGroupName = ref('')
const error = ref('')
const creating = ref(false)

const loadGroups = async () => {
  try {
    loading.value = true
    const response = await groupsAPI.getAll()
    groups.value = response.data
  } catch (err) {
    console.error('Error loading groups:', err)
  } finally {
    loading.value = false
  }
}

const createGroup = async () => {
  try {
    creating.value = true
    error.value = ''

    await groupsAPI.create({ name: newGroupName.value })

    newGroupName.value = ''
    showCreateModal.value = false
    await loadGroups()
  } catch (err) {
    error.value = 'Không thể tạo nhóm. Vui lòng thử lại.'
  } finally {
    creating.value = false
  }
}

const formatDate = (date) => {
  return new Date(date).toLocaleDateString('vi-VN')
}

const goToGroup = (groupId) => {
  router.push(`/groups/${groupId}`)
}

// Watch for query params to auto-open create modal
watch(() => route.query.action, (action) => {
  if (action === 'create') {
    showCreateModal.value = true
  }
}, { immediate: true })

onMounted(loadGroups)
</script>

<style scoped>
.page-header {
  text-align: center;
  margin-bottom: 30px;
}

.page-header h1 {
  font-size: 28px;
  color: var(--shiba-primary);
  margin-bottom: 5px;
}

.subtitle {
  font-size: 14px;
  color: var(--shiba-text-light);
}

/* Empty State */
.empty-state {
  text-align: center;
  padding: 60px 20px;
}

.empty-shiba {
  font-size: 80px;
  margin-bottom: 20px;
  animation: float 3s ease-in-out infinite;
}

@keyframes float {
  0%, 100% {
    transform: translateY(0);
  }
  50% {
    transform: translateY(-20px);
  }
}

.empty-state h3 {
  color: var(--shiba-primary);
  margin-bottom: 10px;
}

.empty-state p {
  color: var(--shiba-text-light);
  margin-bottom: 20px;
}

/* Groups List */
.groups-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.group-item {
  display: flex;
  align-items: center;
  gap: 15px;
  padding: 16px;
  cursor: pointer;
  transition: all 0.3s ease;
}

.group-item:hover {
  transform: translateX(8px);
  box-shadow: 0 8px 25px var(--shiba-shadow);
}

.group-item:active {
  transform: translateX(8px) scale(0.98);
}

.group-icon {
  font-size: 40px;
  width: 60px;
  height: 60px;
  display: flex;
  align-items: center;
  justify-content: center;
  background: linear-gradient(135deg, var(--shiba-light-7) 0%, var(--shiba-light-8) 100%);
  border-radius: 15px;
  flex-shrink: 0;
}

.group-info {
  flex: 1;
}

.group-info h3 {
  font-size: 18px;
  color: var(--shiba-text);
  margin-bottom: 8px;
}

.group-meta {
  display: flex;
  gap: 15px;
  flex-wrap: wrap;
}

.meta-item {
  display: flex;
  align-items: center;
  gap: 5px;
  font-size: 13px;
  color: var(--shiba-text-light);
}

.meta-icon {
  font-size: 14px;
}

.group-arrow {
  font-size: 32px;
  color: var(--shiba-light-4);
  font-weight: bold;
}

/* Modal */
.modal-overlay {
  position: fixed;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  background: rgba(0, 0, 0, 0.5);
  display: flex;
  justify-content: center;
  align-items: center;
  z-index: 1000;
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

.modal-content {
  width: 90%;
  max-width: 500px;
  animation: slideUp 0.3s ease;
}

@keyframes slideUp {
  from {
    transform: translateY(50px);
    opacity: 0;
  }
  to {
    transform: translateY(0);
    opacity: 1;
  }
}

.modal-header {
  text-align: center;
  margin-bottom: 25px;
}

.modal-header h2 {
  color: var(--shiba-primary);
  margin-bottom: 8px;
}

.modal-header p {
  font-size: 14px;
  color: var(--shiba-text-light);
}

.form-group {
  margin-bottom: 20px;
}

.form-group label {
  display: block;
  margin-bottom: 8px;
  font-weight: bold;
  color: var(--shiba-text);
}

.modal-actions {
  display: flex;
  gap: 10px;
  justify-content: flex-end;
  margin-top: 25px;
}
</style>
