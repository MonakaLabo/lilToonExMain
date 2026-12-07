# lilToonExMain

lilToonのカスタムシェーダーです。MainColor 2nd/3rdと同等の機能を持つMainColor 4th以降のMainColorを追加します。初期状態では4th～11thの8つを追加します。[後述する方法](#枠数の変更)で枠数を変更することができます(青天井とまでは行きませんが……)。

デフォルトのMainColorと同じように扱えるので、animationで色のアルファを変更したり(=表示非表示を切り替えることができたり)できます(ただし、[注意](#注意)にあるとおり、チェックボックスのON/OFFをanimationで切り替えることはできません)。

コードの作成にはAIを利用しています。ご了承の上、ご利用ください。

## 動作条件

- lilToon 2.4.0以上
- Unity 2022.3(VRChat SDKの推奨バージョン)
- PC(Windows)向けアバター

## 導入方法

VCC/ALCOMを利用する一般的・推奨の方法です。

1. [このページ](https://monakalabo.github.io/lilToonExMain/)の「VCC/ALCOMに追加」をクリックして、各コンパニオンソフトにリポジトリを追加してください。

   もしくは、各コンパニオンソフトの**Packages/Add Repository**で、次のURLを追加します：

   `https://monakalabo.github.io/lilToonExMain/index.json`

2. Projectsの該当Projectの**Manage Project**若しくは**管理**から、**lilToonExMain**を追加してください。

## 使い方

1. Unityの**Project**で変更したいMaterialを選択し、**右クリック/MonakaLabo/Convert material to lilToonExMain**を実行してください。

2. MaterialのInspectorの**カスタムプロパティ**に**Main Color 4th - 11th**が追加されています。

## 枠数の変更

Unityのツールバーの**Tools/MonakaLabo/lilToonExMain Layer Generator**から枠数が変更できます(1～32)。変更し、**Generate**を実行してください。

パッケージを更新・再インストールすると、配布時の枠数(8枠)に戻ります。

後述する注意にも目を通してください。

> [!IMPORTANT]
> ONにした枠1つにつき、2枚のテクスチャ(テクスチャとマスク)の読み込みが増加します(OFFの枠は読み込みをスキップします)。

## 注意

- lilToon同様、Android(Quest単機)には非対応です。
- 4th以降の重ね順はlilToon本体の3rdの後から重なります(=数字が後の方が上に表示されます)。
- シェーダー1つが扱えるテクスチャ枚数には上限(64枚)があることに留意してください。本体側でノーマル、マスク、マットキャップ、……などを適用している場合、同時にONにできる枠数は8枠よりも少なくなることがあります。
- 表示/非表示を切り替えるときは、枠を**ONにした上で**色のAlpha(`_Color4th`の**a**など)をanimationで操作してください(lilToon本体**とは違い**、枠自体のチェックボックスでは操作できません)。
- 本シェーダーを利用して発生したいかなる損害において、作者は責任を負いません。自己責任の下でご利用ください。

## ライセンス

lilToon(© lilxyzw, MIT)のカスタムシェーダーテンプレートを元に作成しました。ライセンスはMITです。
