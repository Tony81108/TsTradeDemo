<script setup>
import { ref, onMounted } from 'vue'

const trades = ref([])
const editingId = ref(null)

const newTrade = ref({
  stockCode: '',
  stockName: '',
  tradeType: 'BUY',
  quantity: 0,
  price: 0,
  tradeDate: ''
})

// ========================
// 共用功能
// ========================

// 清空表單
function resetForm() {
  newTrade.value = {
    stockCode: '',
    stockName: '',
    tradeType: 'BUY',
    quantity: 0,
    price: 0,
    tradeDate: ''
  }
}

// 驗證表單
function validateTrade() {
  if (
    !newTrade.value.stockCode ||
    !newTrade.value.stockName ||
    newTrade.value.quantity <= 0 ||
    newTrade.value.price <= 0 ||
    !newTrade.value.tradeDate
  ) {
    alert('請完整填寫交易資料')
    return false
  }

  return true
}

// 取消編輯
function cancelEdit() {
  editingId.value = null
  resetForm()
}

// 日期格式化
function formatDate(dateString) {
  return new Date(dateString).toLocaleString('zh-TW')
}

// BUY / SELL 顯示中文
function formatTradeType(type) {
  return type === 'BUY' ? '買進' : '賣出'
}

// 價格格式化
function formatPrice(price) {
  return Number(price).toLocaleString('zh-TW', {
    minimumFractionDigits: 2,
    maximumFractionDigits: 2
  })
}

// ========================
// GET 查詢
// ========================

async function loadTrades() {
  try {
    const response = await fetch(
      'https://localhost:7098/api/Trades'
    )

    if (!response.ok) {
      throw new Error('讀取交易資料失敗')
    }

    trades.value = await response.json()
  } catch (error) {
    console.error(error)
    alert('讀取交易資料失敗，請確認後端 API 是否正常啟動')
  }
}

// ========================
// POST 新增
// ========================

async function createTrade() {
  if (!validateTrade()) {
    return
  }

  try {
    const response = await fetch(
      'https://localhost:7098/api/Trades',
      {
        method: 'POST',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(newTrade.value)
      }
    )

    if (!response.ok) {
      throw new Error('新增交易失敗')
    }

    const data = await response.json()

    trades.value.push(data)

    resetForm()
  } catch (error) {
    console.error(error)
    alert('新增交易失敗，請稍後再試')
  }
}

// ========================
// DELETE 刪除
// ========================

async function deleteTrade(id) {
  const confirmed = confirm(
    '確定要刪除這筆交易嗎？'
  )

  if (!confirmed) {
    return
  }

  try {
    const response = await fetch(
      `https://localhost:7098/api/Trades/${id}`,
      {
        method: 'DELETE'
      }
    )

    if (!response.ok) {
      throw new Error('刪除交易失敗')
    }

    trades.value = trades.value.filter(
      trade => trade.id !== id
    )
  } catch (error) {
    console.error(error)
    alert('刪除交易失敗，請稍後再試')
  }
}

// ========================
// PUT 更新
// ========================

async function updateTrade() {
  if (!validateTrade()) {
    return
  }

  try {
    const response = await fetch(
      `https://localhost:7098/api/Trades/${editingId.value}`,
      {
        method: 'PUT',
        headers: {
          'Content-Type': 'application/json'
        },
        body: JSON.stringify(newTrade.value)
      }
    )

    if (!response.ok) {
      throw new Error('更新交易失敗')
    }

    const data = await response.json()

    const index = trades.value.findIndex(
      trade => trade.id === editingId.value
    )

    if (index !== -1) {
      trades.value[index] = data
    }

    editingId.value = null

    resetForm()
  } catch (error) {
    console.error(error)
    alert('更新交易失敗，請稍後再試')
  }
}

// ========================
// 進入編輯模式
// ========================

function editTrade(trade) {
  editingId.value = trade.id

  newTrade.value = {
    stockCode: trade.stockCode,
    stockName: trade.stockName,
    tradeType: trade.tradeType,
    quantity: trade.quantity,
    price: trade.price,
    tradeDate: trade.tradeDate
  }

  window.scrollTo({
    top: 0,
    behavior: 'smooth'
  })
}

// ========================
// 頁面初始化
// ========================

onMounted(() => {
  loadTrades()
})
</script>

<template>
  <main class="container">

    <!-- 頁面標題 -->
    <header class="page-header">
      <div>
        <h1>證券交易紀錄管理系統</h1>
        <p>Trade Management System</p>
      </div>
    </header>

    <!-- 新增 / 編輯交易 -->
    <section class="form-card">

      <div class="section-title">

        <h2>
          {{ editingId === null ? '新增交易' : '編輯交易' }}
        </h2>

        <span
          v-if="editingId !== null"
          class="editing-badge"
        >
          編輯中
        </span>

      </div>

      <div class="form-grid">

        <!-- 股票代碼 -->
        <div class="form-group">
          <label>股票代碼</label>

          <input
            v-model="newTrade.stockCode"
            placeholder="例如：2330"
          />
        </div>

        <!-- 股票名稱 -->
        <div class="form-group">
          <label>股票名稱</label>

          <input
            v-model="newTrade.stockName"
            placeholder="例如：台積電"
          />
        </div>

        <!-- 交易類型 -->
        <div class="form-group">
          <label>交易類型</label>

          <select v-model="newTrade.tradeType">

            <option value="BUY">
              買進 BUY
            </option>

            <option value="SELL">
              賣出 SELL
            </option>

          </select>
        </div>

        <!-- 數量 -->
        <div class="form-group">
          <label>數量</label>

          <input
            v-model.number="newTrade.quantity"
            type="number"
            min="1"
            placeholder="例如：1000"
          />
        </div>

        <!-- 成交價格 -->
        <div class="form-group">
          <label>成交價格</label>

          <input
            v-model.number="newTrade.price"
            type="number"
            min="0"
            step="0.01"
            placeholder="例如：1200"
          />
        </div>

        <!-- 交易日期 -->
        <div class="form-group">
          <label>交易日期</label>

          <input
            v-model="newTrade.tradeDate"
            type="datetime-local"
          />
        </div>

      </div>

      <!-- 操作按鈕 -->
      <div class="form-actions">

        <button
          v-if="editingId === null"
          class="btn btn-primary"
          @click="createTrade"
        >
          ＋ 新增交易
        </button>

        <button
          v-else
          class="btn btn-primary"
          @click="updateTrade"
        >
          儲存修改
        </button>

        <button
          v-if="editingId !== null"
          class="btn btn-secondary"
          @click="cancelEdit"
        >
          取消編輯
        </button>

      </div>

    </section>

    <!-- 交易紀錄 -->
    <section class="table-card">

      <div class="table-header">

        <div>
          <h2>交易紀錄</h2>

          <p>
            共 {{ trades.length }} 筆資料
          </p>
        </div>

      </div>

      <div class="table-wrapper">

        <table>

          <thead>

            <tr>
              <th>股票代碼</th>
              <th>股票名稱</th>
              <th>交易類型</th>
              <th>數量</th>
              <th>價格</th>
              <th>交易日期</th>
              <th>操作</th>
            </tr>

          </thead>

          <tbody>

            <tr
              v-for="trade in trades"
              :key="trade.id"
            >

              <td class="stock-code">
                {{ trade.stockCode }}
              </td>

              <td>
                {{ trade.stockName }}
              </td>

              <td>

                <span
                  :class="
                    trade.tradeType === 'BUY'
                      ? 'trade-type buy'
                      : 'trade-type sell'
                  "
                >
                  {{ formatTradeType(trade.tradeType) }}
                </span>

              </td>

              <td>
                {{ Number(trade.quantity).toLocaleString() }}
              </td>

              <td class="price">
                {{ formatPrice(trade.price) }}
              </td>

              <td>
                {{ formatDate(trade.tradeDate) }}
              </td>

              <td class="action-buttons">

                <button
                  class="btn-edit"
                  @click="editTrade(trade)"
                >
                  編輯
                </button>

                <button
                  class="btn-delete"
                  @click="deleteTrade(trade.id)"
                >
                  刪除
                </button>

              </td>

            </tr>

            <!-- 沒有資料 -->
            <tr v-if="trades.length === 0">

              <td
                colspan="7"
                class="empty"
              >
                目前沒有交易紀錄
              </td>

            </tr>

          </tbody>

        </table>

      </div>

    </section>

  </main>
</template>

<style>
/* ========================
   全域
======================== */

* {
  box-sizing: border-box;
}

body {
  margin: 0;
  background: #f5f7fa;
  color: #1f2937;

  font-family:
    Arial,
    "Microsoft JhengHei",
    sans-serif;
}

button,
input,
select {
  font-family: inherit;
}

/* ========================
   整體容器
======================== */

.container {
  width: min(1180px, 94%);
  margin: 0 auto;
  padding: 40px 0 60px;
}

/* ========================
   頁面標題
======================== */

.page-header {
  margin-bottom: 24px;
}

.page-header h1 {
  margin: 0;
  font-size: 30px;
  font-weight: 700;
  color: #172554;
}

.page-header p {
  margin: 7px 0 0;
  color: #64748b;
  font-size: 14px;
}

/* ========================
   卡片
======================== */

.form-card,
.table-card {
  background: white;
  border: 1px solid #e5e7eb;
  border-radius: 12px;
  padding: 24px;
  margin-bottom: 24px;

  box-shadow:
    0 2px 8px rgba(0, 0, 0, 0.04);
}

/* ========================
   區塊標題
======================== */

.section-title {
  display: flex;
  align-items: center;
  gap: 12px;
  margin-bottom: 20px;
}

.section-title h2 {
  margin: 0;
  font-size: 20px;
}

.editing-badge {
  padding: 4px 9px;
  border-radius: 20px;
  background: #fff7ed;
  color: #c2410c;
  font-size: 12px;
  font-weight: 600;
}

/* ========================
   表單
======================== */

.form-grid {
  display: grid;

  grid-template-columns:
    repeat(3, minmax(0, 1fr));

  gap: 18px;
}

.form-group {
  display: flex;
  flex-direction: column;
  gap: 7px;
}

.form-group label {
  font-size: 14px;
  font-weight: 600;
  color: #475569;
}

.form-group input,
.form-group select {
  width: 100%;
  height: 42px;
  padding: 0 12px;

  border:
    1px solid #cbd5e1;

  border-radius: 7px;
  background: white;
  font-size: 14px;
  outline: none;

  transition: 0.2s;
}

.form-group input:focus,
.form-group select:focus {
  border-color: #2563eb;

  box-shadow:
    0 0 0 3px rgba(37, 99, 235, 0.1);
}

/* ========================
   表單按鈕
======================== */

.form-actions {
  display: flex;
  gap: 10px;
  margin-top: 22px;
}

.btn {
  border: none;
  border-radius: 7px;
  padding: 10px 18px;

  cursor: pointer;

  font-size: 14px;
  font-weight: 600;
}

.btn-primary {
  background: #1d4ed8;
  color: white;
}

.btn-primary:hover {
  background: #1e40af;
}

.btn-secondary {
  background: #e2e8f0;
  color: #334155;
}

.btn-secondary:hover {
  background: #cbd5e1;
}

/* ========================
   表格標題
======================== */

.table-header {
  display: flex;
  justify-content: space-between;
  align-items: center;

  margin-bottom: 18px;
}

.table-header h2 {
  margin: 0;
  font-size: 20px;
}

.table-header p {
  margin: 5px 0 0;
  color: #64748b;
  font-size: 13px;
}

/* ========================
   表格
======================== */

.table-wrapper {
  overflow-x: auto;
}

table {
  width: 100%;
  border-collapse: collapse;
}

thead {
  background: #f8fafc;
}

th {
  text-align: left;

  padding: 13px 12px;

  color: #475569;

  font-size: 13px;
  font-weight: 600;

  border-bottom:
    1px solid #e2e8f0;

  white-space: nowrap;
}

td {
  padding: 15px 12px;

  border-bottom:
    1px solid #f1f5f9;

  font-size: 14px;

  vertical-align: middle;
}

tbody tr:hover {
  background: #f8fafc;
}

.stock-code {
  font-weight: 700;
  color: #1e3a8a;
}

.price {
  font-weight: 600;
}

/* ========================
   買進 / 賣出
======================== */

.trade-type {
  display: inline-block;

  min-width: 50px;

  padding: 5px 9px;

  border-radius: 20px;

  text-align: center;

  font-size: 12px;
  font-weight: 700;
}

.trade-type.buy {
  background: #fee2e2;
  color: #b91c1c;
}

.trade-type.sell {
  background: #dcfce7;
  color: #15803d;
}

/* ========================
   編輯 / 刪除
======================== */

.action-buttons {
  white-space: nowrap;
}

.btn-edit,
.btn-delete {
  border: none;
  border-radius: 6px;

  padding: 7px 11px;

  cursor: pointer;

  font-size: 13px;
}

.btn-edit {
  background: #e0e7ff;
  color: #3730a3;
  margin-right: 6px;
}

.btn-edit:hover {
  background: #c7d2fe;
}

.btn-delete {
  background: #fee2e2;
  color: #b91c1c;
}

.btn-delete:hover {
  background: #fecaca;
}

/* ========================
   空資料
======================== */

.empty {
  padding: 40px;
  text-align: center;
  color: #94a3b8;
}

/* ========================
   手機版
======================== */

@media (max-width: 800px) {

  .container {
    padding-top: 24px;
  }

  .form-grid {
    grid-template-columns: 1fr;
  }

  .page-header h1 {
    font-size: 24px;
  }

  .form-card,
  .table-card {
    padding: 18px;
  }

}
</style>