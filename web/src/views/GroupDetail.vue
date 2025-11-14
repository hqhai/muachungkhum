<template>
  <div class="container">
    <div v-if="loading" class="loading">Đang tải...</div>

    <div v-else-if="group">
      <div class="header">
        <h1>{{ group.name }}</h1>
        <div class="header-actions">
          <button @click="showCreateSession = true" class="btn btn-primary">
            Tạo phiên mua mới
          </button>
          <router-link to="/groups" class="btn btn-secondary">Quay lại</router-link>
        </div>
      </div>

      <!-- Group Info -->
      <div class="card">
        <h3>Thông tin nhóm</h3>
        <p><strong>Người tạo:</strong> {{ group.creator?.displayName || group.creator?.email }}</p>
        <p><strong>Số thành viên:</strong> {{ group.members?.length || 0 }}</p>
        <p><strong>Số phiên mua:</strong> {{ group.sessions?.length || 0 }}</p>
        <p><strong>Ngày tạo:</strong> {{ formatDate(group.createdAt) }}</p>
      </div>

      <!-- Members Section -->
      <div class="section">
        <div class="section-header">
          <h2>Thành viên ({{ group.members?.length || 0 }})</h2>
          <button @click="showAddMember = true" class="btn btn-primary">
            Thêm thành viên
          </button>
        </div>

        <div v-if="group.members && group.members.length > 0" class="members-list">
          <div v-for="member in group.members" :key="member.id" class="member-card card">
            <div class="member-info">
              <div class="avatar">{{ getInitials(member.user?.displayName || member.user?.email) }}</div>
              <div>
                <h4>{{ member.user?.displayName || 'Unknown' }}</h4>
                <p>{{ member.user?.email }}</p>
                <span :class="'role-badge role-' + member.role.toLowerCase()">{{ member.role }}</span>
              </div>
            </div>
            <button
              v-if="member.role !== 'Admin'"
              @click="removeMember(member.id)"
              class="btn-remove"
            >
              Xóa
            </button>
          </div>
        </div>
        <div v-else class="empty-state">
          <p>Chưa có thành viên nào</p>
        </div>
      </div>

      <!-- Sessions Section -->
      <div class="section">
        <div class="section-header">
          <h2>Phiên mua chung ({{ group.sessions?.length || 0 }})</h2>
        </div>

        <div v-if="group.sessions && group.sessions.length > 0" class="sessions-list">
          <div v-for="session in group.sessions" :key="session.id" class="session-card card">
            <h3>{{ session.name }}</h3>
            <p>Người mua: {{ session.buyer?.displayName || 'Unknown' }}</p>
            <p>Trạng thái: <span :class="'status-' + session.status.toLowerCase()">{{ session.status }}</span></p>
            <p class="date">{{ formatDate(session.createdAt) }}</p>
            <router-link :to="`/sessions/${session.id}`" class="btn btn-secondary">
              Xem chi tiết
            </router-link>
          </div>
        </div>
        <div v-else class="empty-state">
          <p>Chưa có phiên mua chung nào</p>
          <button @click="showCreateSession = true" class="btn btn-primary">
            Tạo phiên mua đầu tiên
          </button>
        </div>
      </div>

      <!-- Add Member Modal -->
      <div v-if="showAddMember" class="modal-overlay" @click="showAddMember = false">
        <div class="modal-content card" @click.stop>
          <h2>Thêm thành viên</h2>
          <form @submit.prevent="addMember">
            <div class="form-group">
              <label>Email thành viên</label>
              <input
                type="email"
                v-model="newMemberEmail"
                required
                placeholder="email@example.com"
              />
              <small>Nhập email của người dùng đã đăng ký</small>
            </div>
            <div v-if="memberError" class="error">{{ memberError }}</div>
            <div class="modal-actions">
              <button type="button" @click="showAddMember = false" class="btn">Hủy</button>
              <button type="submit" class="btn btn-primary" :disabled="addingMember">
                {{ addingMember ? 'Đang thêm...' : 'Thêm' }}
              </button>
            </div>
          </form>
        </div>
      </div>

      <!-- Create Session Modal -->
      <div v-if="showCreateSession" class="modal-overlay" @click="showCreateSession = false">
        <div class="modal-content card" @click.stop>
          <h2>Tạo phiên mua mới</h2>
          <form @submit.prevent="createSession">
            <div class="form-group">
              <label>Tên phiên mua</label>
              <input
                type="text"
                v-model="newSessionName"
                required
                placeholder="VD: Mua đồ ăn trưa 13/11"
              />
            </div>
            <div v-if="sessionError" class="error">{{ sessionError }}</div>
            <div class="modal-actions">
              <button type="button" @click="showCreateSession = false" class="btn">Hủy</button>
              <button type="submit" class="btn btn-primary" :disabled="creatingSession">
                {{ creatingSession ? 'Đang tạo...' : 'Tạo phiên' }}
              </button>
            </div>
          </form>
        </div>
      </div>
    </div>

    <div v-else class="error">Không tìm thấy nhóm</div>
  </div>
</template>

<script setup>
import { ref, onMounted } from 'vue'
import { useRoute, useRouter } from 'vue-router'
import { groupsAPI, sessionsAPI } from '../services/api'

const route = useRoute()
const router = useRouter()

const group = ref(null)
const loading = ref(true)
const showAddMember = ref(false)
const showCreateSession = ref(false)
const newMemberEmail = ref('')
const newSessionName = ref('')
const memberError = ref('')
const sessionError = ref('')
const addingMember = ref(false)
const creatingSession = ref(false)

const loadGroup = async () => {
  try {
    loading.value = true
    const response = await groupsAPI.getById(route.params.id)
    group.value = response.data
  } catch (error) {
    console.error('Error loading group:', error)
  } finally {
    loading.value = false
  }
}

const addMember = async () => {
  try {
    addingMember.value = true
    memberError.value = ''

    await groupsAPI.addMember(route.params.id, { email: newMemberEmail.value })

    newMemberEmail.value = ''
    showAddMember.value = false
    await loadGroup()
  } catch (error) {
    memberError.value = error.response?.data || 'Không thể thêm thành viên. Vui lòng kiểm tra email.'
  } finally {
    addingMember.value = false
  }
}

const removeMember = async (memberId) => {
  if (!confirm('Bạn có chắc muốn xóa thành viên này?')) return

  try {
    await groupsAPI.removeMember(route.params.id, memberId)
    await loadGroup()
  } catch (error) {
    alert('Không thể xóa thành viên')
  }
}

const createSession = async () => {
  try {
    creatingSession.value = true
    sessionError.value = ''

    const response = await sessionsAPI.create({
      groupId: route.params.id,
      name: newSessionName.value
    })

    newSessionName.value = ''
    showCreateSession.value = false

    // Navigate to new session
    router.push(`/sessions/${response.data.id}`)
  } catch (error) {
    sessionError.value = 'Không thể tạo phiên mua. Vui lòng thử lại.'
  } finally {
    creatingSession.value = false
  }
}

const getInitials = (name) => {
  if (!name) return '?'
  const parts = name.split(' ')
  if (parts.length >= 2) {
    return parts[0][0] + parts[parts.length - 1][0]
  }
  return name.substring(0, 2)
}

const formatDate = (date) => {
  return new Date(date).toLocaleDateString('vi-VN', {
    year: 'numeric',
    month: 'long',
    day: 'numeric'
  })
}

onMounted(loadGroup)
</script>

<style scoped>
.header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 30px;
}

.header-actions {
  display: flex;
  gap: 10px;
}

.section {
  margin-top: 40px;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 20px;
}

.members-list {
  display: grid;
  gap: 15px;
}

.member-card {
  display: flex;
  justify-content: space-between;
  align-items: center;
}

.member-info {
  display: flex;
  gap: 15px;
  align-items: center;
}

.avatar {
  width: 50px;
  height: 50px;
  border-radius: 50%;
  background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
  color: white;
  display: flex;
  align-items: center;
  justify-content: center;
  font-weight: bold;
  font-size: 18px;
  text-transform: uppercase;
}

.member-info h4 {
  margin: 0 0 5px 0;
}

.member-info p {
  margin: 0;
  color: #666;
  font-size: 14px;
}

.role-badge {
  display: inline-block;
  padding: 3px 10px;
  border-radius: 12px;
  font-size: 12px;
  font-weight: 500;
  margin-top: 5px;
}

.role-admin {
  background: #ff9800;
  color: white;
}

.role-member {
  background: #e0e0e0;
  color: #333;
}

.btn-remove {
  background: #f44336;
  color: white;
  border: none;
  padding: 8px 15px;
  border-radius: 5px;
  cursor: pointer;
  font-size: 14px;
}

.btn-remove:hover {
  background: #d32f2f;
}

.sessions-list {
  display: grid;
  grid-template-columns: repeat(auto-fill, minmax(300px, 1fr));
  gap: 20px;
}

.session-card h3 {
  margin-bottom: 10px;
  color: #333;
}

.session-card p {
  margin: 5px 0;
  color: #666;
}

.date {
  font-size: 12px;
  color: #999;
  margin: 10px 0;
}

.status-active {
  color: #4CAF50;
  font-weight: bold;
}

.status-completed {
  color: #2196F3;
  font-weight: bold;
}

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
}

.modal-content {
  width: 90%;
  max-width: 500px;
}

.modal-content h2 {
  margin-bottom: 20px;
}

.modal-actions {
  display: flex;
  gap: 10px;
  justify-content: flex-end;
  margin-top: 20px;
}

.form-group small {
  display: block;
  margin-top: 5px;
  color: #666;
  font-size: 12px;
}

.loading {
  text-align: center;
  padding: 60px;
  font-size: 18px;
  color: #666;
}

.empty-state {
  text-align: center;
  padding: 60px 20px;
}

.empty-state p {
  margin-bottom: 20px;
  color: #666;
}
</style>
