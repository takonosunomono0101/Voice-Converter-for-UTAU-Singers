# GitHub でのリリース

アプリは起動時に GitHub の最新安定版を確認します。新しいバージョンがあれば、ダウンロードと更新を行うか確認します。更新 ZIP は GitHub が示す SHA-256 と照合してから適用します。

## 最初のリリース

現在のプロジェクトバージョンは `1.0.0` です。アップデーターの変更を GitHub に反映したあと、タグ `v1.0.0` を作成して push します。

```powershell
git tag v1.0.0
git push origin v1.0.0
```

`Build and publish Windows release` ワークフローが Windows x64 用の自己完結型パッケージを作り、`VoiceConverter-win-x64.zip` を添付した GitHub Release を作成します。

## 次回以降の更新

次のリリースでは、プロジェクトファイルの `<Version>` を更新して変更を commit し、対応する `vMAJOR.MINOR.PATCH` タグを push します。たとえばバージョンを `1.0.1` にしたら、タグ `v1.0.1` を push します。GitHub Actions がそのソースからビルドし、更新パッケージを自動公開します。

アップデーターは新しいアプリファイルを既存のフォルダーへコピーします。更新 ZIP に含まれないファイルは削除しないため、実行時に作られる `config.json` と `Presets` フォルダーはそのまま残ります。
