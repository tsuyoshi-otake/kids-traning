# 社会の歴史と暮らしの図解

時代や地域によって、建物や服装、道具にはさまざまな組み合わせがあります。図はそのうちの一例です。ある時代に初めて登場したものを当てる図ではありません。例えば東京の路面電車は明治から走っていて、大正の通学風景にも登場します。

## 問題を選ぶ基準

- 時代の順序がすでに書かれていれば、出題時から絵で比べられます。小6の年表では江戸の店、明治のれんが街、大正の路面電車、昭和の団地を並べます。答え合わせで「明治のすぐあと」に当たる大正にチェックを付けます。
- 順序を自分で思い出す問題や、絵が答えになる問題では、その部分を答え合わせまで伏せます。室町の書院造と今の和室は、回答後に並べて畳や障子を確かめます。
- 昔の町から今の町への変化には、井戸と蛇口、畑と学校のように同じ観点の場面を使います。具体的な年代を示さない問題に時代名を補いません。
- 戦争や政治制度など、日常の風景では設問の手がかりを表せない場合には、場面を一律に付けません。

## 参考にした資料

図は教材用に描いたSVGです。資料の画像は同梱していません。

| 観点 | 確認資料 |
|---|---|
| 縄文の住居、弥生の稲作と倉 | [三内丸山遺跡](https://sannaimaruyama.pref.aomori.jp/sanmaru_search/detail/?c=13287)・[吉野ヶ里歴史公園の農具](https://www.yoshinogari.jp/introduction/qa/)・[倉と市](https://www.yoshinogari.jp/introduction/restore/kuratoichi/) |
| 奈良の都、平安の衣、室町から続く和室 | [平城宮跡歴史公園](https://www.heijo-park.jp/event/2026tenpyoizanai/)・[風俗博物館](https://www.iz2.or.jp/fukushoku/f_disp.php?page_no=0000029)・[京都市の東求堂の解説](https://wakutobi.city.kyoto.lg.jp/kentei/answer/hatten24/a09_6.html) |
| 江戸の町人と明治の街並み、交通、製糸業 | [東京都教育委員会の江戸の教材](https://www.kyoiku.metro.tokyo.lg.jp/documents/d/kyoiku/edotextbook#page=26)・[アジア歴史資料センター](https://www.jacar.go.jp/exhibition/seikatsu-bunka/p01.html)・[国立公文書館の鉄道開通資料](https://www.archives.go.jp/ayumi/kobetsu/m05_1872_03.html)・[富岡製糸場](https://www.tomioka-silk.jp/_tomioka-silk-mill/guide/building.html) |
| 大正の女学生と東京の路面電車 | [文化学園服飾博物館の袴](https://jmapps.ne.jp/bunkaac/det.html?data_id=4484)・[東京都交通局](https://www.kotsu.metro.tokyo.jp/about/service/jigyo.html) |
| 昭和の団地や家電 | [UR都市機構](https://www.ur-net.go.jp/aboutus/publication/web-urpress38/special1_1.html)・[昭和館のテレビ](https://search.showakan.go.jp/search/actualmaterial/detail.php?id=10085964)・[金沢くらしの博物館の洗濯道具](https://kanazawa-museum.jp/minzoku/teachers/data_detail01.html) |

## 追加と検査

[HistoryCatalogScript.cs](../src/KidsTraining.App/Application/Learning/Markup/HistoryCatalogScript.cs) で実際の問題文に出題用と解説用の場面を割り当てます。順にたどるときは `timeline`、単独の場面や並列の比較には `add` を使います。空の出題リストは解説だけに絵を出す指定です。図解用の状態は学習履歴には保存しません。

[HistorySceneScript.cs](../src/KidsTraining.App/Application/Learning/Markup/HistorySceneScript.cs) が背景、道具、人物を重ね、見出しと読み上げ用の説明を組み立てます。[HistorySceneAudit.mjs](../tests/KidsTraining.ArchitectureTests/HistorySceneAudit.mjs) は通常版と練習専用版の出題検査から呼ばれます。問題文を変更したときは、使われなくなった場面と、出題中の図や代替テキストから正解がわからないかを確認してください。
