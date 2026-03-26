# StudyTracker — プロトタイプ v0.1

学習時間と教科スコアを可視化するBlazor Serverアプリ。

## 起動手順

```bash
# 1. このフォルダに移動
cd StudyTracker

# 2. パッケージ復元
dotnet restore

# 3. 起動
dotnet run
```

ブラウザで `https://localhost:5001` を開く。

## 現在の機能

| 機能 | 状態 |
|------|------|
| 5教科スコア 棒グラフ | ✅ 実装済み |
| 学習時間 円グラフ（ドーナツ） | ✅ 実装済み |
| 学習記録 入力フォーム | ✅ 実装済み |
| データ永続化（SQLite） | 🔜 今後実装 |

## ファイル構成

```
StudyTracker/
├── Models/
│   └── StudyRecord.cs          ← データモデル
├── Services/
│   └── StudyDataService.cs     ← インメモリデータ管理
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor    ← 全体レイアウト
│   │   └── NavMenu.razor       ← サイドバー
│   └── Pages/
│       ├── Home.razor          ← ダッシュボード（グラフ）
│       └── Record.razor        ← 学習記録入力
└── wwwroot/
    └── app.css                 ← スタイル
```

## 今後の拡張予定（DB習得後）

- SQLite + EF Core によるデータ永続化
- 連続学習ストリーク表示
- 期間フィルター（今週 / 今月 / 全期間）
- 点数推移グラフ（教科ごと）
"# study-tracker" 
