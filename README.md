# CaseCrackerReplaceFontsPlugin

**CaseCracker** シリーズのゲーム内フォントを、Windowsにインストールされているフォントに置き換えるBepInExプラグインです。

## 概要

**CaseCracker** シリーズは日本語に対応していますが、ゲーム内の一部のテキスト表示には中国語フォントが使用されています。

そのため、日本語の漢字が中国語向けの字形で表示されることがあり、日本語として読みづらい場合があります。

このプラグインは、ゲーム内で使用されている中国語フォントをWindowsにインストールされている日本語フォントに置き換えることで、日本語の表示を読みやすくすることを目的としています。

## 特徴

- ゲーム内のフォントを任意のフォントに置換
- Windowsにインストール済みのフォントを使用
- 複数のフォント置換設定に対応
- 設定ファイルから置換元・置換先を変更可能
- 外部フォントファイルやフォントのインストールは不要

## 使用可能なタイトル

- [CaseCracker](https://store.steampowered.com/app/1723260/)
- [CaseCracker 2](https://store.steampowered.com/app/2294450/)
- [CaseCracker 3](https://store.steampowered.com/app/3296830/)

## 必要なもの

- [BepInEx 5](https://github.com/BepInEx/BepInEx)

## インストール

1. BepInEx 5をCaseCrackerのゲームフォルダにインストールします。
2. `CaseCrackerReplaceFontsPlugin.dll` を以下のフォルダに配置します。

```text
CaseCracker/
└── BepInEx/
    └── plugins/
        └── CaseCrackerReplaceFontsPlugin/
            └── CaseCrackerReplaceFontsPlugin.dll
```

3. ゲームを起動すると、設定ファイルが自動生成されます。

## 設定

設定ファイル：

```text
BepInEx/config/CaseCrackerReplaceFontsPlugin.cfg
```

初期設定：

```ini
[Font Replacements]

# フォント監視間隔（秒）
MonitorInterval = 0.1

# 通常のUI文字
NotoSansHans-Medium = Yu Gothic Bold

# 見出しなど
SourceHanSerifCN-Heavy = Yu Gothic Bold

# ロゴなど
SourceHanSerifCN-SemiBold = Yu Gothic Bold

# テキストボックスなど
LegacyRuntime = Yu Gothic Bold
```

### フォントの置換方法

`置換元フォント名 = 置換先フォント名` の形式で1行ずつ記述します。

例えば、次のように設定できます。

```ini
[Font Replacements]

# フォント監視間隔（秒）
MonitorInterval = 0.1

NotoSansHans-Medium = Meiryo Bold
SourceHanSerifCN-Heavy = Meiryo Bold
SourceHanSerifCN-SemiBold = Meiryo Bold
LegacyRuntime = Meiryo Bold
```

- 左側：ゲーム内で使用されているフォント名
- 右側：置換先となるWindows登録済みフォント名
- `MonitorInterval`：フォントの監視間隔を秒単位で指定します。初期値は `0.1` 秒です。
- `#` または `;` で始まる行はコメントとして扱われます。
- 置換設定の数に上限はありません。

設定を変更した場合は、ゲームを再起動してください。

※ 置換先フォントがWindowsにインストールされている必要があります。

## 注意事項

- このプラグインはフォントの置換のみを行います。翻訳内容は変更しません。
- 置換対象はUnityの `UnityEngine.UI.Text` です。
- TextMeshProには対応していません。
- ゲームのアップデートによって動作しなくなる可能性があります。

## 開発環境

- BepInEx 5
- .NET Standard 2.1
- Unity 2022.3.51
