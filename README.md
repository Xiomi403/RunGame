# 2DTemplate
Unity 2D Project Template
## このテンプレートから新しいプロジェクトを作るとき

GitHub で **Use this template → Create a new repository** から新しいリポジトリを作り、clone したあとに以下を付け替えてください。
clone 先のフォルダ名が、Unity Hub に表示されるプロジェクト名になります。

### 付け替えチェックリスト

- [ ] **Product Name / Company Name**
      Project Settings → Player
- [ ] **Package Name（Bundle Identifier）**
      Player → Other Settings → Identification（上書き設定にしている場合のみ）
- [ ] **Unity Cloud 連携の解除**
      Project Settings → Services（テンプレートで連携していた場合のみ）
- [ ] **Unity のバージョン**
      授業などで指定があれば、そのバージョンで開き直してからコミットする
- [ ] **この README の書き換え**
      下の「プロジェクト情報」を新しいプロジェクトの内容に更新する
- [ ] **（任意）productGUID の書き換え**
      `ProjectSettings/ProjectSettings.asset` の `productGUID` を別の値にする（クラウドサービスを使わなければ不要）
- [ ] **付け替えをコミットして push し、メンバーを招待する**
      Settings → Collaborators → Add people

> テンプレートのフォルダを直接コピーして使い回す場合は、`.git` と `Library` を除いてから新しくリポジトリを作ってください。

## プロジェクト情報

| 項目             | 内容                  |
| -------------- | ------------------- |
| プロジェクト名        | （ここに記入）             |
| Unity のバージョン   | （例：6000.0.xxf1）     |
| Git 管理外の素材の配布先 | （Google Drive のリンク） |
| メンバー           | （名前）                |