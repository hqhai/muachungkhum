<template>
  <div class="auth-page">
    <div class="auth-container">
      <!-- SHIBA Welcome -->
      <div class="shiba-welcome">
        <ShibaMascot />
        <h1>🐕 Mua Chung Khum</h1>
        <p>Bắt đầu hành trình mua sắm cùng nhau!</p>
      </div>

      <!-- Register Card -->
      <div class="auth-card card">
        <div class="card-header">
          <h2>Đăng ký tài khoản</h2>
          <p>Tạo tài khoản để bắt đầu mua chung!</p>
        </div>

        <form @submit.prevent="handleRegister">
          <div class="form-group">
            <label>👤 Tên hiển thị</label>
            <input
              type="text"
              v-model="displayName"
              required
              placeholder="Nguyễn Văn A"
              autofocus
            />
          </div>
          <div class="form-group">
            <label>📧 Email</label>
            <input
              type="email"
              v-model="email"
              required
              placeholder="email@example.com"
            />
          </div>
          <div class="form-group">
            <label>🔒 Mật khẩu</label>
            <input
              type="password"
              v-model="password"
              required
              placeholder="Ít nhất 6 ký tự"
            />
          </div>
          <div class="form-group">
            <label>🔑 Xác nhận mật khẩu</label>
            <input
              type="password"
              v-model="confirmPassword"
              required
              placeholder="Nhập lại mật khẩu"
            />
          </div>
          <div v-if="error" class="error">❌ {{ error }}</div>
          <div v-if="success" class="success">✅ {{ success }}</div>
          <button type="submit" class="btn btn-primary" :disabled="loading">
            {{ loading ? '🐕 Đang đăng ký...' : '🎉 Đăng ký ngay' }}
          </button>
        </form>

        <p class="auth-link">
          Đã có tài khoản? <router-link to="/login">Đăng nhập 🚀</router-link>
        </p>
      </div>
    </div>

    <!-- Floating paws -->
    <div class="floating-paws">
      <span class="paw paw-1">🐾</span>
      <span class="paw paw-2">🐾</span>
      <span class="paw paw-3">🐾</span>
      <span class="paw paw-4">🐾</span>
      <span class="paw paw-5">🐾</span>
    </div>
  </div>
</template>

<script setup>
import { ref } from 'vue'
import { useRouter } from 'vue-router'
import { authAPI } from '../services/api'
import ShibaMascot from '../components/ShibaMascot.vue'

const router = useRouter()

const displayName = ref('')
const email = ref('')
const password = ref('')
const confirmPassword = ref('')
const error = ref('')
const success = ref('')
const loading = ref(false)

const handleRegister = async () => {
  try {
    loading.value = true
    error.value = ''
    success.value = ''

    if (password.value !== confirmPassword.value) {
      error.value = 'Mật khẩu xác nhận không khớp'
      return
    }

    if (password.value.length < 6) {
      error.value = 'Mật khẩu phải có ít nhất 6 ký tự'
      return
    }

    await authAPI.register({
      email: email.value,
      password: password.value,
      displayName: displayName.value
    })

    success.value = 'Đăng ký thành công! Đang chuyển đến trang đăng nhập...'

    setTimeout(() => {
      router.push('/login')
    }, 2000)
  } catch (err) {
    error.value = err.response?.data?.errors?.join(', ') || 'Đăng ký thất bại. Vui lòng thử lại.'
  } finally {
    loading.value = false
  }
}
</script>

<style scoped>
.auth-page {
  display: flex;
  justify-content: center;
  align-items: center;
  min-height: 100vh;
  background: linear-gradient(135deg, var(--shiba-light-8) 0%, var(--shiba-light-6) 100%);
  padding: 20px;
  position: relative;
  overflow: hidden;
}

.auth-container {
  width: 100%;
  max-width: 450px;
  z-index: 10;
}

.shiba-welcome {
  text-align: center;
  margin-bottom: 30px;
  animation: fadeInDown 0.8s ease;
}

@keyframes fadeInDown {
  from {
    opacity: 0;
    transform: translateY(-30px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.shiba-welcome h1 {
  font-size: 32px;
  color: var(--shiba-primary);
  margin: 15px 0 8px;
  text-shadow: 2px 2px 4px var(--shiba-shadow);
}

.shiba-welcome p {
  font-size: 16px;
  color: var(--shiba-text);
}

.auth-card {
  animation: fadeInUp 0.8s ease;
}

@keyframes fadeInUp {
  from {
    opacity: 0;
    transform: translateY(30px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.card-header {
  text-align: center;
  margin-bottom: 25px;
}

.card-header h2 {
  color: var(--shiba-primary);
  margin-bottom: 8px;
  font-size: 24px;
}

.card-header p {
  font-size: 14px;
  color: var(--shiba-text-light);
}

.form-group {
  margin-bottom: 18px;
}

.form-group label {
  display: block;
  margin-bottom: 8px;
  font-weight: bold;
  color: var(--shiba-text);
  font-size: 14px;
}

.btn {
  width: 100%;
  margin-top: 10px;
  font-size: 16px;
}

.auth-link {
  text-align: center;
  margin-top: 25px;
  font-size: 14px;
  color: var(--shiba-text);
}

.auth-link a {
  color: var(--shiba-primary);
  text-decoration: none;
  font-weight: bold;
  transition: all 0.3s ease;
}

.auth-link a:hover {
  color: var(--shiba-accent);
  text-decoration: underline;
}

/* Floating Paws */
.floating-paws {
  position: absolute;
  top: 0;
  left: 0;
  right: 0;
  bottom: 0;
  pointer-events: none;
  overflow: hidden;
}

.paw {
  position: absolute;
  font-size: 40px;
  opacity: 0.15;
  animation: float-paw 15s infinite ease-in-out;
}

.paw-1 {
  top: 10%;
  left: 10%;
  animation-delay: 0s;
}

.paw-2 {
  top: 60%;
  right: 15%;
  animation-delay: 3s;
}

.paw-3 {
  bottom: 20%;
  left: 20%;
  animation-delay: 6s;
}

.paw-4 {
  top: 30%;
  right: 25%;
  animation-delay: 9s;
}

.paw-5 {
  bottom: 40%;
  right: 10%;
  animation-delay: 12s;
}

@keyframes float-paw {
  0%, 100% {
    transform: translateY(0) rotate(0deg);
  }
  25% {
    transform: translateY(-30px) rotate(10deg);
  }
  50% {
    transform: translateY(0) rotate(-10deg);
  }
  75% {
    transform: translateY(-20px) rotate(5deg);
  }
}
</style>
