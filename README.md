# React GIS App

一個使用 React、Leaflet、ASP.NET Core 與 PostgreSQL/PostGIS 建置的 GIS 地圖展示應用程式。前端會從後端 API 載入高雄市村里邊界及便利商店點位，並以互動式地圖圖層呈現。

## 功能

- 顯示 OpenStreetMap 底圖
- 顯示高雄市村里邊界 GeoJSON 圖層
- 顯示各村里的面積與 7-11 門市數量密度
- 顯示便利商店點位圖層
- 支援圖層開關與滑鼠 Hover 資訊提示
- 使用 Leaflet 進行地圖互動
- 使用 ASP.NET Core 提供 GeoJSON API

## 技術架構

### 前端

- React 19
- Vite 8
- React Leaflet
- Leaflet
- ESLint

### 後端

- ASP.NET Core 10
- Entity Framework Core 10
- Npgsql
- NetTopologySuite
- ASP.NET Core OpenAPI

### 資料庫

- PostgreSQL
- PostGIS
- PostGIS Topology

## 專案結構

```text
React_GIS_App/
├── React_GIS_App.Server/       # ASP.NET Core API 與 EF Core
│   ├── Controllers/            # Villages、Stores、Gis API
│   ├── Models/                 # 資料模型與 DbContext
│   ├── Services/               # 商業邏輯服務
│   └── Migrations/             # Entity Framework Migration
└── react_gis_app.client/       # React + Vite 前端
	└── src/
		└── App.jsx             # 地圖主畫面
```

## 環境需求

請先安裝：

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Node.js 與 npm
- PostgreSQL
- PostGIS 與 PostGIS Topology

確認安裝：

```powershell
dotnet --version
node --version
npm --version
```

## 資料庫設定

專案預期 PostgreSQL 中已有以下資料表：

- `villages`
- `convenience_stores`

資料表需包含空間欄位：

- 村里資料：`geom`，建議為 `geometry(Geometry,4326)`
- 便利商店：`geom`，建議為 `geometry(Point,4326)`
- 村里資料需包含 `countyname`、`townname`、`villname`、`area_km2` 與 `store_711_count`
- 便利商店資料需包含 `store_name` 與 `address`

在 `React_GIS_App.Server/appsettings.json` 或開發環境設定中設定連線字串：

```json
{
  "ConnectionStrings": {
	"DefaultConnection": "Host=localhost;Port=5432;Database=your_database;Username=your_username;Password=your_password"
  }
}
```

建議不要將密碼直接提交到 Git；開發時可以使用 .NET 使用者機密：

```powershell
dotnet user-secrets init --project React_GIS_App.Server
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=your_database;Username=your_username;Password=your_password" --project React_GIS_App.Server
```

PostGIS 擴充功能需在目標資料庫啟用：

```sql
CREATE EXTENSION IF NOT EXISTS postgis;
CREATE EXTENSION IF NOT EXISTS postgis_topology;
```

## 安裝與執行

### 方法一：使用 Visual Studio

1. 開啟 `React_GIS_App.slnx`
2. 設定 PostgreSQL 連線字串
3. 啟動專案
4. Visual Studio 會透過 SPA Proxy 啟動前端開發伺服器

### 方法二：使用命令列

安裝前端套件：

```powershell
cd react_gis_app.client
npm install
cd ..
```

啟動後端：

```powershell
dotnet run --project React_GIS_App.Server --launch-profile https
```

ASP.NET Core 預設會透過 `Microsoft.AspNetCore.SpaProxy` 啟動 Vite。開發環境使用的網址包含：

- 前端：<https://localhost:35985>
- 後端：<https://localhost:7007>
- HTTP 備用網址：<http://localhost:5048>

首次執行時，Vite 設定會嘗試產生本機 HTTPS 開發憑證。

如需僅啟動前端：

```powershell
cd react_gis_app.client
npm run dev
```

## API

| 方法 | 路徑 | 說明 |
|---|---|---|
| GET | `/api/villages/kaohsiung` | 回傳高雄市村里 Polygon GeoJSON |
| GET | `/api/stores` | 回傳便利商店 Point GeoJSON |
| GET | `/api/gis` | 回傳示例地點資料 |
| GET | `/weatherforecast` | 範本天氣預報 API |
| GET | `/openapi/v1.json` | 開發環境 OpenAPI 文件端點 |

可在 Visual Studio 中使用 `React_GIS_App.Server.http` 測試 API。

## 前端開發指令

```powershell
cd react_gis_app.client
npm run dev       # 啟動開發伺服器
npm run build     # 建置正式版
npm run lint      # 執行 ESLint
npm run preview   # 預覽正式版建置
```

## 地圖密度顯示

村里圖層依照門市數量除以村里面積計算密度：

| 每平方公里門市數量 | 顯示顏色 |
|---|---|
| 0 或無面積資料 | 淺灰色 |
| 0 - 1 | 黃色 |
| 1 - 3 | 淺橘色 |
| 3 - 5 | 紅色 |
| 5 - 7 | 深紅色 |
| 7 以上 | 深紫紅色 |

## 建置與驗證

建置整個解決方案：

```powershell
dotnet build React_GIS_App.slnx
```

建置前端：

```powershell
cd react_gis_app.client
npm run build
```

## 常見問題

### 無法連線資料庫

- 確認 PostgreSQL 正在執行
- 確認連線字串中的主機、埠號、資料庫名稱、帳號與密碼正確
- 確認目標資料庫已啟用 PostGIS
- 確認資料表名稱與欄位名稱符合模型設定

### 地圖無法載入資料

- 確認後端已啟動
- 瀏覽器開發者工具中確認 `/api/villages/kaohsiung` 與 `/api/stores` 回傳成功
- 確認資料庫記錄的 `geom` 不為空且座標系為 EPSG:4326

### HTTPS 開發憑證問題

可執行以下指令建立或更新本機開發憑證：

```powershell
dotnet dev-certs https --trust
```
