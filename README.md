# TsTradeDemo - 證券交易紀錄管理系統

一個以證券交易紀錄為情境開發的前後端分離 CRUD Demo。

使用 ASP.NET Core Web API、C#、Dapper、SQL Server 與 Vue 3 實作，提供交易紀錄的新增、查詢、修改與刪除功能。

## 專案目的

此專案主要用於練習與展示企業系統常見的前後端開發流程，包括：

- RESTful API 設計
- C# / ASP.NET Core Web API
- Dapper 資料庫存取
- SQL Server 資料管理
- Vue 3 前端操作
- 前後端 API 串接
- 基本資料驗證與錯誤處理
- Git 版本控制

## 技術架構

### Backend

- C#
- .NET 8
- ASP.NET Core Web API
- Dapper
- Microsoft.Data.SqlClient
- Swagger

### Frontend

- Vue 3
- JavaScript
- Vite
- Fetch API
- HTML / CSS

### Database

- SQL Server

### Version Control

- Git
- GitHub

## 系統功能

目前提供以下交易紀錄管理功能：

- 查詢全部交易紀錄
- 查詢單筆交易紀錄
- 新增交易紀錄
- 修改交易紀錄
- 刪除交易紀錄
- 前端輸入資料驗證
- API 基本錯誤處理
- 買進 / 賣出狀態顯示
- 交易日期與價格格式化
- RWD 基本版面配置

## Trade 資料模型

| 欄位 | 說明 |
|---|---|
| Id | 交易紀錄 ID |
| StockCode | 股票代碼 |
| StockName | 股票名稱 |
| TradeType | BUY / SELL |
| Quantity | 交易數量 |
| Price | 成交價格 |
| TradeDate | 交易日期 |
| CreatedAt | 建立時間 |

## API

| Method | Endpoint | 功能 |
|---|---|---|
| GET | `/api/Trades` | 查詢全部交易 |
| GET | `/api/Trades/{id}` | 查詢單筆交易 |
| POST | `/api/Trades` | 新增交易 |
| PUT | `/api/Trades/{id}` | 修改交易 |
| DELETE | `/api/Trades/{id}` | 刪除交易 |

## 系統架構

```text
Vue 3 Frontend
      │
      │ HTTP / JSON
      ▼
ASP.NET Core Web API
      │
      │ Dapper
      ▼
SQL Server
```

## API 處理流程

以新增交易為例：

```text
使用者輸入交易資料
        ↓
Vue 進行基本資料驗證
        ↓
Fetch API 發送 POST Request
        ↓
ASP.NET Core Controller 接收資料
        ↓
Dapper 執行參數化 SQL
        ↓
SQL Server 新增交易紀錄
        ↓
API 回傳新增結果
        ↓
Vue 更新交易列表
```

## 安全性

資料庫操作使用 Dapper 參數化 SQL，例如：

```csharp
var sql = "SELECT * FROM Trades WHERE Id = @Id";

var trade = connection.QueryFirstOrDefault<Trade>(
    sql,
    new { Id = id }
);
```

避免直接將使用者輸入拼接至 SQL 字串，降低 SQL Injection 風險。

## 專案結構

```text
TsTradeDemo
│
├── TsTradeDemo.Api
│   ├── Controllers
│   │   └── TradesController.cs
│   ├── Models
│   │   └── Trade.cs
│   └── Program.cs
│
└── TsTradeDemo.Web
    └── src
        ├── App.vue
        └── main.js
```

## 後續可擴充項目

若進一步往正式系統發展，可加入：

- Service / Repository 分層
- DTO
- 後端資料驗證
- 全域 Exception Handling
- Logging
- Authentication / Authorization
- Unit Test
- 分頁與搜尋
- 交易統計與報表