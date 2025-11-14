<template>
  <div class="container">
    <ShibaLoading v-if="loading" />

    <div v-else-if="session">
      <div class="header">
        <div>
          <h1>{{ session.name }}</h1>
          <p class="subtitle">Nhóm: {{ session.group?.name }}</p>
        </div>
        <div class="header-actions">
          <button @click="calculateDebts" class="btn btn-primary" :disabled="calculating">
            {{ calculating ? 'Đang tính...' : 'Tính tiền' }}
          </button>
          <router-link :to="`/groups/${session.groupId}`" class="btn btn-secondary">
            Quay lại
          </router-link>
        </div>
      </div>

      <!-- Session Info -->
      <div class="card session-info">
        <h3>Thông tin phiên mua</h3>
        <div class="info-grid">
          <div>
            <strong>Người mua:</strong> {{ session.buyer?.displayName || session.buyer?.email }}
          </div>
          <div>
            <strong>Trạng thái:</strong>
            <span :class="'status-' + session.status.toLowerCase()">{{ session.status }}</span>
          </div>
          <div>
            <strong>Ngày tạo:</strong> {{ formatDate(session.createdAt) }}
          </div>
          <div>
            <strong>Tổng sản phẩm:</strong> {{ session.products?.length || 0 }}
          </div>
        </div>
      </div>

      <!-- Products Section -->
      <div class="section">
        <div class="section-header">
          <h2>Danh sách sản phẩm</h2>
          <button @click="showAddProduct = true" class="btn btn-primary">Thêm sản phẩm</button>
        </div>

        <div v-if="session.products && session.products.length > 0" class="products-list">
          <div v-for="product in session.products" :key="product.id" class="product-card card">
            <div class="product-header">
              <h3>{{ product.name }}</h3>
              <div class="product-actions">
                <button @click="editProduct(product)" class="btn-icon" title="Sửa">✏️</button>
                <button @click="deleteProduct(product.id)" class="btn-icon" title="Xóa">🗑️</button>
              </div>
            </div>

            <div class="product-info">
              <p><strong>Giá:</strong> {{ formatCurrency(product.price) }}</p>
              <p><strong>Số lượng:</strong> {{ product.quantity }}</p>
              <p><strong>Tổng:</strong> {{ formatCurrency(product.totalPrice || product.price * product.quantity) }}</p>
            </div>

            <!-- Product Shares -->
            <div class="shares-section">
              <div class="shares-header">
                <strong>Người chia:</strong>
                <button @click="assignProduct(product)" class="btn-small">Gán người</button>
              </div>
              <div v-if="product.shares && product.shares.length > 0" class="shares-list">
                <div v-for="share in product.shares" :key="share.id" class="share-item">
                  <span>{{ getUserName(share.userId) }}</span>
                  <span class="share-amount">{{ formatCurrency(share.shareAmount) }}</span>
                  <button @click="removeShare(product.id, share.id)" class="btn-icon-small">❌</button>
                </div>
              </div>
              <div v-else class="no-shares">Chưa gán cho ai</div>
            </div>
          </div>
        </div>
        <div v-else class="empty-state">
          <p>Chưa có sản phẩm nào</p>
          <button @click="showAddProduct = true" class="btn btn-primary">
            Thêm sản phẩm đầu tiên
          </button>
        </div>
      </div>

      <!-- Debts Summary -->
      <div v-if="debtsSummary" class="section">
        <h2>Bảng thống kê & Công nợ</h2>

        <!-- User Totals Table -->
        <div class="card">
          <h3>Bảng thống kê tiền</h3>
          <table class="summary-table">
            <thead>
              <tr>
                <th>Người</th>
                <th>Tổng tiền</th>
                <th>Trạng thái</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="(amount, userId) in debtsSummary.userTotals" :key="userId">
                <td>{{ getUserName(userId) }}</td>
                <td class="amount">{{ formatCurrency(amount) }}</td>
                <td>
                  <span v-if="userId === session.buyerId" class="badge badge-buyer">Người mua</span>
                  <span v-else class="badge badge-debtor">Nợ</span>
                </td>
              </tr>
            </tbody>
            <tfoot>
              <tr>
                <td><strong>Tổng cộng</strong></td>
                <td class="amount"><strong>{{ formatCurrency(debtsSummary.totalAmount) }}</strong></td>
                <td></td>
              </tr>
            </tfoot>
          </table>
        </div>

        <!-- Debts Table -->
        <div v-if="debtsSummary.debts && debtsSummary.debts.length > 0" class="card">
          <h3>Báo cáo công nợ</h3>
          <table class="debts-table">
            <thead>
              <tr>
                <th>Người nợ</th>
                <th>Nợ người</th>
                <th>Số tiền</th>
                <th>Trạng thái</th>
                <th>Thao tác</th>
              </tr>
            </thead>
            <tbody>
              <tr v-for="debt in debtsSummary.debts" :key="debt.id">
                <td>{{ debt.debtor?.displayName || debt.debtor?.email }}</td>
                <td>{{ debt.creditor?.displayName || debt.creditor?.email }}</td>
                <td class="amount">{{ formatCurrency(debt.amount) }}</td>
                <td>
                  <span :class="'badge ' + (debt.isPaid ? 'badge-paid' : 'badge-unpaid')">
                    {{ debt.isPaid ? 'Đã trả' : 'Chưa trả' }}
                  </span>
                </td>
                <td>
                  <button
                    v-if="!debt.isPaid"
                    @click="markDebtPaid(debt.id)"
                    class="btn-small btn-success"
                  >
                    Đánh dấu đã trả
                  </button>
                </td>
              </tr>
            </tbody>
          </table>
        </div>
      </div>

      <!-- Add/Edit Product Modal -->
      <div v-if="showAddProduct || editingProduct" class="modal-overlay" @click="closeProductModal">
        <div class="modal-content card" @click.stop>
          <h2>{{ editingProduct ? 'Sửa sản phẩm' : 'Thêm sản phẩm' }}</h2>
          <form @submit.prevent="saveProduct">
            <div class="form-group">
              <label>Tên sản phẩm</label>
              <input type="text" v-model="productForm.name" required placeholder="VD: Cơm gà" />
            </div>
            <div class="form-row">
              <div class="form-group">
                <label>Giá (VNĐ)</label>
                <input type="number" v-model="productForm.price" required min="0" step="1000" />
              </div>
              <div class="form-group">
                <label>Số lượng</label>
                <input type="number" v-model="productForm.quantity" required min="1" />
              </div>
            </div>
            <div class="total-preview">
              <strong>Tổng: {{ formatCurrency(productForm.price * productForm.quantity) }}</strong>
            </div>
            <div v-if="productError" class="error">{{ productError }}</div>
            <div class="modal-actions">
              <button type="button" @click="closeProductModal" class="btn">Hủy</button>
              <button type="submit" class="btn btn-primary" :disabled="savingProduct">
                {{ savingProduct ? 'Đang lưu...' : 'Lưu' }}
              </button>
            </div>
          </form>
        </div>
      </div>

      <!-- Assign Product Modal -->
      <div v-if="assigningProduct" class="modal-overlay" @click="closeAssignModal">
        <div class="modal-content card" @click.stop>
          <h2>Gán sản phẩm: {{ assigningProduct.name }}</h2>
          <p class="modal-subtitle">Tổng: {{ formatCurrency(assigningProduct.totalPrice || assigningProduct.price * assigningProduct.quantity) }}</p>

          <form @submit.prevent="addShare">
            <div class="form-group">
              <label>Chọn người</label>
              <select v-model="shareForm.userId" required>
                <option value="">-- Chọn người --</option>
                <option v-for="member in session.group?.members" :key="member.userId" :value="member.userId">
                  {{ member.user?.displayName || member.user?.email }}
                </option>
              </select>
            </div>
            <div class="form-group">
              <label>Số tiền (VNĐ)</label>
              <input type="number" v-model="shareForm.shareAmount" required min="0" step="1000" />
            </div>
            <div v-if="shareError" class="error">{{ shareError }}</div>
            <div class="modal-actions">
              <button type="button" @click="closeAssignModal" class="btn">Đóng</button>
              <button type="submit" class="btn btn-primary" :disabled="addingShare">
                {{ addingShare ? 'Đang thêm...' : 'Thêm' }}
              </button>
            </div>
          </form>

          <!-- Current Shares -->
          <div v-if="assigningProduct.shares && assigningProduct.shares.length > 0" class="current-shares">
            <h4>Đã gán:</h4>
            <div class="shares-list">
              <div v-for="share in assigningProduct.shares" :key="share.id" class="share-item">
                <span>{{ getUserName(share.userId) }}</span>
                <span class="share-amount">{{ formatCurrency(share.shareAmount) }}</span>
              </div>
            </div>
            <div class="shares-total">
              <strong>Tổng đã gán: {{ formatCurrency(getTotalAssigned(assigningProduct.shares)) }}</strong>
            </div>
          </div>
        </div>
      </div>
    </div>

    <div v-else class="error">Không tìm thấy phiên mua chung</div>
  </div>
</template>

<script setup>
import { ref, onMounted, computed } from 'vue'
import { useRoute } from 'vue-router'
import { sessionsAPI, productsAPI, debtsAPI } from '../services/api'
import ShibaLoading from '../components/ShibaLoading.vue'

const route = useRoute()

const session = ref(null)
const loading = ref(true)
const calculating = ref(false)
const debtsSummary = ref(null)

// Product form
const showAddProduct = ref(false)
const editingProduct = ref(null)
const productForm = ref({
  name: '',
  price: 0,
  quantity: 1
})
const productError = ref('')
const savingProduct = ref(false)

// Assign product
const assigningProduct = ref(null)
const shareForm = ref({
  userId: '',
  shareAmount: 0
})
const shareError = ref('')
const addingShare = ref(false)

const loadSession = async () => {
  try {
    loading.value = true
    const response = await sessionsAPI.getById(route.params.id)
    session.value = response.data
  } catch (error) {
    console.error('Error loading session:', error)
  } finally {
    loading.value = false
  }
}

const saveProduct = async () => {
  try {
    savingProduct.value = true
    productError.value = ''

    const data = {
      sessionId: route.params.id,
      name: productForm.value.name,
      price: parseFloat(productForm.value.price),
      quantity: parseInt(productForm.value.quantity)
    }

    if (editingProduct.value) {
      await productsAPI.update(editingProduct.value.id, {
        name: data.name,
        price: data.price,
        quantity: data.quantity
      })
    } else {
      await productsAPI.create(data)
    }

    closeProductModal()
    await loadSession()
  } catch (error) {
    productError.value = 'Không thể lưu sản phẩm. Vui lòng thử lại.'
  } finally {
    savingProduct.value = false
  }
}

const editProduct = (product) => {
  editingProduct.value = product
  productForm.value = {
    name: product.name,
    price: product.price,
    quantity: product.quantity
  }
}

const deleteProduct = async (productId) => {
  if (!confirm('Bạn có chắc muốn xóa sản phẩm này?')) return

  try {
    await productsAPI.delete(productId)
    await loadSession()
  } catch (error) {
    alert('Không thể xóa sản phẩm')
  }
}

const closeProductModal = () => {
  showAddProduct.value = false
  editingProduct.value = null
  productForm.value = { name: '', price: 0, quantity: 1 }
  productError.value = ''
}

const assignProduct = (product) => {
  assigningProduct.value = product
  shareForm.value = {
    userId: '',
    shareAmount: product.totalPrice || product.price * product.quantity
  }
}

const addShare = async () => {
  try {
    addingShare.value = true
    shareError.value = ''

    await productsAPI.addShare(assigningProduct.value.id, {
      userId: shareForm.value.userId,
      shareAmount: parseFloat(shareForm.value.shareAmount)
    })

    shareForm.value = {
      userId: '',
      shareAmount: assigningProduct.value.totalPrice || assigningProduct.value.price * assigningProduct.value.quantity
    }

    await loadSession()
  } catch (error) {
    shareError.value = 'Không thể thêm. Vui lòng thử lại.'
  } finally {
    addingShare.value = false
  }
}

const removeShare = async (productId, shareId) => {
  if (!confirm('Bạn có chắc muốn xóa?')) return

  try {
    await productsAPI.removeShare(productId, shareId)
    await loadSession()
  } catch (error) {
    alert('Không thể xóa')
  }
}

const closeAssignModal = () => {
  assigningProduct.value = null
  shareForm.value = { userId: '', shareAmount: 0 }
  shareError.value = ''
}

const calculateDebts = async () => {
  try {
    calculating.value = true
    const response = await sessionsAPI.calculateDebts(route.params.id)
    debtsSummary.value = response.data
    await loadSession()
  } catch (error) {
    alert('Không thể tính tiền. Vui lòng kiểm tra lại sản phẩm đã được gán.')
  } finally {
    calculating.value = false
  }
}

const markDebtPaid = async (debtId) => {
  try {
    await debtsAPI.markPaid(debtId)
    await calculateDebts()
  } catch (error) {
    alert('Không thể cập nhật')
  }
}

const getUserName = (userId) => {
  if (!session.value?.group?.members) return 'Unknown'
  const member = session.value.group.members.find(m => m.userId === userId)
  return member?.user?.displayName || member?.user?.email || 'Unknown'
}

const getTotalAssigned = (shares) => {
  return shares.reduce((sum, share) => sum + share.shareAmount, 0)
}

const formatCurrency = (amount) => {
  return new Intl.NumberFormat('vi-VN', {
    style: 'currency',
    currency: 'VND'
  }).format(amount || 0)
}

const formatDate = (date) => {
  return new Date(date).toLocaleDateString('vi-VN', {
    year: 'numeric',
    month: 'long',
    day: 'numeric',
    hour: '2-digit',
    minute: '2-digit'
  })
}

onMounted(loadSession)
</script>

<style scoped>
.header {
  margin-bottom: 25px;
}

.header h1 {
  font-size: 24px;
  color: var(--shiba-primary);
  margin-bottom: 5px;
}

.subtitle {
  color: var(--shiba-text-light);
  margin-top: 5px;
  font-size: 14px;
}

.header-actions {
  display: flex;
  gap: 10px;
  margin-top: 15px;
  flex-wrap: wrap;
}

.session-info {
  background: linear-gradient(135deg, var(--shiba-light-6) 0%, var(--shiba-light-8) 100%);
  border: 3px solid var(--shiba-primary);
}

.session-info h3 {
  margin-bottom: 15px;
  color: var(--shiba-primary);
}

.info-grid {
  display: grid;
  grid-template-columns: repeat(auto-fit, minmax(150px, 1fr));
  gap: 12px;
  font-size: 14px;
}

.info-grid strong {
  color: var(--shiba-text);
}

.section {
  margin-top: 30px;
}

.section h2 {
  font-size: 20px;
  color: var(--shiba-primary);
  margin-bottom: 15px;
}

.section-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 15px;
  flex-wrap: wrap;
  gap: 10px;
}

.section-header h2 {
  margin: 0;
}

.products-list {
  display: flex;
  flex-direction: column;
  gap: 12px;
}

.product-card {
  border-left: 5px solid var(--shiba-primary);
  transition: all 0.3s ease;
}

.product-card:hover {
  border-left-color: var(--shiba-accent);
}

.product-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 15px;
}

.product-header h3 {
  margin: 0;
  color: #333;
}

.product-actions {
  display: flex;
  gap: 10px;
}

.btn-icon {
  background: none;
  border: none;
  font-size: 20px;
  cursor: pointer;
  padding: 5px;
}

.btn-icon:hover {
  transform: scale(1.2);
}

.product-info {
  display: grid;
  grid-template-columns: repeat(3, 1fr);
  gap: 15px;
  margin-bottom: 20px;
  padding-bottom: 20px;
  border-bottom: 1px solid #eee;
}

.shares-section {
  margin-top: 15px;
}

.shares-header {
  display: flex;
  justify-content: space-between;
  align-items: center;
  margin-bottom: 10px;
}

.shares-list {
  display: flex;
  flex-direction: column;
  gap: 8px;
}

.share-item {
  display: flex;
  justify-content: space-between;
  align-items: center;
  padding: 10px 14px;
  background: var(--shiba-light-9);
  border-radius: 12px;
  border: 2px solid var(--shiba-light-5);
}

.share-amount {
  font-weight: bold;
  color: var(--shiba-primary);
}

.btn-icon-small {
  background: none;
  border: none;
  cursor: pointer;
  font-size: 14px;
}

.no-shares {
  color: #999;
  font-style: italic;
  padding: 10px;
}

.btn-small {
  padding: 6px 12px;
  font-size: 12px;
  border: 2px solid var(--shiba-primary);
  border-radius: 15px;
  cursor: pointer;
  background: var(--shiba-light-9);
  color: var(--shiba-text);
  font-weight: bold;
  transition: all 0.3s ease;
}

.btn-small:hover {
  background: var(--shiba-primary);
  color: white;
  transform: scale(1.05);
}

.btn-success {
  background: var(--shiba-success);
  border-color: var(--shiba-success);
  color: white;
}

.btn-success:hover {
  background: var(--shiba-primary);
  border-color: var(--shiba-primary);
}

.summary-table,
.debts-table {
  width: 100%;
  border-collapse: collapse;
  margin-top: 15px;
  font-size: 14px;
}

.summary-table th,
.summary-table td,
.debts-table th,
.debts-table td {
  padding: 12px;
  text-align: left;
  border-bottom: 2px solid var(--shiba-light-6);
}

.summary-table thead,
.debts-table thead {
  background: var(--shiba-light-8);
  color: var(--shiba-text);
}

.summary-table tfoot {
  background: var(--shiba-light-7);
  font-weight: bold;
  color: var(--shiba-primary);
}

.amount {
  font-weight: bold;
  color: var(--shiba-primary);
  text-align: right;
}

.badge {
  display: inline-block;
  padding: 5px 14px;
  border-radius: 15px;
  font-size: 12px;
  font-weight: bold;
}

.badge-buyer {
  background: linear-gradient(135deg, var(--shiba-primary) 0%, var(--shiba-light-2) 100%);
  color: white;
}

.badge-debtor {
  background: var(--shiba-accent);
  color: white;
}

.badge-paid {
  background: var(--shiba-success);
  color: white;
}

.badge-unpaid {
  background: var(--shiba-error);
  color: white;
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
  overflow-y: auto;
  padding: 20px;
}

.modal-content {
  width: 90%;
  max-width: 600px;
  max-height: 90vh;
  overflow-y: auto;
}

.modal-subtitle {
  color: #666;
  margin-bottom: 20px;
}

.form-row {
  display: grid;
  grid-template-columns: 1fr 1fr;
  gap: 15px;
}

.total-preview {
  text-align: right;
  padding: 12px;
  background: var(--shiba-light-8);
  border: 2px solid var(--shiba-light-4);
  border-radius: 15px;
  margin-bottom: 15px;
  color: var(--shiba-primary);
}

.current-shares {
  margin-top: 30px;
  padding-top: 20px;
  border-top: 3px solid var(--shiba-light-5);
}

.current-shares h4 {
  color: var(--shiba-primary);
}

.shares-total {
  margin-top: 10px;
  padding: 12px;
  background: var(--shiba-light-8);
  border: 2px solid var(--shiba-primary);
  border-radius: 15px;
  text-align: right;
  color: var(--shiba-primary);
}

.modal-actions {
  display: flex;
  gap: 10px;
  justify-content: flex-end;
  margin-top: 20px;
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

.status-active {
  color: var(--shiba-success);
  font-weight: bold;
}

.status-completed {
  color: var(--shiba-primary);
  font-weight: bold;
}

.empty-state {
  text-align: center;
  padding: 60px 20px;
}

.empty-state p {
  color: var(--shiba-text-light);
  margin-bottom: 20px;
}
</style>
