# lilToonExMain (lTEM)

lilToon のカスタムシェーダーです。Main Color 2nd / 3rd と同じ機能を持つ **Main Color 4th 以降**のレイヤーを追加します（初期状態: 4th〜11th の8枠）。

タトゥーやロゴなどのデカールを、メインテクスチャに焼き込まず、それぞれ独自の解像度のまま重ねられます。

## 各枠でできること

Main Color 2nd と同じ設定項目を持ちます。

- 色とテクスチャ（HDRカラー、MSDF）
- デカール（位置・サイズ・回転、ミラー、コピー、アトラスアニメーション）
- UVモード（UV0〜3、MatCap）、表裏カリング
- マスク、合成モード（通常・加算・スクリーン・乗算）、ライティングの影響度
- 距離フェード

対応していないもの: Dissolve、AudioLink連動、アルファモード

## 導入（ALCOM / VCC）

1. ALCOM の「Packages」→「Add Repository」で次のURLを追加します。
   `https://monakalabo.github.io/lilToonExMain/index.json`
2. プロジェクトの管理画面で「lilToonExMain」を追加します（lilToon 2.4.0 以上が必要です）。

## 使い方

1. lilToon のマテリアルを選択し、右クリック →「lilToonExMain」→「Convert material to lilToonExMain」を実行します。
   （またはシェーダーを `lilToonExMain/lilToon` に変更します。lilToon の設定はそのまま引き継がれます。）
2. Inspector の一番下に「Main Color 4th - 11th (lilToonExMain)」が表示されます。

## 枠数を変える

`Tools > MonakaLabo > lilToonExMain Layer Generator` で枠数（1〜32）を変えて「Generate」を押します。

- そのプロジェクト内のパッケージファイルを書き換えます。パッケージを更新・再インストールすると、配布時の枠数に戻ります。
- 1枠ごとにテクスチャ2枚分（テクスチャとマスク）の読み込みが増えます。使っていない枠は処理を飛ばします。

## 注意

- Android（Quest）ではカスタムシェーダーを使えません。Quest 版で必要なデカールは TexTransTool などでテクスチャに焼き込んでください。
- 4th 以降は Main 3rd の後に重ねられます。
- 各枠はチェックボックスのON/OFFに連動するキーワード（`LTE_LAYER_4TH` など）で、ONの枠だけがシェーダーに含まれます。そのため、**アニメーションで枠をOFF→ONに切り替えることはできません**。表示を切り替えたいときは、枠をONにしたうえで色のアルファ（`_Color4th` の a）をアニメーションさせてください。
- シェーダーが使えるテクスチャは最大64枚で、lilToon本体もかなりの数を使います。1枠につき2枚（テクスチャとマスク）を使うため、同時にONにする枠が多すぎると描画されなくなることがあります（lilToonの全機能が有効な状態で目安6枠）。lilToonはマテリアルで使っていない機能を自動で外すので、通常はもっと余裕があります。

## 開発者向け

- `Packages/com.monakalabo.liltoon-exmain/` がパッケージ本体です。
- 枠の定義は `Editor/Templates/*.txt` にあり、`Tools~/generate_layers.py [枠数]` または Unity の Layer Generator で `Shaders/lte_generated.hlsl` と `Shaders/lilCustomShaderProperties.lilblock` を生成します。
- `v*` タグを push すると GitHub Actions がリリースを作り、VPM リスティング（GitHub Pages）を更新します。

## ライセンス

MIT。lilToon（© lilxyzw, MIT）のカスタムシェーダーテンプレートを元にしています。
