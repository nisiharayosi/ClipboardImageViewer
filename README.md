# Clipboard Image Viewer

クリップボードにコピーされた画像を自動的に取得して表示する、Windows向け画像ビューアです。

Visual Studio CodeとC# Dev Kit拡張機能を利用した C# / .NET 10 / Windows Formsで開発しています。

＊アプリはAI開発されたものであり、README.mdも仕様・要件からAIにより書き起こされています。

## 主な機能

- **クリップボード監視**
  - クリップボードに画像がコピーされると自動的に表示
  - Windowsのクリップボード更新通知を利用
- **ズーム**
  - マウスホイールによる拡大・縮小
  - マウスカーソル位置を基準にズーム
- **パン**
  - マウスの左ドラッグで画像を移動
- **原寸表示**
  - ダブルクリックで100%表示
- **自動フィット**
  - ウィンドウサイズに合わせて画像を表示
  - ウィンドウのリサイズにも対応
- **フルスクリーン**
  - F11キーで全画面表示
  - ESCキーで通常表示に復帰
- **最前面表示**
  - 他のウィンドウより手前に表示
- **画像保存**
  - PNG
  - JPEG
  - BMP

## 動作環境

| 項目 | 要件 |
|---|---|
| OS | Windows 10 / Windows 11 |
| Framework | .NET 10 |
| UI | Windows Forms |
| Language | C# |
| IDE | Visual Studio 2026 推奨 |

## 必要環境

- .NET 10 SDK
- Windows対応のVisual Studio、または.NET CLI

## インストール・ビルド

リポジトリをクローンします。

```bash
git clone https://github.com/nisiharayosi/ClipboardImageViewer.git
cd ClipboardImageViewer
```

.NETの依存関係を復元します。

```bash
dotnet restore
```

＊ここで「error NU1100」が出力される場合は内部パッケージに必要なNuGetソースが不足しているため以下を実行して追加、確認してください。

```bash
dotnet nuget add source https://api.nuget.org/v3/index.json -n nuget.org
dotnet nuget list source
```

Releaseビルドを実行します。

```bash
dotnet build -c Release
```

### ＊Self-contained / Single-fileでReleaseビルドを実行する場合は以下の手順

Windows x64向けのSelf-contained / Single-fileでReleaseビルドを実行する。

```bash
dotnet publish -c Release -r win-x64 --self-contained true
```

## 実行方法

```bash
dotnet run
```

ビルド後の実行ファイル：

```text
bin/Release/net10.0-windows/ClipboardImageViewer.exe
```

### ＊Self-contained / Single-fileでReleaseビルドした場合のディレクトリは以下になります

Self-contained / Single-fileビルド後の実行ファイル：

```text
bin/Release/net10.0-windows/win-x64/publish/
```

## 操作方法

### マウス操作

| 操作 | 動作 |
|---|---|
| マウスホイール | 拡大・縮小 |
| 左クリック＋ドラッグ | 画像移動 |
| ダブルクリック | 原寸表示 |

### キーボード操作

| キー | 動作 |
|---|---|
| F11 | フルスクリーン切り替え |
| ESC | フルスクリーン解除 |

### ツールバー

| ボタン | 動作 |
|---|---|
| 更新 | クリップボード画像を再取得 |
| フィット | ウィンドウ内に画像全体を表示 |
| 原寸表示 | 画像を100%表示 |
| 画像保存 | PNG / JPEG / BMP形式で保存 |
| クリア | 表示画像を消去 |
| 全画面 | フルスクリーン切り替え |

## プロジェクト構成

```text
ClipboardImageViewer/
│
├── ClipboardImageViewer.csproj
├── Program.cs
├── README.md
├── .gitignore
└── bin
    └── ClipboardImageViewer.exe
```

## 使用技術

- C#
- .NET 10
- Windows Forms
- System.Drawing
- Windows Clipboard API
- Windows Clipboard Format Listener

外部NuGetパッケージは使用していません。

## 画像保存について

| 形式 | 保存仕様 |
|---|---|
| PNG | 透過情報を保持 |
| JPEG | 透過部分を白色に変換 |
| BMP | BMP形式で保存 |

## 注意事項

- Windows専用アプリケーションです。
- クリップボードの画像形式に対応しています。
- クリップボード監視にはWindowsのAPIを使用します。
- クリップボードへのアクセスはWindowsのセキュリティや他アプリケーションの状態に影響される場合があります。

## Author

Clipboard Image Viewer Project

## Contributions

IssueやPull Requestによる改善提案を歓迎します。
