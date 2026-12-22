namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildPickKokugoScript()
    {
        return """
pickKokugo(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'kokugo');const L=this.kanjiCurriculumEntries().concat([
  {g:1,k:'字',r:'じ',pre:'ひらがなの ',post:' を 書く',mean:'ことばを 書きあらわす しるし'},
  {g:1,k:'山',r:'やま',pre:'',post:' に のぼる',mean:'たかい ところ'},{g:1,k:'川',r:'かわ',pre:'',post:' で あそぶ',mean:'みずが ながれる ところ'},{g:1,k:'花',r:'はな',pre:'あかい ',post:' が さく',mean:'くさきに さく もの'},{g:1,k:'空',r:'そら',pre:'あおい ',post:' を みる',mean:'あたまの うえ'},{g:1,k:'学校',r:'がっこう',pre:'まいにち ',post:' へ いく',mean:'べんきょうする ところ'},{g:1,k:'先生',r:'せんせい',pre:'やさしい ',post:'',mean:'おしえて くれる ひと'},{g:1,k:'雨',r:'あめ',pre:'',post:' が ふる',mean:'そらから おちる みず'},{g:1,k:'水',r:'みず',pre:'',post:' を のむ',mean:'のむ もの'},{g:1,k:'木',r:'き',pre:'大きな ',post:'',mean:'えだや はが ある'},{g:1,k:'犬',r:'いぬ',pre:'',post:' と あるく',mean:'どうぶつ'},{g:1,k:'耳',r:'みみ',pre:'',post:' で きく',mean:'おとを きく ところ'},{g:1,k:'手',r:'て',pre:'',post:' を あげる',mean:'ものを もつ ところ'},{g:1,k:'足',r:'あし',pre:'',post:' で はしる',mean:'あるく ところ'},{g:1,k:'町',r:'まち',pre:'',post:' を あるく',mean:'いえや みせが ある'},{g:1,k:'森',r:'もり',pre:'',post:' に 木が ある',mean:'木が たくさん ある'},{g:1,k:'名まえ',r:'なまえ',pre:'',post:' を 書く',mean:'よびかた'},{g:1,k:'石',r:'いし',pre:'',post:' を ひろう',mean:'かたい つぶ'},{g:1,k:'貝',r:'かい',pre:'うみで ',post:' を ひろう',mean:'うみに いる いきものの から'},{g:1,k:'虫',r:'むし',pre:'',post:' を つかまえる',mean:'ちいさな いきもの'},{g:1,k:'竹',r:'たけ',pre:'',post:' が のびる',mean:'ふしの ある くさき'},{g:1,k:'糸',r:'いと',pre:'',post:' を むすぶ',mean:'ほそながい もの'},{g:1,k:'車',r:'くるま',pre:'',post:' に のる',mean:'タイヤで はしる もの'},{g:1,k:'音',r:'おと',pre:'',post:' が きこえる',mean:'みみに きこえる もの'},{g:1,k:'草',r:'くさ',pre:'',post:' が はえる',mean:'みどりの しょくぶつ'},{g:1,k:'目',r:'め',pre:'',post:' で みる',mean:'ものを みる ところ'},{g:1,k:'口',r:'くち',pre:'',post:' を あける',mean:'たべる ところ'},{g:1,k:'月',r:'つき',pre:'よるの ',post:' が きれい',mean:'よぞらに ひかる もの'},{g:1,k:'立つ',r:'たつ',pre:'せきを ',post:'',mean:'あしで まっすぐに なる'},{g:1,k:'見る',r:'みる',pre:'そとを ',post:'',mean:'目で たしかめる'},{g:1,k:'白い',r:'しろい',pre:'',post:' くも',mean:'ゆきの いろ'},{g:1,k:'大きい',r:'おおきい',pre:'',post:' こえ',mean:'ちいさくない'},
  {g:1,k:'一つ',r:'ひとつ',pre:'',post:' えらぶ',mean:'かずの 1'},{g:1,k:'右',r:'みぎ',pre:'',post:' を むく',mean:'ひだりの はんたい'},{g:1,k:'円',r:'えん',pre:'百 ',post:' を はらう',mean:'おかねの たんい'},{g:1,k:'王さま',r:'おうさま',pre:'',post:' の おしろ',mean:'くにを おさめる ひと'},{g:1,k:'下',r:'した',pre:'つくえの ',post:'',mean:'うえの はんたい'},{g:1,k:'火',r:'ひ',pre:'',post:' を けす',mean:'あつく もえる もの'},{g:1,k:'気もち',r:'きもち',pre:'うれしい ',post:'',mean:'こころの ようす'},{g:1,k:'九つ',r:'ここのつ',pre:'',post:' ある',mean:'かずの 9'},{g:1,k:'休む',r:'やすむ',pre:'からだを ',post:'',mean:'ひとやすみ する'},{g:1,k:'玉',r:'たま',pre:'あかい ',post:'',mean:'まるい もの'},{g:1,k:'金',r:'かね',pre:'',post:' を つかう',mean:'おかね'},{g:1,k:'五つ',r:'いつつ',pre:'',post:' ならべる',mean:'かずの 5'},{g:1,k:'校もん',r:'こうもん',pre:'',post:' を はいる',mean:'学校の いりぐち'},{g:1,k:'左',r:'ひだり',pre:'',post:' を むく',mean:'みぎの はんたい'},{g:1,k:'三つ',r:'みっつ',pre:'',post:' ある',mean:'かずの 3'},{g:1,k:'子ども',r:'こども',pre:'',post:' が あそぶ',mean:'おとなに なる まえの ひと'},{g:1,k:'四つ',r:'よっつ',pre:'',post:' ならべる',mean:'かずの 4'},{g:1,k:'七つ',r:'ななつ',pre:'',post:' かぞえる',mean:'かずの 7'},{g:1,k:'十',r:'じゅう',pre:'',post:' まで かぞえる',mean:'かずの 10'},{g:1,k:'出る',r:'でる',pre:'そとへ ',post:'',mean:'中から そとへ いく'},{g:1,k:'女の子',r:'おんなのこ',pre:'',post:' が わらう',mean:'おんなの こども'},{g:1,k:'小さい',r:'ちいさい',pre:'',post:' いし',mean:'おおきくない'},{g:1,k:'上',r:'うえ',pre:'たなの ',post:'',mean:'したの はんたい'},{g:1,k:'人',r:'ひと',pre:'たくさんの ',post:' が いる',mean:'にんげん'},{g:1,k:'正しい',r:'ただしい',pre:'',post:' こたえ',mean:'まちがって いない'},{g:1,k:'生きる',r:'いきる',pre:'げんきに ',post:'',mean:'いのちが ある'},{g:1,k:'青い',r:'あおい',pre:'',post:' そら',mean:'そらの いろ'},{g:1,k:'夕がた',r:'ゆうがた',pre:'',post:' に かえる',mean:'ひが しずむ ころ'},{g:1,k:'赤い',r:'あかい',pre:'',post:' りんご',mean:'いろの なまえ'},{g:1,k:'千',r:'せん',pre:'',post:' までの 数',mean:'百が 10こ'},{g:1,k:'先',r:'さき',pre:'みちの ',post:'',mean:'すすむ ほう'},{g:1,k:'早い',r:'はやい',pre:'',post:' じかん',mean:'おそくない'},{g:1,k:'村',r:'むら',pre:'小さな ',post:'',mean:'いえが あつまる ところ'},{g:1,k:'男の子',r:'おとこのこ',pre:'',post:' が はしる',mean:'おとこの こども'},{g:1,k:'中',r:'なか',pre:'はこの ',post:'',mean:'そとの はんたい'},{g:1,k:'天気',r:'てんき',pre:'きょうの ',post:'',mean:'はれや あめの ようす'},{g:1,k:'田んぼ',r:'たんぼ',pre:'',post:' に いねが ある',mean:'こめを そだてる ところ'},{g:1,k:'土',r:'つち',pre:'',post:' を ほる',mean:'じめんの もの'},{g:1,k:'二つ',r:'ふたつ',pre:'',post:' もらう',mean:'かずの 2'},{g:1,k:'日',r:'ひ',pre:'あかるい ',post:'',mean:'たいよう'},{g:1,k:'入る',r:'はいる',pre:'へやに ',post:'',mean:'そとから 中へ いく'},{g:1,k:'一年',r:'いちねん',pre:'',post:' が たつ',mean:'十二か月'},{g:1,k:'八つ',r:'やっつ',pre:'',post:' ならべる',mean:'かずの 8'},{g:1,k:'百',r:'ひゃく',pre:'',post:' まで かぞえる',mean:'十が 10こ'},{g:1,k:'文',r:'ぶん',pre:'みじかい ',post:' を よむ',mean:'ことばを つないだ もの'},{g:1,k:'本',r:'ほん',pre:'',post:' を よむ',mean:'おはなしが 書かれた もの'},{g:1,k:'力',r:'ちから',pre:'',post:' を だす',mean:'ものを うごかす はたらき'},{g:1,k:'林',r:'はやし',pre:'',post:' を あるく',mean:'木が あつまる ところ'},{g:1,k:'六つ',r:'むっつ',pre:'',post:' かぞえる',mean:'かずの 6'},
  {g:2,k:'春',r:'はる',pre:'',post:' に 花が さく',mean:'あたたかい きせつ'},{g:2,k:'夏',r:'なつ',pre:'',post:' は あつい',mean:'あつい きせつ'},{g:2,k:'秋',r:'あき',pre:'',post:' に 木のはが かわる',mean:'すずしい きせつ'},{g:2,k:'冬',r:'ふゆ',pre:'',post:' は さむい',mean:'さむい きせつ'},{g:2,k:'朝',r:'あさ',pre:'',post:' に おきる',mean:'一日の はじまり'},{g:2,k:'昼',r:'ひる',pre:'',post:' に ごはんを 食べる',mean:'日中'},{g:2,k:'夜',r:'よる',pre:'',post:' に ねる',mean:'くらい じかん'},{g:2,k:'魚',r:'さかな',pre:'',post:' が およぐ',mean:'みずの 中の いきもの'},{g:2,k:'鳥',r:'とり',pre:'',post:' が とぶ',mean:'はねの ある いきもの'},{g:2,k:'馬',r:'うま',pre:'',post:' が はしる',mean:'どうぶつ'},{g:2,k:'歩く',r:'あるく',pre:'みちを ',post:'',mean:'足で すすむ'},{g:2,k:'走る',r:'はしる',pre:'校ていを ',post:'',mean:'はやく すすむ'},{g:2,k:'近い',r:'ちかい',pre:'家が ',post:'',mean:'きょりが みじかい'},{g:2,k:'遠い',r:'とおい',pre:'駅が ',post:'',mean:'きょりが ながい'},{g:2,k:'高い',r:'たかい',pre:'',post:' 山',mean:'上まで 大きい'},{g:2,k:'新しい',r:'あたらしい',pre:'',post:' 本',mean:'できた ばかり'},{g:2,k:'読む',r:'よむ',pre:'本を ',post:'',mean:'文字を こえに する'},{g:2,k:'書く',r:'かく',pre:'字を ',post:'',mean:'文字を しるす'},{g:2,k:'聞く',r:'きく',pre:'話を ',post:'',mean:'耳で うける'},{g:2,k:'考える',r:'かんがえる',pre:'こたえを ',post:'',mean:'あたまで くらべる'},{g:2,k:'雲',r:'くも',pre:'白い ',post:' が うかぶ',mean:'空に うかぶ もの'},{g:2,k:'風',r:'かぜ',pre:'つよい ',post:' が ふく',mean:'空気の ながれ'},{g:2,k:'星',r:'ほし',pre:'よぞらの ',post:'',mean:'夜に ひかる もの'},{g:2,k:'海',r:'うみ',pre:'',post:' で およぐ',mean:'ひろい しおみず'},{g:2,k:'岩',r:'いわ',pre:'大きな ',post:'',mean:'とても 大きな 石'},{g:2,k:'弟',r:'おとうと',pre:'',post:' と あそぶ',mean:'年下の 男の きょうだい'},{g:2,k:'妹',r:'いもうと',pre:'',post:' と うたう',mean:'年下の 女の きょうだい'},{g:2,k:'兄',r:'あに',pre:'',post:' に ならう',mean:'年上の 男の きょうだい'},{g:2,k:'姉',r:'あね',pre:'',post:' と 出かける',mean:'年上の 女の きょうだい'},{g:2,k:'声',r:'こえ',pre:'大きな ',post:' で うたう',mean:'口から 出る 音'},{g:2,k:'顔',r:'かお',pre:'',post:' を あらう',mean:'目や 口が ある ところ'},{g:2,k:'体',r:'からだ',pre:'',post:' を うごかす',mean:'あたまから 足まで ぜんぶ'},{g:2,k:'教える',r:'おしえる',pre:'かん字を ',post:'',mean:'わかるように つたえる'},{g:2,k:'帰る',r:'かえる',pre:'家に ',post:'',mean:'もとの ばしょに もどる'},{g:2,k:'作る',r:'つくる',pre:'おかしを ',post:'',mean:'ざいりょうから こしらえる'},{g:2,k:'楽しい',r:'たのしい',pre:'',post:' 時間',mean:'うれしい きもち'},{g:2,k:'明るい',r:'あかるい',pre:'',post:' へや',mean:'ひかりが ある'},{g:2,k:'強い',r:'つよい',pre:'',post:' ちから',mean:'よわくない'},
  {g:2,k:'引く',r:'ひく',pre:'つなを ',post:'',mean:'手まえに よせる'},{g:2,k:'羽',r:'はね',pre:'鳥の ',post:'',mean:'空を とぶ ための もの'},{g:2,k:'公園',r:'こうえん',pre:'',post:' で あそぶ',mean:'みんなが あそべる ところ'},{g:2,k:'何',r:'なに',pre:'',post:' を する',mean:'ものごとを たずねる ことば'},{g:2,k:'科学',r:'かがく',pre:'',post:' を 学ぶ',mean:'しぜんを しらべる 学もん'},{g:2,k:'家',r:'いえ',pre:'',post:' に 帰る',mean:'くらす ところ'},{g:2,k:'歌',r:'うた',pre:'',post:' を うたう',mean:'こえに ふしを つけた もの'},{g:2,k:'絵',r:'え',pre:'',post:' を かく',mean:'色や 線で あらわした もの'},{g:2,k:'外',r:'そと',pre:'',post:' で あそぶ',mean:'中の はんたい'},{g:2,k:'角',r:'かど',pre:'四つの ',post:'',mean:'二つの へんが まじわる ところ'},{g:2,k:'時間',r:'じかん',pre:'',post:' を はかる',mean:'ときの ながさ'},{g:2,k:'丸い',r:'まるい',pre:'',post:' ボール',mean:'かどが ない かたち'},{g:2,k:'記す',r:'しるす',pre:'ノートに ',post:'',mean:'書いて のこす'},{g:2,k:'牛',r:'うし',pre:'',post:' が 草を 食べる',mean:'大きな どうぶつ'},{g:2,k:'東京',r:'とうきょう',pre:'',post:' へ 行く',mean:'日本の みやこ'},{g:2,k:'形',r:'かたち',pre:'',post:' を くらべる',mean:'ものの すがた'},{g:2,k:'計る',r:'はかる',pre:'ながさを ',post:'',mean:'数や 大きさを しらべる'},{g:2,k:'元気',r:'げんき',pre:'',post:' に あそぶ',mean:'からだの ちょうしが よい'},{g:2,k:'言う',r:'いう',pre:'こたえを ',post:'',mean:'ことばで つたえる'},{g:2,k:'原っぱ',r:'はらっぱ',pre:'',post:' を はしる',mean:'草の はえた ひろい ところ'},{g:2,k:'戸',r:'と',pre:'',post:' を あける',mean:'いりぐちの しきり'},{g:2,k:'古い',r:'ふるい',pre:'',post:' 本',mean:'あたらしくない'},{g:2,k:'午後',r:'ごご',pre:'',post:' に あそぶ',mean:'正午より あとの 時間'},{g:2,k:'国語',r:'こくご',pre:'',post:' を 学ぶ',mean:'日本語を 学ぶ 教科'},{g:2,k:'工場',r:'こうじょう',pre:'',post:' で 作る',mean:'ものを 作る ところ'},{g:2,k:'広い',r:'ひろい',pre:'',post:' 校てい',mean:'せまくない'},{g:2,k:'交わる',r:'まじわる',pre:'線が ',post:'',mean:'二つが 出会う'},{g:2,k:'光',r:'ひかり',pre:'太陽の ',post:'',mean:'ものを 明るく する'},{g:2,k:'黄色',r:'きいろ',pre:'',post:' の 花',mean:'色の なまえ'},{g:2,k:'合わせる',r:'あわせる',pre:'力を ',post:'',mean:'いっしょに する'},{g:2,k:'谷',r:'たに',pre:'山の ',post:'',mean:'山と 山の あいだ'},{g:2,k:'国',r:'くに',pre:'日本の ',post:'',mean:'人びとが くらす まとまり'},{g:2,k:'黒い',r:'くろい',pre:'',post:' くつ',mean:'色の なまえ'},{g:2,k:'今',r:'いま',pre:'',post:' は 朝',mean:'この とき'},{g:2,k:'細い',r:'ほそい',pre:'',post:' いと',mean:'太くない'},{g:2,k:'算数',r:'さんすう',pre:'',post:' の もんだい',mean:'数や かたちを 学ぶ 教科'},{g:2,k:'止まる',r:'とまる',pre:'車が ',post:'',mean:'うごかなく なる'},{g:2,k:'市',r:'し',pre:'大きな ',post:'',mean:'まちの まとまり'},{g:2,k:'紙',r:'かみ',pre:'白い ',post:'',mean:'書いたり おったり する もの'},{g:2,k:'寺',r:'てら',pre:'',post:' に おまいりする',mean:'ほとけさまを まつる ところ'},{g:2,k:'自分',r:'じぶん',pre:'',post:' で する',mean:'わたし じしん'},{g:2,k:'曜日',r:'ようび',pre:'きょうの ',post:'',mean:'月曜から 日曜までの 名まえ'},
  {g:3,k:'漢字',r:'かんじ',pre:'',post:' を おぼえる',mean:'日本語の 文字'},{g:3,k:'病院',r:'びょういん',pre:'',post:' へ 行く',mean:'びょうきを みる ところ'},{g:3,k:'薬',r:'くすり',pre:'',post:' を のむ',mean:'からだを よくする もの'},{g:3,k:'医者',r:'いしゃ',pre:'',post:' に みてもらう',mean:'びょうきを みる ひと'},{g:3,k:'神社',r:'じんじゃ',pre:'',post:' へ 行く',mean:'おまいりする ところ'},{g:3,k:'研究',r:'けんきゅう',pre:'虫を ',post:' する',mean:'くわしく しらべる'},{g:3,k:'宿題',r:'しゅくだい',pre:'',post:' を する',mean:'家でする べんきょう'},{g:3,k:'運動',r:'うんどう',pre:'',post:' を する',mean:'からだを うごかす'},{g:3,k:'始める',r:'はじめる',pre:'会を ',post:'',mean:'スタートする'},{g:3,k:'終わる',r:'おわる',pre:'じゅぎょうが ',post:'',mean:'おしまいに なる'},{g:3,k:'急ぐ',r:'いそぐ',pre:'駅へ ',post:'',mean:'はやく する'},{g:3,k:'泳ぐ',r:'およぐ',pre:'プールで ',post:'',mean:'水の 中を すすむ'},{g:3,k:'橋',r:'はし',pre:'',post:' を わたる',mean:'川などを こえる もの'},{g:3,k:'湖',r:'みずうみ',pre:'',post:' を 見る',mean:'大きな 水たまり'},{g:3,k:'祭り',r:'まつり',pre:'',post:' に 行く',mean:'みんなで たのしむ 行事'},{g:3,k:'緑',r:'みどり',pre:'',post:' の 葉',mean:'草や 葉の 色'},{g:3,k:'短い',r:'みじかい',pre:'',post:' えんぴつ',mean:'ながくない'},{g:3,k:'深い',r:'ふかい',pre:'',post:' 池',mean:'そこまで とおい'},{g:3,k:'世界',r:'せかい',pre:'',post:' を 知る',mean:'たくさんの 国や 人'},{g:3,k:'写真',r:'しゃしん',pre:'',post:' を とる',mean:'カメラで うつした もの'},{g:3,k:'図書館',r:'としょかん',pre:'',post:' で 本を かりる',mean:'本が たくさん ある ところ'},{g:3,k:'駅',r:'えき',pre:'',post:' で 電車に のる',mean:'電車が とまる ところ'},{g:3,k:'旅行',r:'りょこう',pre:'家族で ',post:' に 行く',mean:'とおくへ 出かける こと'},{g:3,k:'練習',r:'れんしゅう',pre:'サッカーの ',post:'',mean:'くりかえし ならう こと'},{g:3,k:'勉強',r:'べんきょう',pre:'',post:' を がんばる',mean:'学んで 力を つける こと'},{g:3,k:'動物',r:'どうぶつ',pre:'',post:' の せわを する',mean:'生きて うごく もの'},{g:3,k:'昔',r:'むかし',pre:'',post:' の 話を 聞く',mean:'ずっと まえの こと'},{g:3,k:'荷物',r:'にもつ',pre:'おもい ',post:' を はこぶ',mean:'もちはこぶ もの'},{g:3,k:'港',r:'みなと',pre:'',post:' に ふねが つく',mean:'ふねが とまる ところ'},{g:3,k:'島',r:'しま',pre:'小さな ',post:' に わたる',mean:'海に かこまれた りく'},{g:3,k:'坂',r:'さか',pre:'',post:' を のぼる',mean:'かたむいた みち'},{g:3,k:'柱',r:'はしら',pre:'家の ',post:'',mean:'たてものを ささえる もの'},{g:3,k:'洋服',r:'ようふく',pre:'あたらしい ',post:'',mean:'きる もの'},{g:3,k:'悲しい',r:'かなしい',pre:'',post:' 気もち',mean:'なきたく なる 気もち'},{g:3,k:'重い',r:'おもい',pre:'',post:' かばん',mean:'かるくない'},{g:3,k:'速い',r:'はやい',pre:'',post:' 電車',mean:'スピードが ある'},
  {g:3,k:'安心',r:'あんしん',pre:'',post:' して ねむる',mean:'しんぱいが ない'},{g:3,k:'暗い',r:'くらい',pre:'',post:' へや',mean:'ひかりが すくない'},{g:3,k:'委員',r:'いいん',pre:'図書 ',post:' に なる',mean:'えらばれた かかりの 人'},{g:3,k:'意味',r:'いみ',pre:'ことばの ',post:'',mean:'ことばが あらわす ないよう'},{g:3,k:'育てる',r:'そだてる',pre:'花を ',post:'',mean:'大きく なるように せわを する'},{g:3,k:'飲む',r:'のむ',pre:'水を ',post:'',mean:'口から からだに 入れる'},{g:3,k:'中央',r:'ちゅうおう',pre:'町の ',post:'',mean:'まんなか'},{g:3,k:'横',r:'よこ',pre:'つくえの ',post:'',mean:'左右の ほうこう'},{g:3,k:'屋根',r:'やね',pre:'家の ',post:'',mean:'雨を ふせぐ いちばん 上'},{g:3,k:'温かい',r:'あたたかい',pre:'',post:' スープ',mean:'つめたくない'},{g:3,k:'開く',r:'ひらく',pre:'本を ',post:'',mean:'とじた ものを あける'},{g:3,k:'二階',r:'にかい',pre:'家の ',post:' に あがる',mean:'一階の すぐ 上の ところ'},{g:3,k:'寒い',r:'さむい',pre:'',post:' 朝',mean:'気温が ひくい'},{g:3,k:'感じる',r:'かんじる',pre:'風を ',post:'',mean:'からだや 心で うけとる'},{g:3,k:'岸',r:'きし',pre:'川の ',post:'',mean:'水と 土の さかい'},{g:3,k:'起きる',r:'おきる',pre:'朝 ',post:'',mean:'ねむりから さめる'},{g:3,k:'期間',r:'きかん',pre:'夏休みの ',post:'',mean:'ある ときから ときまで'},{g:3,k:'客',r:'きゃく',pre:'お ',post:' が 来る',mean:'たずねて 来る 人'},{g:3,k:'学級',r:'がっきゅう',pre:'',post:' の 会',mean:'学校の クラス'},{g:3,k:'宮',r:'みや',pre:'大きな ',post:'',mean:'神さまを まつる たてもの'},{g:3,k:'球',r:'きゅう',pre:'まるい ',post:'',mean:'ボールの ような 立体'},{g:3,k:'去る',r:'さる',pre:'その 場を ',post:'',mean:'はなれて 行く'},{g:3,k:'仕事',r:'しごと',pre:'',post:' を する',mean:'はたらく こと'},{g:3,k:'曲',r:'きょく',pre:'音楽の ',post:'',mean:'メロディーの ある 作品'},{g:3,k:'銀色',r:'ぎんいろ',pre:'',post:' の スプーン',mean:'ひかる はいいろ'},{g:3,k:'区切る',r:'くぎる',pre:'文を ',post:'',mean:'まとまりに 分ける'},{g:3,k:'苦しい',r:'くるしい',pre:'いきが ',post:'',mean:'つらい ようす'},{g:3,k:'道具',r:'どうぐ',pre:'そうじの ',post:'',mean:'作業に つかう もの'},{g:3,k:'君',r:'きみ',pre:'',post:' の こたえ',mean:'あいてを よぶ ことば'},{g:3,k:'係',r:'かかり',pre:'生き物 ',post:'',mean:'うけもつ 役目'},{g:3,k:'軽い',r:'かるい',pre:'',post:' はこ',mean:'おもくない'},{g:3,k:'血',r:'ち',pre:'',post:' が 出る',mean:'からだの 中を ながれる あかい もの'},{g:3,k:'決める',r:'きめる',pre:'日にちを ',post:'',mean:'えらんで さだめる'},{g:3,k:'県',r:'けん',pre:'となりの ',post:'',mean:'日本の 地いきの くぎり'},{g:3,k:'車庫',r:'しゃこ',pre:'車を ',post:' に 入れる',mean:'車を おく たてもの'},{g:3,k:'幸せ',r:'しあわせ',pre:'',post:' に くらす',mean:'うれしく みたされた ようす'},{g:3,k:'番号',r:'ばんごう',pre:'',post:' を 書く',mean:'じゅんばんを あらわす 数'},{g:3,k:'根',r:'ね',pre:'木の ',post:'',mean:'土の 中で ささえる ところ'},{g:3,k:'農家',r:'のうか',pre:'',post:' が 野菜を 作る',mean:'作物を そだてる 家'},{g:3,k:'波',r:'なみ',pre:'海の ',post:'',mean:'水面の うねり'},
  {g:4,k:'観察',r:'かんさつ',pre:'虫を ',post:' する',mean:'よく見て調べること'},
  {g:4,k:'協力',r:'きょうりょく',pre:'みんなで ',post:' する',mean:'力を合わせること'},
  {g:4,k:'努力',r:'どりょく',pre:'目標に向かって ',post:' する',mean:'できるようにがんばること'},
  {g:4,k:'記録',r:'きろく',pre:'気温を ',post:' する',mean:'あとで分かるように書いてのこすこと'},
  {g:4,k:'面積',r:'めんせき',pre:'正方形の ',post:' を求める',mean:'面の広さ'},
  {g:4,k:'景色',r:'けしき',pre:'山からの ',post:' を見る',mean:'目の前に広がるながめ'},
  {g:4,k:'食塩',r:'しょくえん',pre:'水に ',post:' をとかす',mean:'料理に使うしお'},
  {g:4,k:'季節',r:'きせつ',pre:'春は花の ',post:' だ',mean:'春・夏・秋・冬のような一年の区切り'},
  {g:5,k:'移動',r:'いどう',pre:'教室から体育館へ ',post:' する',mean:'場所をうつること'},
  {g:5,k:'防災',r:'ぼうさい',pre:'町の ',post:' について学ぶ',mean:'災害によるひがいを防ぐこと'},
  {g:5,k:'準備',r:'じゅんび',pre:'発表の ',post:' をする',mean:'前もって用意すること'},
  {g:5,k:'調査',r:'ちょうさ',pre:'川の水の ',post:' を行う',mean:'くわしく調べること'},
  {g:5,k:'平均',r:'へいきん',pre:'三人の点数の ',post:' を出す',mean:'合計を人数や個数でわった数'},
  {g:5,k:'輸出',r:'ゆしゅつ',pre:'自動車を ',post:' する',mean:'外国に品物を売って送り出すこと'},
  {g:5,k:'貯金',r:'ちょきん',pre:'お年玉を ',post:' する',mean:'お金をためること'},
  {g:5,k:'歴史',r:'れきし',pre:'自分の町の ',post:' を調べる',mean:'昔から今までの移り変わり'},
  {g:6,k:'拡大',r:'かくだい',pre:'地図を ',post:' する',mean:'大きく広げること'},
  {g:6,k:'縮小',r:'しゅくしょう',pre:'写真を半分に ',post:' する',mean:'小さくすること'},
  {g:6,k:'呼吸',r:'こきゅう',pre:'ゆっくりと ',post:' する',mean:'息を吸ったり、はいたりすること'},
  {g:6,k:'宇宙',r:'うちゅう',pre:'ロケットで ',post:' へ行く',mean:'地球や星をふくむ広い空間'},
  {g:6,k:'尊敬',r:'そんけい',pre:'先生を ',post:' している',mean:'すぐれた人をうやまうこと'},
  {g:6,k:'朗読',r:'ろうどく',pre:'物語を ',post:' する',mean:'気持ちをこめて声に出して読むこと'},
  {g:6,k:'郵便',r:'ゆうびん',pre:'手紙を ',post:' で送る',mean:'手紙などを集めて届けるしくみ'},
  {g:6,k:'展覧会',r:'てんらんかい',pre:'絵の ',post:' に行く',mean:'作品をならべて多くの人に見せる会'}
]);const pool=L.filter(x=>x.g<=g),current=pool.filter(x=>x.g===g);
  // Start with familiar words in a sentence. The full grade, including
  // on-readings in isolation, is available from the third stage.
  let context=[];
  if(g===2&&stage<=2){
    const names='春 夏 秋 冬 朝 昼 夜 魚 鳥 馬 雲 風 星 海 岩 弟 妹 兄 姉 声 顔 体 羽 家 歌 絵 外 牛 戸 紙';
    const actions='歩く 走る 近い 高い 新しい 読む 書く 聞く 考える 教える 帰る 作る 楽しい 明るい 強い 引く 丸い 言う 古い 広い 細い 止まる';
    const words=new Set((stage===1?names:names+' '+actions).split(' '));
    context=current.filter(x=>(x.pre||x.post)&&words.has(x.k));
  }else if(g>=4&&stage<=2)context=current.filter(x=>x.pre||x.post);
  const use=context.length?context:current.length?current:pool;
  const focused=this.practiceCandidates(p,use,x=>({topic:'kokugo',subtype:'reading',word:x.word||x.k}));
  const items=focused.length?focused:use,it=items[this.rand(0,items.length-1)];
  const meaning=it.pre||it.post?'いみ：'+it.mean:'';
  // Write the word the way it is actually written: 休 alone is not やすむ, 休む is.
  const W=x=>x.word||x.k;
  // Distractors must differ in reading, not just in glyph. 日 and 火 are both read ひ,
  // so offering both makes two choices correct. Widen to learned grades when the
  // current-grade slice cannot supply three readings that differ from the answer.
  // A distractor must also not be another valid reading of the target itself (姉→あね
  // must not offer し), nor — in kanji-choice — a word the shown reading also fits.
  // On/kun alternates count only for a bare kanji: 広い still reads just ひろい.
  const byKanji=new Map(this.kanjiCurriculumEntries().map(e=>[e.k,e]));
  const readsOfWord=(w,fallback)=>{const e=byKanji.get(w);return e?[e.r,e.on,e.kun]:[fallback];};
  const choose=stage>=5||(stage>=3&&Math.random()<0.5);
  const bad=choose?x=>readsOfWord(W(x),x.r).includes(it.r)||W(x)===W(it):x=>readsOfWord(W(it),it.r).includes(x.r)||W(x)===W(it);
  const narrow=this.shuffle(use.filter(x=>!bad(x))),others=narrow.length>=3?narrow:this.shuffle(pool.filter(x=>!bad(x)));
  const take=(seed,valueOf)=>{const seen=new Set([seed]),picks=[];for(const x of others){if(picks.length>=3)break;const v=valueOf(x);if(seen.has(v))continue;seen.add(v);picks.push(v);}return this.shuffle([seed].concat(picks));};
  if(choose){return{topic:'kokugo',mode:'choices',isKokugo:true,kanjiGrade:it.g,subtype:'kanji-choice',pre:it.pre,word:it.r,post:it.post,mean:'あう かんじを えらぼう',prompt:it.pre+it.r+it.post,answer:W(it),choices:take(W(it),W),explanation:'「'+it.r+'」は 「'+W(it)+'」と 書くよ。'+meaning};}return{topic:'kokugo',mode:'choices',isKokugo:true,kanjiGrade:it.g,subtype:'reading',pre:it.pre,word:W(it),post:it.post,mean:it.mean,prompt:it.pre+W(it)+it.post,answer:it.r,choices:take(it.r,x=>x.r),explanation:'「'+W(it)+'」は 「'+it.r+'」と よむよ。'+meaning};}
  pickMoji(p){const stage=this.topicStage(p,'moji');const alphabet=[
    ['A','エー'],['B','ビー'],['C','シー'],['D','ディー'],['E','イー'],['F','エフ'],['G','ジー'],['H','エイチ'],['I','アイ'],['J','ジェイ'],['K','ケー'],['L','エル'],['M','エム'],['N','エヌ'],['O','オー'],['P','ピー'],['Q','キュー'],['R','アール'],['S','エス'],['T','ティー'],['U','ユー'],['V','ブイ'],['W','ダブリュー'],['X','エックス'],['Y','ワイ'],['Z','ゼット']
  ];const hira=[
    ['あ','ア'],['い','イ'],['う','ウ'],['え','エ'],['お','オ'],['か','カ'],['き','キ'],['く','ク'],['け','ケ'],['こ','コ'],['さ','サ'],['し','シ'],['す','ス'],['せ','セ'],['そ','ソ'],['た','タ'],['ち','チ'],['つ','ツ'],['て','テ'],['と','ト'],['な','ナ'],['に','ニ'],['ぬ','ヌ'],['ね','ネ'],['の','ノ'],['は','ハ'],['ひ','ヒ'],['ふ','フ'],['へ','ヘ'],['ほ','ホ'],['ま','マ'],['み','ミ'],['む','ム'],['め','メ'],['も','モ'],['や','ヤ'],['ゆ','ユ'],['よ','ヨ'],['ら','ラ'],['り','リ'],['る','ル'],['れ','レ'],['ろ','ロ'],['わ','ワ'],['を','ヲ'],['ん','ン']
  ];
  // [current standard, kana, keyboard-input variant]. The 2025 national guideline uses
  // Hepburn-style shi/chi/tsu/fu as the main spelling; si/ti/tu/hu remain input hints.
  // を is left out on purpose: both systems romanise it "o", which would collide with お.
  const romaji=[['a','あ'],['i','い'],['u','う'],['e','え'],['o','お'],['ka','か'],['ki','き'],['ku','く'],['ke','け'],['ko','こ'],['sa','さ'],['shi','し','si'],['su','す'],['se','せ'],['so','そ'],['ta','た'],['chi','ち','ti'],['tsu','つ','tu'],['te','て'],['to','と'],['na','な'],['ni','に'],['nu','ぬ'],['ne','ね'],['no','の'],['ha','は'],['hi','ひ'],['fu','ふ','hu'],['he','へ'],['ho','ほ'],['ma','ま'],['mi','み'],['mu','む'],['me','め'],['mo','も'],['ya','や'],['yu','ゆ'],['yo','よ'],['ra','ら'],['ri','り'],['ru','る'],['re','れ'],['ro','ろ'],['wa','わ'],['n','ん']];let kinds=stage<=1?['hiragana']:stage===2?['hiragana','katakana','kotoba']:stage>=5?['kotoba','kotoba','alphabet']:['hiragana','katakana','alphabet','alphabet','kotoba'];const gm=this.effectiveGrade(p);if(gm>=3&&stage>=3)kinds=kinds.concat(stage>=5?['romaji','romaji','romaji']:['romaji','romaji']);
  const promptFor=(kind,pair)=>{
    if(kind==='romaji')return 'ローマ字「'+pair[0]+'」は ひらがなで？';
    if(kind==='alphabet')return 'アルファベット「'+pair[0]+'」の よみは？';
    if(kind==='katakana')return 'ひらがな「'+pair[0]+'」と おなじ カタカナは？';
    return 'カタカナ「'+pair[1]+'」と おなじ ひらがなは？';
  };
  let subtype,focused;
  if(p._practiceFocus){
    for(const kind of new Set(kinds)){
      if(kind==='kotoba'){
        if(this.practiceCode({topic:'moji',subtype:kind})===p._practiceFocus){subtype=kind;break;}
        continue;
      }
      const rows=kind==='alphabet'?alphabet:kind==='romaji'?romaji:hira;
      [focused]=this.practiceCandidates(p,rows,pair=>({topic:'moji',subtype:kind,prompt:promptFor(kind,pair)}));
      if(focused){subtype=kind;break;}
    }
  }
  if(!subtype)subtype=kinds[this.rand(0,kinds.length-1)];
  if(subtype==='kotoba'){const W=[
    ['がっこう','がつこう','がここう','がっこお','べんきょうする ところ'],
    ['きって','きつて','きて','きっで','てがみに はる もの'],
    ['ざっし','ざつし','ざし','ざっしい','しゃしんや きじが のった 本'],
    ['らっぱ','らつぱ','らぱ','らっぷ','ぷーっと ならす がっき'],
    ['でんしゃ','でんしや','でんさや','てんしゃ','せんろを はしる のりもの'],
    ['きんぎょ','きんぎよ','きんきょ','ぎんぎょ','あかい ちいさな さかな'],
    ['おちゃ','おちや','おっちゃ','おちゃあ','きゅうすで いれる のみもの'],
    ['じてんしゃ','じてんしや','じでんしゃ','じてんさ','ペダルを こいで すすむ のりもの'],
    ['おかあさん','おかーさん','おかさん','おがあさん','やさしい かぞく（女の人）'],
    ['おにいさん','おにーさん','おにさん','おねいさん','としうえの 男の きょうだい'],
    ['こおり','こうり','こおうり','こり','つめたい 水の かたまり'],
    ['とけい','とけえ','とっけい','どけい','じかんを しる どうぐ'],
    ['しゃしん','しやしん','さしん','しゃっしん','カメラで とる もの'],
    ['ぎゅうにゅう','ぎゆうにゆう','ぎゅうにゅ','ぎゅーにゅー','うしから とれる のみもの']
  ];const it=W[this.rand(0,W.length-1)];return{topic:'moji',mode:'choices',subtype:'kotoba',prompt:it[4]+'。ただしい かきかたは どれ？',answer:it[0],choices:this.shuffle(it.slice(0,4)),explanation:'ただしくは 「'+it[0]+'」と かくよ。'};}if(subtype==='romaji'){const it=focused||romaji[this.rand(0,romaji.length-1)],input=it[2]||'',spell=it[0],others=this.shuffle(romaji.filter(x=>x[1]!==it[1]));return{topic:'moji',mode:'choices',subtype:'romaji',prompt:promptFor(subtype,it),answer:it[1],choices:this.shuffle([it[1]].concat(others.slice(0,3).map(x=>x[1]))),explanation:'ローマ字「'+spell+'」は 「'+it[1]+'」と よむよ。'+(input?'キーボードでは「'+input+'」でも 入力できるよ。':'')};}if(subtype==='alphabet'){const it=focused||alphabet[this.rand(0,alphabet.length-1)],others=this.shuffle(alphabet.filter(x=>x[0]!==it[0]));return{topic:'moji',mode:'choices',subtype:'alphabet',prompt:promptFor(subtype,it),answer:it[1],choices:this.shuffle([it[1]].concat(others.slice(0,3).map(x=>x[1]))),explanation:'「'+it[0]+'」は 「'+it[1]+'」と よむよ。'};}const it=focused||hira[this.rand(0,hira.length-1)],others=this.shuffle(hira.filter(x=>x[0]!==it[0]));if(subtype==='katakana'){return{topic:'moji',mode:'choices',subtype:'katakana',prompt:promptFor(subtype,it),answer:it[1],choices:this.shuffle([it[1]].concat(others.slice(0,3).map(x=>x[1]))),explanation:'「'+it[0]+'」は カタカナで 「'+it[1]+'」。'};}return{topic:'moji',mode:'choices',subtype:'hiragana',prompt:promptFor(subtype,it),answer:it[0],choices:this.shuffle([it[0]].concat(others.slice(0,3).map(x=>x[0]))),explanation:'「'+it[1]+'」は ひらがなで 「'+it[0]+'」。'};}
  pickBun(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'bun');const mc=(pr,ans,pool,ex)=>({topic:'bun',mode:'choices',prompt:pr,answer:ans,choices:this.pick4(ans,pool),explanation:ex});const Q=[];
    const J=[['わたし（　）えほんを よむ','は','くっつきの「は」。「わ」と よむけど 「は」と 書くよ。'],['ぼく（　）一ねんせいです','は','くっつきの「は」。「わ」と よむけど 「は」と 書くよ。'],['おかあさん（　）やさしい','は','くっつきの「は」。「わ」と よむけど 「は」と 書くよ。'],['りんご（　）たべる','を','「なにを」の ときは 「を」を つかうよ。'],['みず（　）のむ','を','「なにを」の ときは 「を」を つかうよ。'],['えほん（　）よむ','を','「なにを」の ときは 「を」を つかうよ。'],['ボール（　）なげる','を','「なにを」の ときは 「を」を つかうよ。'],['がっこう（　）いく','へ','いく ばしょには 「へ」。「え」と よむけど 「へ」と 書くよ。'],['こうえん（　）いく','へ','いく ばしょには 「へ」。「え」と よむけど 「へ」と 書くよ。'],['おばあさんの いえ（　）いく','へ','いく ばしょには 「へ」。「え」と よむけど 「へ」と 書くよ。']];
    const focused=this.practiceCandidates(p,J,x=>({topic:'bun',subtype:'particle-blank',answer:x[1]}));
    const particles=focused.length?focused:J;
    const particle=()=>{const it=particles[this.rand(0,particles.length-1)],wrong={'は':'わ','を':'お','へ':'え'}[it[1]];
      // An object can also be the topic (りんごは たべる). Specify the intended
      // sound so either reading isn't graded against the other's spelling.
      const line=it[0].replace('（　）','（　） ')+'。';
      return {...mc(line+'\n「'+wrong+'」と よむ じょしを （　）に いれよう。',it[1],
        ['は','を','へ'].filter(x=>x!==it[1]).concat([wrong]),it[2]+'　'+line.replace('（　）',it[1])),subtype:'particle-blank'};};
    if(focused.length)return particle();
    Q.push(particle);
    if(stage>=2||g>=2){
      if(p._practiceFocus){
        const kinds=stage>=3?['stop','comma','speech','range']:['stop','comma','speech'];
        const kind=kinds.find(k=>this.practiceCode({topic:'bun',punctuation:{kind:k}})===p._practiceFocus);
        if(kind)return this.pickPunctuation(kind,stage);
      }
      Q.push(()=>this.pickPunctuation('stop',stage),()=>this.pickPunctuation('comma',stage),
        ()=>this.pickPunctuation('speech',stage),()=>this.pickPunctuation(stage>=3?'range':'speech',stage));
    }
    if(g>=2){
    // 4番目の 要素は まちがえやすい カタカナの 書きかた（にごりぬけ・小さい字・のばす音）。
    const K=[['ぱん','パン','がいこくから きた ことば','パソ|ハン'],['けーき','ケーキ','がいこくから きた ことば','ケエキ|ケーギ'],['ばす','バス','がいこくから きた ことば','パス|バース'],['てれび','テレビ','がいこくから きた ことば','テレヒ|テレビー'],['じゅーす','ジュース','がいこくから きた ことば','ジユース|ジュウス'],['ぴあの','ピアノ','がいこくから きた ことば','ビアノ|ピアノー'],['わんわん','ワンワン','どうぶつの なきごえ','ワソワソ|ワンワソ'],['にゃーにゃー','ニャーニャー','どうぶつの なきごえ','ニヤーニヤー|ニャアニャア'],['がちゃん','ガチャン','ものの 音','ガチヤン|カチャン'],['あめりか','アメリカ','がいこくの 国や 土地の 名前','アメソカ|アメリガ']];
    Q.push(()=>{const it=K[this.rand(0,K.length-1)];
      const keep=it[0].includes('ー')?'「ー」は そのままだよ。':'';
      return mc('「'+it[0]+'」の 書きかたを カタカナに かえると？'+keep,it[1],[it[0]].concat(it[3].split('|')),
        '「'+it[0]+'」を カタカナに うつすと「'+it[1]+'」。'+keep);});
    Q.push(()=>{const it=K[this.rand(0,K.length-1)];const native=this.shuffle(['やま','かわ','はな','そら','うみ','いし']).slice(0,3);
      return mc('カタカナで よく 書く '+it[2]+'は どれ？',it[0],native,'「'+it[0]+'」は '+it[2]+'だね。カタカナでは「'+it[1]+'」と 書くよ。');});
    const SJ=[['犬が','走る','元気に','犬が 元気に 走る。'],['花が','さく','庭で','庭で 花が さく。'],['雨が','ふる','朝から','朝から 雨が ふる。'],['鳥が','とぶ','空を','空を 鳥が とぶ。'],['弟が','わらう','にこにこ','弟が にこにこ わらう。'],['先生が','話す','しずかに','先生が しずかに 話す。'],['ねこが','ねる','まどべで','ねこが まどべで ねる。']];
    // 3文節の 文なので、まぎらわしい 修飾語を ほかの 文からも 1つ かりてきて 4たくにする。
    const [part]=this.practiceCandidates(p,['しゅご','じゅつご'],prompt=>({topic:'bun',grade:g,prompt}));
    const sentencePart=()=>{const i=this.rand(0,SJ.length-1),it=SJ[i],other=SJ[(i+1+this.rand(0,SJ.length-2))%SJ.length];const isShu=part?part==='しゅご':Math.random()<0.5;const ans=isShu?it[0]:it[1];return mc('「'+it[3]+'」の '+(isShu?'しゅご（だれが・なにが）':'じゅつご（どうする）')+'は？',ans,[isShu?it[1]:it[0],it[2],other[2],other[isShu?0:1]],isShu?'「だれが・なにが」に あたる ことばが しゅご。「'+it[0]+'」だね。':'「どうする」に あたる ことばが じゅつご。「'+it[1]+'」だね。');};
    if(part)return sentencePart();
    Q.push(sentencePart);
    }
    if(g>=3){
    const SH=[['大きな','犬',['歩く','ゆっくり'],'大きな 犬が ゆっくり 歩く。'],['白い','花',['さいた','庭に'],'庭に 白い 花が さいた。'],['ゆっくり','歩く',['犬が','大きな'],'大きな 犬が ゆっくり 歩く。'],['きれいな','声',['うたう','姉が'],'姉が きれいな 声で うたう。'],['あまい','ケーキ',['食べた','おやつに'],'おやつに あまい ケーキを 食べた。'],['はやく','走る',['うさぎが','野原を'],'うさぎが 野原を はやく 走る。']];
    // 文の中の 候補は 2つしか ないので、ほかの 文の ことばも 1つ まぜて 4たくにする。
    Q.push(()=>{const it=SH[this.rand(0,SH.length-1)],rest=SH.filter(x=>x[3]!==it[3]),other=rest[this.rand(0,rest.length-1)];return mc('「'+it[3]+'」で 「'+it[0]+'」が くわしく して いる ことばは？',it[1],it[2].concat([other[1],other[0]]),'「'+it[0]+'」は 「'+it[1]+'」を くわしく する ことば（しゅうしょくご）だよ。');});
    }
    return this.practiceVariant(p,Q);}
  japaneseCounters(){
    return [
      ['えんぴつ','本',['いっぽん','にほん','さんぼん']],['本','冊',['いっさつ','にさつ','さんさつ']],
      ['かみ','枚',['いちまい','にまい','さんまい']],['ねこ','匹',['いっぴき','にひき','さんびき']],
      ['車','台',['いちだい','にだい','さんだい']],['コップの 水','杯',['いっぱい','にはい','さんばい']],
      ['りんご','個',['いっこ','にこ','さんこ']],['鳥','羽',['いちわ','にわ','さんわ']],
      ['くつ','足',['いっそく','にそく','さんぞく']],['ようふく','着',['いっちゃく','にちゃく','さんちゃく']],
      ['家','軒',['いっけん','にけん','さんげん']],['人','人',['ひとり','ふたり','さんにん']]
    ];
  }
  japaneseFeelings(){
    // Give evidence about this speaker and avoid plausible competing feelings.
    return [
      {event:'大切な えんぴつを なくした。',clue:'なみだが ぽろぽろ こぼれた。',answer:'かなしい',
       others:['うれしい','たのしみ','ほっとした'],why:'なくして なみだが 出たんだね。',
       scene:{quiz:[['plain','大切な えんぴつ','pencil','ask']], review:[['plain','なくした','child.down'], ['plain','かなしい','child.cry']]}},
      {event:'れんしゅうして さか上がりが できた。',clue:'「やったあ！」と にっこり。',answer:'うれしい',
       others:['かなしい','こわい','おこっている'],why:'できた ときに わらって いるね。',
       scene:{quiz:[['grass','さか上がり','child','bar']], review:[['grass','れんしゅう','child','bar'], ['grass','うれしい','child.happy']]}},
      {event:'くらい みちで 大きな 音が した。',clue:'「おばけかな」と ふるえて かくれた。',answer:'こわい',
       others:['うれしい','たのしみ','ほっとした'],why:'おばけかと おもって かくれたんだね。',
       scene:{quiz:[['dark','くらい みちで 音','child','wave']], review:[['dark','大きな 音','wave'], ['dark','こわい','child.worry']]}},
      {event:'友だちが じゅんばんを ぬかした。',clue:'「ずるい！」と ぷんぷん。',answer:'おこっている',
       others:['うれしい','たのしみ','ほっとした'],why:'「ぷんぷん」は おこった ときの ようすだよ。',
       scene:{quiz:[['plain','じゅんばん','child','peer','friend']], review:[['plain','ぬかされた','peer','child'], ['plain','おこっている','child.angry']]}},
      {event:'あしたは えんそくに 行く。',clue:'「はやく あしたに なあれ」と わくわく。',answer:'たのしみ',
       others:['かなしい','こわい','おこっている'],why:'あしたが まちどおしいんだね。',
       scene:{quiz:[['plain','あしたは えんそく','child','bag']], review:[['plain','あしたの したく','child','bag'], ['plain','たのしみ','child.happy']]}},
      {event:'みんなの 前で はじめて はっぴょうする。',clue:'むねが どくん、どくんと はやく うつ。',answer:'どきどきする',
       others:['ほっとした','ねむい','おこっている'],why:'「どくん、どくん」は むねが はやく うつ 音だね。',
       scene:{quiz:[['classroom','はじめての はっぴょう','child.paper']], review:[['classroom','みんなの 前','peer','friend'], ['classroom','どきどきする','child.shake']]}}
    ];
  }
  pickGoi(p){const g=this.effectiveGrade(p),stage=this.topicStage(p,'goi');const mc=(pr,ans,pool,ex)=>({topic:'goi',mode:'choices',prompt:pr,answer:ans,choices:this.pick4(ans,pool),explanation:ex});const Q=[];
    const H=[['大きい','小さい'],['たかい','ひくい'],['ながい','みじかい'],['あつい','さむい'],['はやい','おそい'],['あかるい','くらい'],['おもい','かるい'],['つよい','よわい'],['ひろい','せまい'],['あたらしい','ふるい'],['うえ','した'],['まえ','うしろ'],['みぎ','ひだり'],['あさ','よる'],['いく','くる'],['あける','しめる']];
    Q.push(()=>{const it=H[this.rand(0,H.length-1)];const flip=Math.random()<0.5;const w=flip?it[1]:it[0],ans=flip?it[0]:it[1];const others=this.shuffle(H.filter(x=>x!==it)).slice(0,3).map(x=>x[this.rand(0,1)]);return mc('「'+w+'」の はんたいの ことばは？',ans,others,'「'+w+'」の はんたいは 「'+ans+'」だよ。');});
    const N=[['くだもの',['りんご','みかん','ばなな','ぶどう']],['どうぶつ',['いぬ','ねこ','うま','ぞう']],['のりもの',['バス','でんしゃ','ふね','ひこうき']],['やさい',['にんじん','だいこん','きゅうり','なす']],['いろ',['あか','あお','しろ','きいろ']],['てんき',['はれ','あめ','くもり','ゆき']]];
    Q.push(()=>{const it=N[this.rand(0,N.length-1)];const members=this.shuffle(it[1].slice()).slice(0,3);const others=this.shuffle(N.filter(x=>x!==it)).slice(0,3).map(x=>x[0]);return mc(members.join('・')+' は なんの なかま？',it[0],others,members.join('・')+' は みんな '+it[0]+' の なかまだよ。');});
    Q.push(()=>{const it=N[this.rand(0,N.length-1)];const other=this.shuffle(N.filter(x=>x!==it))[0];const odd=other[1][this.rand(0,other[1].length-1)];const members=this.shuffle(it[1].slice()).slice(0,3);return mc('なかまはずれは どれ？',odd,members,'「'+odd+'」は '+other[0]+'。ほかは みんな '+it[0]+' の なかまだよ。');});
    const counters=this.japaneseCounters().filter(([,unit])=>
      g!==2||stage>=3||(stage===1?'本台羽人':'本台羽人足').includes(unit));
    Q.push(()=>{const it=counters[this.rand(0,counters.length-1)],n=this.rand(1,3),answer=it[2][n-1],pool=this.shuffle(counters.filter(x=>x!==it)).slice(0,3).map(x=>x[2][n-1]),target=''+n+it[1];return{topic:'goi',mode:'choices',subtype:'counter',readingTarget:target,prompt:it[0]+'を 数える とき、「'+target+'」は どう よむ？',answer:answer,choices:this.pick4(answer,pool),explanation:'「'+target+'」は 「'+answer+'」と よむよ。'};});
    const greetings=[['あさ、先生に 会いました。','おはようございます',['こんばんは','さようなら','いただきます']],['ひる、友だちに 会いました。','こんにちは',['おやすみなさい','ごちそうさま','いってきます']],['よる、近所の 人に 会いました。','こんばんは',['おはようございます','ただいま','いただきます']],['学校から 帰る とき、先生に 言います。','さようなら',['おはよう','おかえりなさい','ごちそうさま']],['ごはんを 食べる 前に 言います。','いただきます',['ただいま','いってらっしゃい','おやすみなさい']],['家に 帰ってきた ときに 言います。','ただいま',['いってきます','こんにちは','さようなら']]];
    Q.push(()=>{const it=greetings[this.rand(0,greetings.length-1)];return{topic:'goi',mode:'choices',subtype:'greeting',prompt:it[0]+' あう あいさつは？',answer:it[1],choices:this.pick4(it[1],it[2]),explanation:it[0]+'「'+it[1]+'」と あいさつするよ。'};});
    Q.push(()=>{
      const feelings=this.japaneseFeelings();
      const {event,clue,answer,others,why}=feelings[this.rand(0,feelings.length-1)];
      return {...mc(event+clue+' どんな 気もち？',answer,others,why+' ぴったりの ことばは「'+answer+'」だよ。'),subtype:'feeling-reason'};
    });
    if(g>=3){
    const KW=[['さるも木から落ちる','じょうずな 人でも しっぱいする ことが ある'],['犬も歩けばぼうに当たる','出歩くと 思いがけない ことに 出会う'],['石の上にも三年','がまんして つづければ うまくいく'],['ねこの手もかりたい','とても いそがしい'],['花よりだんご','見た目より 役に立つ ものが よい'],['口がかるい','ひみつを すぐ 話して しまう'],['頭をひねる','いっしょうけんめい 考える'],['耳にたこができる','同じ 話を なんども 聞かされる'],['馬が合う','気が 合う'],['手をかす','手つだう']];
    Q.push(()=>{const it=KW[this.rand(0,KW.length-1)];const others=this.shuffle(KW.filter(x=>x!==it)).slice(0,3).map(x=>x[1]);return mc('「'+it[0]+'」の いみは？',it[1],others,'「'+it[0]+'」は 「'+it[1]+'」と いう いみだよ。');});
    const JW=['あき','あさ','あめ','いえ','いぬ','いす','うた','うみ','えき','かい','かき','かさ','きた','くも','さかな','しか','すいか','そら','たけ','つき','ねこ','はし','はな','ふね','ほし','みかん','むし','やま','ゆき'];
    Q.push(()=>{const ws=this.shuffle(JW.slice()).slice(0,4);const sorted=ws.slice().sort();const first=Math.random()<0.5;const ans=first?sorted[0]:sorted[3];return{topic:'goi',mode:'choices',prompt:ws.join('・')+' を 国語じてんの じゅんに ならべると、いちばん '+(first?'はじめ':'あと')+'に 出てくるのは？',answer:ans,choices:this.shuffle(ws.slice()),explanation:'五十音じゅんに ならべると '+sorted.join('→')+' だよ。'};});
    }
    return this.practiceVariant(p,Q);}
  readingPassages(){
    if(!this._readingPassages)this._readingPassages=[
    {g:1,s:1,t:'ねこが にわで ねて います。いぬが その よこで あそんで います。',q:'ねこは どこに いますか？',a:'にわ',c:['いえの なか','こうえん','やねの うえ'],e:'「にわで」が、ねて いる ばしょを あらわすよ。',
     scene:{quiz:[['plain','ねこは どこ？','napCat','dog']], review:[['yard','にわで ねる ねこ','napCat','dog']]}},
    {g:1,s:1,t:'たろうは パンを たべて、がっこうへ いきました。',q:'たろうが たべた ものは？',a:'パン',c:['ごはん','みかん','たまご'],e:'「たべて」の まえに「パンを」と あるね。',
     scene:{quiz:[['room','あさごはん','child','plate','ask']], review:[['room','パンを たべる','child.eat','🍞'], ['school','がっこうへ','child.walk']]}},
    {g:1,s:1,t:'はなこは あかい ぼうしを かぶって、こうえんへ いきました。',q:'ぼうしの いろは？',a:'あか',c:['あお','しろ','きいろ'],e:'「ぼうし」の まえに「あかい」と あるね。',
     scene:{quiz:[['park','ぼうしの いろは？','friend.hatQuiz']], review:[['park','あかい ぼうし','friend.redHat']]}},
    {g:1,s:2,t:'きのうは あめが ふりました。きょうは はれて います。',q:'きょうの てんきは？',a:'はれ',c:['あめ','ゆき','くもり'],e:'「きょうは はれて います」と あるよ。',
     scene:{quiz:[['rain','きのう'], ['plain','きょうは？','ask']], review:[['rain','きのう'], ['sun','きょう']]}},
    {g:1,s:5,t:'さらには りんごが 2こ、バナナが 1ぽん あります。そこに みかんを 3こ のせました。',q:'いちばん おおい くだものは？',a:'みかん',c:['りんご','バナナ','みんな おなじ'],e:'りんごは 2こ、バナナは 1ぽん。あとから のせた みかんは 3こで、いちばん おおいね。',
     scene:{quiz:[['table','くだもの','orange','apple','🍌']], review:[['table','みかん','orange','orange','orange'], ['table','りんご','apple','apple'], ['table','バナナ','🍌']], parallel:true}},
    {g:1,s:1,t:'ゆうとは いぬと いっしょに かわへ いきました。',q:'ゆうとは どこへ いった？',a:'かわ',c:['うみ','やま','がっこう'],e:'「かわへ」の「へ」は、いきさきを あらわすよ。',
     scene:{quiz:[['plain','いぬと どこへ？','child.walk','dog']], review:[['river','いぬと かわへ','child.walk','dog']]}},
    {g:1,s:3,t:'あさ、あきらは はを みがいてから かおを あらいました。',q:'あきらが さきに した ことは？',a:'はを みがいた',c:['かおを あらった','ごはんを たべた','ふくを きた'],e:'「はを みがいてから」と あるので、さきに はを みがいたよ。',
     scene:{quiz:[['room','あさの したく','child','brush','towel']], review:[['room','はを みがく','child.brush'], ['room','かおを あらう','child.wash']]}},
    {g:1,s:5,t:'くさの うえに しろい うさぎが にひき います。そこへ くろい うさぎが いっぴき きました。',q:'くろい うさぎが きたとき、うさぎは ぜんぶで なんびき？',a:'さんびき',c:['いっぴき','にひき','よんひき'],e:'「ぜんぶで」だから、しろい にひきと くろい いっぴきを あわせて かぞえるよ。',
     scene:{quiz:[['grass','しろは？','whiteRabbit','ask'], ['grass','くろは？','blackRabbit','ask']], review:[['grass','しろが 二ひき','whiteRabbit','whiteRabbit'], ['grass','くろが 一ぴき','blackRabbit']], parallel:true}},
    {g:1,s:2,t:'まいは つくえの うえで えんぴつを けずり、ふでばこに しまいました。',q:'えんぴつを しまった ばしょは？',a:'ふでばこ',c:['ひきだし','かばん','つくえの うえ'],e:'つくえの うえは けずった ばしょ。「しまいました」の まえは「ふでばこに」だね。',
     scene:{quiz:[['table','えんぴつを けずる','pencil','sharpener']], review:[['table','けずる','pencil','sharpener'], ['table','ふでばこへ','pencilCase']]}},
    {g:1,s:2,t:'おおきい どんぐりと ちいさい どんぐりを ひろいました。おおきい ほうだけ ふくろに いれました。',q:'ふくろに いれた ものは？',a:'おおきい どんぐり',c:['ちいさい どんぐり','どちらの どんぐりも','どんぐりの ぼうし'],e:'「おおきい ほうだけ」だから、ちいさい どんぐりは いれて いないね。',
     scene:{quiz:[['park','ふくろに なにを？','twoAcorns','bag','ask']], review:[['park','ひろう','twoAcorns'], ['plain','ふくろに 入れる','bigAcornInBag']]}},
    {g:1,s:3,t:'きょうは げつようびです。たいいくは あしたです。',q:'たいいくは なんようび？',a:'かようび',c:['にちようび','げつようび','すいようび'],e:'あしたは きょうの つぎの ひ。げつようびの つぎは かようびだね。',
     scene:{quiz:[['plain','きょう','calendarMon'], ['plain','あしたは？','ask']], review:[['plain','きょう','calendarMon'], ['plain','たいいく','calendarTue']]}},
    {g:1,s:4,t:'りなは こうていで はしりました。のどが かわいたので、みずを のみました。',q:'りなが みずを のんだ わけは？',a:'のどが かわいたから',c:['はしる まえだから','はしって あつく なったから','おなかが すいたから'],e:'はしった あとに みずを のんだね。「ので」の すぐ まえに「のどが かわいた」と あるよ。',
     scene:{quiz:[['room','みずを のむ','friend.drink']], review:[['room','のどが かわく','friend.thirst'], ['room','みずを のむ','friend.drink']]}},
    {g:1,s:2,t:'こうえんに ぶらんこが ふたつ、すべりだいが ひとつ あります。',q:'ぶらんこは いくつ ある？',a:'ふたつ',c:['ひとつ','みっつ','よっつ'],e:'「ぶらんこが ふたつ」と あるね。すべりだいは かぞえないよ。',
     scene:{quiz:[['park','こうえん','slide','ask']], review:[['park','ぶらんこと すべりだい','swing','swing','slide']]}},
    {g:1,s:4,t:'ゆきが ふったので、はるとは てぶくろを して そとへ でました。',q:'はるとが てぶくろを した わけは？',a:'ゆきが ふったから',c:['あめが ふったから','かぜが つよいから','ゆきが やんだから'],e:'「ゆきが ふったので」の「ので」は、てぶくろを した わけを つないで いるよ。',
     scene:{quiz:[['plain','てぶくろを する','child.gloves']], review:[['snow','ゆきが ふる'], ['snow','そとへ','child.gloves']]}},
    {g:1,s:1,t:'あおい さかなが いけの なかを およいで います。',q:'さかなは どこを およいで いる？',a:'いけの なか',c:['かわの なか','うみの なか','すいそうの なか'],e:'「いけの なかを」が ばしょを あらわすよ。',
     scene:{quiz:[['water','さかなは どこ？','fish','bubbles']], review:[['pond','いけの 中','fish']]}},
    {g:1,s:2,t:'あさがおの つるが ぼうに まきついて、うえへ のびて います。',q:'つるが まきついて いる ものは？',a:'ぼう',c:['ひも','あみ','きの えだ'],e:'「ぼうに まきついて」と あるね。「うえへ」は、つるが のびる むきだよ。',
     scene:{quiz:[['plain','あさがおの つる','vine']], review:[['grass','ぼうに まきつく','poleVine']]}},
    {g:1,s:5,t:'そうたは えんぴつを さんぼん もって いました。いっぽん おとしましたが、まだ ひろって いません。',q:'そうたの てに ある えんぴつは なんぼん？',a:'にほん',c:['いっぽん','さんぼん','よんほん'],e:'おとした いっぽんは まだ てに ないね。さんぼんの うち、てに のこったのは にほんだよ。',
     scene:{quiz:[['table','はじめ','pencil','pencil','pencil'], ['plain','いまは？','ask']], review:[['table','三本','pencil','pencil','pencil'], ['plain','おとす','pencil'], ['table','のこり','pencil','pencil']]}},
    {g:1,s:2,t:'きょうしつの まどを あけると、つめたい かぜが はいって きました。',q:'まどを あけて はいって きた ものは？',a:'つめたい かぜ',c:['あたたかい かぜ','つめたい あめ','あたたかい ひかり'],e:'はいって きたのは「かぜ」だね。どんな かぜかは、すぐ まえの「つめたい」で わかるよ。',
     scene:{quiz:[['classroom','まどを あける','openWindow','ask']], review:[['classroom','まどを あける','openWindow'], ['classroom','つめたい かぜ','openWind']]}},
    {g:1,s:3,t:'そうたは くつを はきました。それから ぼうしを かぶり、そとへ でました。',q:'くつを はいた つぎに した ことは？',a:'ぼうしを かぶった',c:['くつを はいた','ぼうしを ぬいだ','そとへ でた'],e:'「それから」の あとを よもう。ぼうしを かぶってから、そとへ でたね。',
     scene:{quiz:[['room','くつを はく','shoes'], ['plain','つぎは？','ask']], review:[['room','くつ','shoes'], ['room','ぼうし','child.redHat'], ['yard','そとへ','child.redHat']]}},
    {g:1,s:3,t:'うさぎが きました。つぎに りすが きました。さいごに くまが きました。',q:'りすの まえに きたのは？',a:'うさぎ',c:['くま','うさぎと くま','だれも いない'],e:'「つぎに りす」と あるね。まえに きたのは うさぎ。くまは りすの あとだよ。',
     scene:{quiz:[['grass','まえは？','ask'], ['grass','りす','squirrel']], review:[['grass','うさぎ','whiteRabbit'], ['grass','りす','squirrel'], ['grass','くま','bear']]}},
    {g:1,s:3,t:'みきは えを かいてから、いろを ぬりました。できた えを かべに はりました。',q:'いちばん あとに した ことは？',a:'かべに はった',c:['いろを ぬった','えを かいた','えを きった'],e:'かいて、ぬって、はったね。さいごの ぶんを よもう。',
     scene:{quiz:[['table','えを かく','pencil','paper']], review:[['table','かく','outline'], ['table','ぬる','picture'], ['room','かべに','wallArt']]}},
    {g:1,s:4,t:'そとは あめです。あしが ぬれないように、まなは ながぐつを はきました。',q:'ながぐつを はいたのは なぜ？',a:'あしを ぬらさない ため',c:['あしを あたためる ため','みずたまりで あそぶ ため','あしを よごさない ため'],e:'「あしが ぬれないように」と あるね。あめで あしが ぬれるのを ふせぐ ためだよ。',
     scene:{quiz:[['plain','ながぐつを はく','boots']], review:[['rain','あめが ふる'], ['rain','ぬれないように','boots']]}},
    {g:1,s:4,t:'でんきを けすと くらく なりました。えほんが みえないので、また つけました。',q:'でんきを また つけたのは なぜ？',a:'えほんが みえないから',c:['えほんを さがす ため','えほんを しまう ため','でんきを けしわすれたから'],e:'でんきを けすと、くらく なったね。「えほんが みえないので」が、また つけた わけだよ。',
     scene:{quiz:[['room','でんきを つける','lamp']], review:[['dimRoom','みえない','darkBook'], ['room','また つける','lamp','openBook']]}},
    {g:1,s:4,t:'まどが あいて います。「かぜが つよいね」と いって、けいは まどを しめました。',q:'まどを しめた わけは？',a:'かぜが つよいから',c:['あめが ふったから','そとが うるさいから','ひざしが まぶしいから'],e:'しめる まえに、けいは「かぜが つよいね」と いって いるね。',
     scene:{quiz:[['room','まどを しめる','child','window']], review:[['room','つよい かぜ','openWind'], ['room','しめる','window']]}},
    {g:1,s:5,t:'あかい はこには くるまを、あおい はこには つみきを いれました。くるまの はこは とじた まま、もう ひとつを あけました。',q:'あけた はこの なかに あるのは？',a:'つみき',c:['くるま','くるまと つみき','なにも ない'],e:'くるまの はこは あかいね。もう ひとつは あおい はこ。つみきが はいって いるよ。',
     scene:{quiz:[['table','はこを あける','redBox','blueBox']], review:[['table','あかい はこ','redCar'], ['table','あおい はこ','blueBlocks']], parallel:true}},
    {g:1,s:5,t:'いぬが きの したを はしって います。きの うえでは ねこが ねて います。はなは ねて いる ほうを ゆびさしました。',q:'はなが ゆびさした ばしょは？',a:'きの うえ',c:['きの した','きの よこ','きの うしろ'],e:'ねて いる ほうは ねこだね。ねこが いるのは きの うえだよ。',
     scene:{quiz:[['plain','はしる いぬと ねる ねこ','dog','napCat']], review:[['grass','いぬ','dog'], ['grass','きの うえ','treeCat']]}},
    {g:1,s:5,t:'あきは こまを まわし、ゆいは まりを つきました。そこへ こうが きて、あきと おなじ あそびを しました。',q:'こうが した あそびは？',a:'こままわし',c:['まりつき','こまと まりの りょうほう','どちらも しなかった'],e:'「あきと おなじ」だから、あきの した ことを さがそう。こまを まわしたのが あきで、まりを ついたのは ゆいだね。',
     scene:{quiz:[['grass','どの あそび？','top','ball','child']], review:[['grass','あき','top'], ['grass','ゆい','ball'], ['grass','こう','top']], parallel:true}},
    {g:1,s:1,t:'りすが どんぐりを かじって います。',q:'どんぐりを かじって いるのは？',a:'りす',c:['ねずみ','うさぎ','すずめ'],e:'「かじって います」の まえに「りすが」と あるね。',
     scene:{quiz:[['plain','どんぐりと だれ？','acorn','ask']], review:[['grass','りすが かじる','squirrelNut']]}},
    {g:1,s:1,t:'「おかえり」と そらが いいました。',q:'そらが いった ことばは？',a:'おかえり',c:['ただいま','おはよう','さようなら'],e:'「 」の なかを よもう。「おかえり」だね。',
     scene:{quiz:[['plain','そらの ことば','child.talk','ask']], review:[['plain','「おかえり」','child.wave']]}},
    {g:1,s:1,t:'あさ、にわに しろい はなが さきました。',q:'はなは なにいろ？',a:'しろ',c:['きいろ','あか','むらさき'],e:'「しろい はな」の「しろい」が いろを あらわすよ。',
     scene:{quiz:[['yard','あさの にわ','bud','ask']], review:[['yard','しろい はな','whiteFlower']]}},
    {g:1,s:1,t:'あやは おさらの うえに ももを のせました。',q:'あやが ももを のせたのは？',a:'おさらの うえ',c:['おさらの した','かごの なか','おぼんの うえ'],e:'「ももを のせました」の まえに「おさらの うえに」と あるね。「うえ」まで よもう。',
     scene:{quiz:[['plain','どこに のせた？','friend','🍑','ask']], review:[['table','おさらの うえ','peachPlate']]}},
    {g:1,s:2,t:'あさは とじて いた つぼみが、ひるに ひらきました。',q:'つぼみが ひらいたのは いつ？',a:'ひる',c:['あさ','ゆうがた','よる'],e:'あさは とじて いたね。「ひらきました」の すぐ まえを よもう。',
     scene:{quiz:[['plain','つぼみ','bud'], ['plain','いつ？','flower']], review:[['sun','あさ','bud'], ['sun','ひる','flower']]}},
    {g:1,s:2,t:'「ぼくは うたうよ」と けん。「わたしは おどるよ」と さち。',q:'おどると いったのは だれ？',a:'さち',c:['けん','ふたり とも','どちらも いって いない'],e:'「おどるよ」の あとに「と さち」と あるね。けんが いったのは「うたうよ」だよ。',
     scene:{quiz:[['plain','けんと さち','child','friend']], review:[['plain','けん','child.sing'], ['plain','さち','friend.dance']], parallel:true}},
    {g:1,s:2,t:'くまの えには まるい みみと くろい はなが あります。',q:'まるいのは どこ？',a:'みみ',c:['はな','くち','て'],e:'「まるい」に つづく ことばは「みみ」だね。',
     scene:{quiz:[['table','くまの え','pencil','paper']], review:[['plain','まるい みみ','bear']]}},
    {g:1,s:2,t:'きの したで、すずめが ちゅんちゅん ないて います。えだには からすが います。',q:'すずめが いる ばしょは？',a:'きの した',c:['えだの うえ','きの てっぺん','きの うしろ'],e:'はじめの ぶんの「きの したで」が すずめの いる ところだよ。えだに いるのは からすだね。',
     scene:{quiz:[['plain','すずめと からす','sparrow','crow']], review:[['grass','きの した','treeBirds']]}},
    {g:1,s:3,t:'かみを はんぶんに おります。つぎに はさみで きります。さいごに ひらきます。',q:'きる すぐ まえに する ことは？',a:'おる',c:['ひらく','はる','ぬる'],e:'おる、きる、ひらくの じゅんだよ。きる ひとつ まえは おる ことだね。',
     scene:{quiz:[['table','きる まえは？','paper','scissors']], review:[['table','おる','fold'], ['table','きる','scissors'], ['table','ひらく','cutout']]}},
    {g:1,s:3,t:'ひよこが みずを のみました。それから くさの うえを はしって、ねむりました。',q:'みずを のんだ すぐ あとは？',a:'はしった',c:['ねむった','みずを のんだ','くさを たべた'],e:'「それから」の あとを よもう。くさの うえを はしった あとで ねむったよ。',
     scene:{quiz:[['grass','みずを のむ','chick','cup'], ['grass','つぎは？','ask']], review:[['grass','みず','chick','cup'], ['grass','はしる','chickRun'], ['grass','ねむる','chickNap']]}},
    {g:1,s:3,t:'そらが くらく なり、かみなりが なりました。やがて あめが ふりだしました。',q:'さいごに おきた ことは？',a:'あめが ふりだした',c:['そらが くらく なった','かみなりが なった','あめが やんだ'],e:'「やがて」の あとに、さいごに おきた ことが あるよ。',
     scene:{quiz:[['cloud','くらい そら'], ['plain','さいごは？','ask']], review:[['cloud','くらい'], ['storm','かみなり'], ['rain','あめ']]}},
    {g:1,s:3,t:'ねる まえに、あきは えほんを よみました。えほんを よむ まえに、はを みがきました。',q:'いちばん さきに した ことは？',a:'はを みがいた',c:['えほんを よんだ','ねた','てを あらった'],e:'えほんを よんでから ねたね。はを みがいたのは えほんを よむ まえだよ。',
     scene:{quiz:[['room','ねる まえに','child.book']], review:[['room','はみがき','child.brush'], ['room','えほん','child.book'], ['dimRoom','ねる','child.sleep']]}},
    {g:1,s:4,t:'いとが きれたので、たこが とんで いきました。',q:'たこが とんで いった わけは？',a:'いとが きれたから',c:['てを はなしたから','いとを のばしたから','かぜが つよく なったから'],e:'「いとが きれたので」と あるね。いとが きれて、たこが はなれて いったんだね。',
     scene:{quiz:[['sky','とんで いく たこ','kite']], review:[['sky','いとが きれる','brokenKite'], ['sky','とんで いく','kite']]}},
    {g:1,s:4,t:'ねこが でて いかないように、みおは そっと とを しめました。',q:'とを しめたのは どうして？',a:'ねこが でないように',c:['ねこが はいらないように','ねこを おこさない ため','ねこを いれる ため'],e:'「でて いかないように」だから、ねこは なかに いるね。そとに でないように とを しめたよ。',
     scene:{quiz:[['room','そっと しめる','friend','door']], review:[['room','へやの ねこ','cat'], ['room','とを しめる','cat','door']]}},
    {g:1,s:4,t:'「まぶしいなあ」と いいながら、れんは てで めの うえに かげを つくりました。',q:'れんが かげを つくった わけは？',a:'まぶしかったから',c:['ねむかったから','めに ごみが はいったから','とおくを みたかったから'],e:'れんの「まぶしいなあ」が てがかりだよ。めの うえに てを かざすと、ひかりを さえぎれるね。',
     scene:{quiz:[['plain','れんの ての かげ','child.shade']], review:[['sun','まぶしい','child.blink'], ['sun','かげを つくる','child.shade']]}},
    {g:1,s:4,t:'ふくろに あなが あいて いたので、ひろった こいしが みちに おちました。',q:'こいしが おちたのは なぜ？',a:'ふくろに あなが あったから',c:['ふくろを さかさに したから','ふくろを おとしたから','こいしが おおすぎたから'],e:'「ので」の まえを みよう。ふくろに あなが あいて いて、そこから こいしが おちたんだね。',
     scene:{quiz:[['path','こいしが おちた','stone']], review:[['plain','ふくろの あな','tornBag'], ['path','みちに おちる','stone']]}},
    {g:1,s:5,t:'りんは ほしの えを、ゆうは つきの えを かきました。つきの えに うさぎを かきたしました。',q:'うさぎが いるのは だれの え？',a:'ゆうの え',c:['りんの え','ふたりの え','どちらにも いない'],e:'うさぎは つきの えに いるね。つきを かいたのは ゆうだよ。',
     scene:{quiz:[['table','ふたりの え','starPaper','moonPaper']], review:[['table','りん','starPaper'], ['table','ゆう','moonBunny']], parallel:true}},
    {g:1,s:5,t:'こうさぎが にんじんを おとしました。かめが ひろって「はい、どうぞ」と わたしました。',q:'「はい、どうぞ」と いったのは？',a:'かめ',c:['こうさぎ','ふたり とも','どちらも いって いない'],e:'「かめが ひろって」の つづきを よもう。おとしたのは こうさぎで、「はい、どうぞ」と わたしたのが かめだよ。',
     scene:{quiz:[['grass','にんじんを おとす','whiteRabbit','carrot']], review:[['grass','おとす','whiteRabbit','carrot'], ['grass','「どうぞ」','turtle','carrot']]}},
    {g:1,s:5,t:'いけに あおい はっぱと きいろい ふねが ういて います。かえるは はっぱから その ふねに とびのりました。',q:'とびのった かえるが いま いるのは？',a:'きいろい ふね',c:['きいろい はっぱ','あおい ふね','あおい はっぱ'],e:'はじめは あおい はっぱ。「その ふね」は まえの ぶんに ある きいろい ふねだね。',
     scene:{quiz:[['pond','かえる','frog','ask']], review:[['pond','きいろい ふね','boat'], ['pond','とびのる','frogBoat']]}},
    {g:1,s:5,t:'ふくろの なかには くりと どんぐりが あります。くりを ぜんぶ だして、ふくろを とじました。',q:'ふくろに のこったのは？',a:'どんぐりだけ',c:['くりだけ','くりと どんぐり','なにも ない'],e:'はじめは くりと どんぐり。だしたのは くりだけだから、どんぐりが のこるね。',
     scene:{quiz:[['table','はじめ','bag','chestnut','acorn']], review:[['table','なかみ','chestnut','acorn'], ['table','だす','chestnut'], ['table','のこり','bagAcorn']]}},
    {g:2,s:1,t:'かなは 海へ 行きました。かなは きれいな 貝を 三つ ひろいました。',q:'かなが ひろった ものは？',a:'貝',c:['石','すな','きれいな ガラス'],e:'「三つ ひろいました」の 前に「きれいな 貝を」と あるね。三つは、ひろった 貝の 数だよ。',
     scene:{quiz:[['sea','かなが ひろったのは？','friend','ask']], review:[['sea','貝を 三つ','shell','shell','shell']]}},
    {g:2,s:1,t:'けんたは 犬の さんぽに 行きました。道で 友だちの ゆきさんに 会いました。',q:'けんたが 会ったのは だれ？',a:'ゆきさん',c:['先生','お母さん','おじいさん'],e:'「ゆきさんに 会いました」と あるね。犬は けんたと いっしょに いたよ。',
     scene:{quiz:[['path','犬の さんぽ','child.walk','dog']], review:[['path','けんたと 犬','child.walk','dog'], ['path','ゆきさんに 会う','child','friend.wave']]}},
    {g:2,s:1,t:'たけしは 図書館で 本を かります。毎日、ねる 前に 読みます。',q:'たけしが 本を 読むのは いつ？',a:'ねる 前',c:['本を かりる 前','朝 おきた あと','学校から 帰る 前'],e:'「ねる 前に 読みます」の「ねる 前」が 時間だね。図書館は 本を かりる ところだよ。',
     scene:{quiz:[['library','たけしと 本','child','book']], review:[['library','かりる','book'], ['nightRoom','ねる 前','child.book']]}},
    {g:2,s:2,t:'図工で はこを 作ります。まず 紙に 線を 引き、つぎに はさみで 切ります。さいごに のりで はります。',q:'紙に 線を 引いた すぐ あとに する ことは？',a:'はさみで 切る',c:['紙に 線を 引く','のりで はる','はさみを しまう'],e:'「まず」は 線を 引く こと。「つぎに」が、すぐ あとの ことだよ。はるのは さいごだね。',
     scene:{quiz:[['table','線を 引く','ruled'], ['plain','つぎは？','ask']], review:[['table','線を 引く','ruled'], ['table','切る','scissors'], ['table','はる','glue']]}},
    {g:2,s:2,t:'ゆうきは 電車で 動物園へ 行きました。駅からは 歩きました。門で けんを 買ってから、中に 入りました。',q:'門で けんを 買う すぐ 前に した ことは？',a:'駅から 歩いた',c:['電車に のった','中に 入った','動物を 見た'],e:'電車に のったのは 駅に つく 前。駅から 門までは 歩いて、それから けんを 買ったね。',
     scene:{quiz:[['plain','けんを 買う 前は？','ask','ticket']], review:[['plain','電車','train'], ['path','駅から 歩く','child.walk'], ['gate','けん','ticket']]}},
    {g:2,s:2,t:'みほは たねを まき、毎日 水を やりました。やがて めが 出ました。その あと、はが 二まい 開きました。',q:'めが 出た あとに おきた ことは？',a:'はが 二まい 開いた',c:['たねを まいた','はじめて 水を やった','花が さいた'],e:'「その あと、はが 二まい 開きました」と 書いて あるよ。',
     scene:{quiz:[['garden','たねを まく','seed'], ['garden','めが 出る','sprout'], ['garden','そのあと？','ask']], review:[['garden','たね','seed'], ['garden','め','sprout'], ['garden','はが 二まい','leaves']]}},
    {g:2,s:3,t:'学校の 帰りに 雨が ふって きました。ぼくは かさが なかったので、走って 家に 帰りました。',q:'ぼくが 走った わけは？',a:'かさが なかったから',c:['家に かさを とりに 行く ため','学校に かさを とりに もどる ため','雨が やんだから'],e:'学校から 帰る とちゅうで 雨が ふったね。「かさが なかったので」が、走って 帰った わけだよ。',
     scene:{quiz:[['schoolRain','走って 帰る','child.run']], review:[['schoolRain','かさが ない','child.worry'], ['rain','家へ 走る','child.run','house']]}},
    {g:2,s:3,t:'妹は かぜを ひいたので、学校を 休みました。雨が ふりだしたのは、妹が 家で ねて いる ときです。',q:'妹が 学校を 休んだ わけは？',a:'かぜを ひいたから',c:['雨が ふったから','朝ねぼうしたから','かさを わすれたから'],e:'「かぜを ひいたので」の あとに「学校を 休みました」と あるね。雨は、もう 家で ねて いる ときに ふりだしたよ。',
     scene:{quiz:[['room','学校を 休んだ 妹','friend.sleep']], review:[['room','かぜを ひく','friend.sick'], ['room','ねて いる ときに 雨','rainWindow','friend.sleep']]}},
    {g:2,s:3,t:'風が 強く なって、ぼうしが とびそうです。さきは ぼうしを 手で おさえて 歩きました。',q:'さきが ぼうしを おさえた わけは？',a:'風で とびそうだから',c:['風で ぼうしが とんだから','雨で ぼうしが ぬれたから','ぼうしが 目に かかるから'],e:'「とびそう」は、まだ とんで いない という こと。風で とばないように 手で おさえたんだね。',
     scene:{quiz:[['plain','ぼうしを おさえる','friend.holdHat']], review:[['sky','強い 風','wind'], ['sky','おさえる','friend.holdHat']]}},
    {g:2,s:4,t:'ゆいは 図書室で 花の 本を かえし、動物の 本を かりました。家に 帰ってから、それを 弟と 読みました。',q:'「それ」は 何を さして いますか？',a:'動物の 本',c:['花の 本','弟の 本','花と 動物の 本の 二さつ'],e:'花の 本は かえしたね。家に もって 帰ったのは、新しく かりた 動物の 本だよ。',
     scene:{quiz:[['library','図書室','friend'], ['room','弟と 読む','friend','little','ask']], review:[['library','かりる','animalBook'], ['room','それを 読む','friend','animalBook','little']]}},
    {g:2,s:4,t:'ゆいと そうたと けんの 三人で、教室の そうじを します。ゆいは まどを ふき、ほかの 二人は ゆかを はきました。',q:'「ほかの 二人」は だれですか？',a:'そうたと けん',c:['ゆいと けん','ゆいと そうた','けんと 先生'],e:'三人の 名前を ならべよう。まどを ふく ゆいを のぞくと、そうたと けんが のこるね。',
     scene:{quiz:[['classroom','そうじを する 三人','friend','child','peer']], review:[['room','ゆい','window'], ['classroom','ほかの 二人','child','broom','peer']], parallel:true}},
    {g:2,s:4,t:'お母さんが 牛にゅうと お茶を 出しました。弟は 牛にゅうを、わたしは お茶を えらびました。二人は いすに すわりました。',q:'「二人」は だれと だれですか？',a:'弟と わたし',c:['弟と お母さん','わたしと お母さん','お母さんと お父さん'],e:'「二人」の すぐ 前で、のみものを えらんだのは 弟と わたしだよ。出したのは お母さんだね。',
     scene:{quiz:[['table','のみもの','milk','tea']], review:[['table','弟','milk'], ['table','わたし','tea']], parallel:true}},
    {g:2,s:5,t:'ゆうとは なわとびが うまく とべず、下を むいて いました。毎日 れんしゅうして、今日は はじめて 十回 とべました。「できた！」と にっこり しました。',q:'さいごの ゆうとは どんな 気もちですか？',a:'とべるように なって うれしい',c:['まだ とべなくて くやしい','これから とぶのが しんぱい','れんしゅうが おわって ほっと した'],e:'「はじめて 十回 とべました」と「にっこり」から、できて うれしい 気もちが わかるよ。',
     scene:{quiz:[['school','はじめの ゆうと','child.caught']], feelings:['しょんぼり','うれしい'], review:[['school','とべない','child.caught'], ['school','れんしゅう','child.jump'], ['school','「できた！」','child.happy']]}},
    {g:2,s:5,t:'学校の 入口で、まいが「かさを わすれた。雨で ぬれちゃう」と こまって います。りなは かさを まいの ほうに かたむけて「いっしょに 帰ろう」と 言いました。',q:'りなが かさを まいの ほうに かたむけたのは なぜだと 考えられますか？',a:'まいが ぬれないように したいから',c:['まいの かさを かりたいから','まいに 一人で 先に 帰って ほしいから','まいと 雨が やむまで まちたいから'],e:'まいは「ぬれちゃう」と こまって いたね。かさを まいの ほうに むけて「いっしょに」と 言ったのは、二人で 入れるように する ためだね。',
     scene:{quiz:[['schoolRain','まい（左）と りな（右）','sharedUmbrella']], review:[['schoolRain','こまった まい','friend.worry'], ['schoolRain','「いっしょに 帰ろう」','sharedUmbrella']]}},
    {g:2,s:5,t:'図書室では、まず 読みたい 本を えらびます。つぎに カードと 本を 先生に わたします。先生が たしかめたら、かりられます。',q:'この 文で いちばん つたえたい ことは？',a:'図書室で 本を かりる じゅんじょ',c:['図書室で 読む 本の えらび方','先生が カードを 作る じゅんじょ','図書室に 本を かえす やり方'],e:'「えらぶ」だけで おわらず、カードを わたして 本を かりる ところまで 書いて あるね。文ぜんたいに あう ものを えらぼう。',
     scene:{quiz:[['library','図書室で','child','book']], review:[['library','えらぶ','child','book'], ['library','わたす','book','card'], ['library','たしかめる','adult.book']]}},
    {g:2,s:1,t:'学校の にわに、白い 花と 赤い 花が さきました。白い 花に ちょうが とまりました。',q:'ちょうが とまった 花の 色は？',a:'白',c:['赤','青','きいろ'],e:'二つめの 文の「白い 花に」が とまった ところだよ。',
     scene:{quiz:[['garden','白い 花と 赤い 花','whiteFlower','flower']], review:[['garden','ちょうが とまる','butterflyFlower','flower']]}},
    {g:2,s:2,t:'手を あらい、タオルで ふいてから、おにぎりを 食べました。',q:'手を あらった すぐ あとは？',a:'タオルで ふいた',c:['手を あらった','おにぎりを 食べた','タオルを あらった'],e:'「手を あらい」の つづきは「タオルで ふいて」だね。おにぎりを 食べたのは ふいた あとだよ。',
     scene:{quiz:[['room','手を あらう','wash'], ['plain','すぐ あと？','ask']], review:[['room','あらう','wash'], ['room','ふく','towel'], ['table','食べる','🍙']]}},
    {g:2,s:3,t:'「あしたは 朝 早く 出かけるよ」と お父さんが 言いました。そこで、りくは 夜の うちに もちものを そろえました。',q:'夜に もちものを そろえた わけは？',a:'朝 早く 出かけるから',c:['夜の うちに 出かけるから','朝 早く 帰って くるから','夜に もちものを つかうから'],e:'「そこで」の まえの「あしたは 朝 早く 出かけるよ」が てがかり。夜の うちに そろえると、朝 すぐに 出かけられるね。',
     scene:{quiz:[['nightRoom','夜の したく','child','bag']], review:[['nightRoom','したく','child','bag'], ['sun','朝 早く','child.walk']]}},
    {g:2,s:3,t:'ゆなは、ねて いる こねこの そばで 足を とめました。「まだ ねかせて あげよう」と、しずかに 歩きました。',q:'しずかに 歩いた わけは？',a:'こねこを おこさない ため',c:['こねこを ねかしつける ため','こねこを さがす ため','こねこを おこす ため'],e:'こねこは もう ねて いるね。「まだ ねかせて あげよう」と 思って、おこさないように 歩いたよ。',
     scene:{quiz:[['room','しずかに 歩く','friend.walk']], review:[['room','ねむる こねこ','napCat'], ['room','おこさずに','friend.walk','napCat']]}},
    {g:2,s:4,t:'わたしは 大きな 木の 下の いすと、花だんの そばの いすを 見つけました。木の 下に すわりました。そこは すずしくて、風が ふいて いました。',q:'「そこ」は どこ？',a:'大きな 木の 下',c:['花だんの そば','二つの いすの あいだ','花だんの 中'],e:'いすは 二つ あったね。「そこ」の すぐ 前の 文で、すわった ほうは「木の 下」だと わかるよ。',
     scene:{quiz:[['plain','すずしいのは どこ？','child','wind']], review:[['grass','大きな 木の 下','treeChild']]}},
    {g:2,s:4,t:'兄は 青い 車と 赤い 車の おもちゃを もって いました。兄は 赤い ほうを くれました。わたしは それを つくえの 上に おきました。',q:'「それ」は 何？',a:'赤い 車の おもちゃ',c:['青い 車の おもちゃ','赤と 青の 車の おもちゃ','赤い 車の おもちゃの はこ'],e:'兄が くれたのは「赤い ほう」だね。つくえの 上に おいた「それ」は、もらった 赤い 車の おもちゃだよ。',
     scene:{quiz:[['plain','兄からの おくりもの','older','child','ask']], review:[['plain','兄が くれる','older','redToyCar'], ['table','つくえに おく','redToyCar']]}},
    {g:2,s:5,t:'あさがおの めが なかなか 出ません。朝、小さな めを 見つけた そらは「やっと 出たよ」と にっこり しました。',q:'そのときの そらの 気もちは？',a:'まって いた めが 出て うれしい',c:['まだ めが 出なくて しんぱいだ','花が さいて うれしい','めが 小さくて がっかりした'],e:'「やっと」から、ずっと まって いたと わかるね。「にっこり」したのは 花が さいた ときでは なく、めを 見つけた ときだよ。',
     scene:{quiz:[['garden','あさがおを まつ','child','soil']], feelings:['まちどおしい','うれしい'], review:[['garden','まだかな','child.worry','soil'], ['garden','「やっと出たよ」','child.smile','sprout']]}},
    {g:2,s:5,t:'けんは 一人で はこを はこんで いました。「重いなあ」と 言うと、友だちが はこの はんたいがわを もちました。「かるく なったよ」と けんが 言いました。',q:'けんが「かるく なったよ」と 言ったのは なぜ？',a:'二人で もったから',c:['友だちが 一人で もったから','はこの 中を からに したから','けんが はこを おいたから'],e:'友だちは「はこの はんたいがわ」を もったね。けんも もって いるから、一人から 二人に かわったよ。',
     scene:{quiz:[['plain','はじめの けん','child','box']], review:[['plain','一人で','child.box'], ['plain','いっしょに','carry']]}},
    {g:2,s:5,t:'あしたは えん足です。雨なら えん足は ちゅうしです。雨の 音を 聞きながら、あおいは おべんとうの はこを 出し、「どうか あしたは」と 空を 見ました。',q:'あおいが ねがって いるのは？',a:'あしたは はれて ほしい',c:['雨が ふって えん足が ちゅうしに なって ほしい','えん足が 今日に なって ほしい','あしたも 今と 同じ 天気が いい'],e:'雨なら えん足は ちゅうしだね。おべんとうの したくを して 空を 見たから、雨が やんで ほしいと 考えられるよ。',
     scene:{quiz:[['room','えん足の 前の日','rainWindow','friend.lunch']], review:[['room','雨の 音','rainWindow'], ['room','「どうか あしたは」','rainWindow','friend.lunch']]}},
    {g:2,s:1,t:'町の お店で、まりは 赤い りんごを、弟は 青い りんごを えらびました。',q:'青い りんごを えらんだのは？',a:'弟',c:['まり','お店の 人','二人とも'],e:'「青い りんごを」の すぐ 前に「弟は」と あるね。',
     scene:{quiz:[['plain','お店の りんご','apple','greenApple']], review:[['plain','まり','friend','apple'], ['plain','弟','little','greenApple']], parallel:true}},
    {g:2,s:1,t:'本を かえす ときは、入口の よこに ある はこに 入れます。',q:'本を かえす はこは どこに ある？',a:'入口の よこ',c:['まどの 下','本だなの 上','いすの よこ'],e:'はこの ばしょを あらわす「入口の よこに」を 見つけよう。',
     scene:{quiz:[['plain','本を かえす はこ','book','box','ask']], review:[['room','入口の よこ','door','returnBox']]}},
    {g:2,s:1,t:'りくが「何を する？」と 聞きました。まいは「おにごっこ」と こたえました。',q:'まいが したい あそびは？',a:'おにごっこ',c:['なわとび','かくれんぼ','あやとり'],e:'まいが こたえた「 」の 中に あそびの 名前が あるよ。',
     scene:{quiz:[['plain','「何をして あそぶ？」','child.talk','friend']], review:[['plain','りくが 聞く','child.talk'], ['plain','おにごっこ','friend.run','child.run']]}},
    {g:2,s:1,t:'花の たねを 土に まきました。ふくろには、まいた 日を 書いて とって おきました。',q:'ふくろに 書いたのは？',a:'たねを まいた 日',c:['たねを 買った 日','花が さいた 日','たねの 数'],e:'「まいた 日を 書いて」と あるね。何を まいたかは、はじめの 文の「花の たね」で わかるよ。',
     scene:{quiz:[['garden','たねを まく','seed'], ['plain','ふくろに？','bag']], review:[['garden','たねを まく','seed'], ['table','まいた 日','packet']]}},
    {g:2,s:2,t:'まず、色紙を 四つに おります。次に、かどを まるく 切ります。さいごに、紙を そっと ひらきます。',q:'紙を ひらく すぐ 前に する ことは？',a:'かどを 切る',c:['四つに おる','紙を ひらく','紙を まるく おる'],e:'「まず」「次に」「さいごに」を たどろう。ひらく 一つ 前は「次に」の ところだよ。',
     scene:{quiz:[['table','色紙を おる','fold'], ['plain','つぎは？','ask']], review:[['table','おる','quarter'], ['table','かどを 切る','roundCut'], ['table','ひらく','cutout']]}},
    {g:2,s:2,t:'月曜日に 木の えだに 小さな つぼみを 見つけました。水曜日に 赤い 色が 見え、金曜日に 花が さきました。',q:'赤い 色が 見えた あとに おきた ことは？',a:'花が さいた',c:['つぼみを 見つけた','つぼみの 色が 赤く なった','花が ちった'],e:'赤い 色が 見えたのは 水曜日。あとの 金曜日に 花が さいたね。つぼみを 見つけた 月曜日は その 前だよ。',
     scene:{quiz:[['yard','月よう日','bud'], ['yard','水よう日','redBud'], ['yard','金よう日','ask']], review:[['yard','月よう日','bud'], ['yard','水よう日','redBud'], ['yard','金よう日','flower']]}},
    {g:2,s:2,t:'先生が 手を 上げると、みんなが 立ちました。ピアノの 音を 聞いてから、うたいました。',q:'みんなが 立った すぐ あとは？',a:'ピアノの 音を 聞いた',c:['先生が 手を 上げた','いすから 立った','うたいはじめた'],e:'立つ、音を 聞く、うたうの じゅんだよ。「聞いてから」が 手がかりだね。',
     scene:{quiz:[['classroom','先生が 手を 上げる','adult.wave']], review:[['classroom','立つ','child','friend'], ['classroom','音を 聞く','piano'], ['classroom','うたう','child.sing']]}},
    {g:2,s:2,t:'ゆきは 公園で 友だちと わかれました。つぎに パンを 買い、家に 帰りました。',q:'ゆきが はじめに した ことは？',a:'友だちと わかれた',c:['パンを 買った','家に 帰った','パンを 食べた'],e:'一つめの 文を 読もう。友だちと わかれてから、パンを 買ったね。',
     scene:{quiz:[['plain','家に 帰る 前は？','friend','ask']], review:[['park','わかれる','friend.wave','child'], ['plain','パンを 買う','🍞'], ['yard','家へ','friend.walk']]}},
    {g:2,s:3,t:'かめの 水が よごれて きたので、まことは 水を かえました。かめが 休めるように 石も おきました。',q:'水を かえた わけは？',a:'水が よごれたから',c:['かめが 休めるように する ため','水が へったから','石が よごれたから'],e:'水を かえた わけは「ので」の 前に あるよ。石を おいた わけとは 分けて 読もう。',
     scene:{quiz:[['water','かめと 水','turtle']], review:[['muddy','よごれた 水','turtle'], ['water','水を かえる','turtle','stone']]}},
    {g:2,s:3,t:'「小さい 子にも よく 見えるように しよう」と さきが 言いました。みんなで 絵を 少し 下に はりなおしました。',q:'絵を 下に はったのは なぜ？',a:'小さい 子にも 見せたいから',c:['小さい 絵に はりかえたいから','小さい 子に 絵を かいて ほしいから','絵の 上に もう 一まい はりたいから'],e:'さきは「小さい 子にも よく 見えるように」と 言ったね。絵を 下に うつすと、小さい 子も 見やすく なるよ。',
     scene:{quiz:[['room','絵を はりなおす','wallArt']], review:[['room','高い ところ','highArt'], ['room','少し 下へ','lowArt']]}},
    {g:2,s:3,t:'外は 明るいのに、へやは くらいです。カーテンを あけると 日の 光が 入り、へやが 明るく なりました。',q:'へやが 明るく なった わけは？',a:'日の 光が 入ったから',c:['電気を つけたから','外が 明るく なったから','カーテンを しめたから'],e:'外は はじめから 明るかったね。カーテンを あけて「日の 光が 入り」、へやの 中も 明るく なったよ。',
     scene:{quiz:[['dimRoom','くらい へや','curtains'], ['room','あけると？','ask']], review:[['dimRoom','しめた カーテン','curtains'], ['room','あけると 日の 光','windowSun']]}},
    {g:2,s:3,t:'犬は 名前を よばれても きません。よく 見ると、ひもが 木に からまって うごけずに いました。',q:'犬が こられなかったのは なぜ？',a:'ひもが 木に からまったから',c:['名前が 聞こえなかったから','木の 下で ねて いたから','ひもを 木に むすんで あったから'],e:'「よく 見ると」の あとの 文に、ひもが 木に からまって うごけなかったと あるね。',
     scene:{quiz:[['grass','よんでも 来ない 犬','dog']], review:[['grass','木に からまった ひも','tiedDog']]}},
    {g:2,s:4,t:'学校の 門の そばに 大きな 石が あります。「そこで まって いてね」と 兄が 言いました。',q:'「そこ」は どこ？',a:'門の そばの 大きな 石の ところ',c:['門から はなれた 石の ところ','教室の そばの 大きな 石の ところ','学校の 門を 入った 教室の 前'],e:'「そこ」の 前に 出て くる ばしょを さがそう。門の そばの 大きな 石の ところだね。',
     scene:{quiz:[['plain','兄「そこで まっていてね」','older.talk','child']], review:[['gate','学校の 門の そばの 石','stone']]}},
    {g:2,s:4,t:'みきは きのう、ねこの 絵を かきました。今日は その 絵に、青い リボンを かきたしました。',q:'「その 絵」は どの 絵？',a:'きのう かいた ねこの 絵',c:['きのう かいた リボンの 絵','今日 かいた ねこの 絵','今日 かいた リボンの 絵'],e:'「その 絵」は、前の 文で みきが かいた ねこの 絵。今日 かきたしたのは 青い リボンだけだね。',
     scene:{quiz:[['table','青い リボンを どの 絵に？','blueRibbon','ask']], review:[['table','きのう','catPaper'], ['table','きょう','catRibbon']]}},
    {g:2,s:4,t:'一つの はこには 赤い 玉が、もう 一つには 白い 玉が 入って います。白い 玉だけを 出し、それを おさらに のせます。',q:'「それ」は 何を さす？',a:'白い 玉',c:['赤い 玉','二つの はこ','赤い 玉と 白い 玉'],e:'「それ」の すぐ 前で、出したのは「白い 玉だけ」だね。',
     scene:{quiz:[['table','二つの はこ','redMarbleBox','whiteMarbleBox']], review:[['table','白い 玉','whiteBall'], ['table','おさらへ','ballPlate']]}},
    {g:2,s:4,t:'あきと けいが 先に 来ました。すこし おくれて ゆうが 来て、二人に「おまたせ」と 言いました。',q:'「二人」は だれと だれ？',a:'あきと けい',c:['けいと ゆう','ゆうと あき','ゆうと 先生'],e:'声を かけたのは ゆうだね。声を かけられたのは 先に 来た あきと けいだよ。',
     scene:{quiz:[['plain','「おまたせ」と ゆう','peer.talk']], review:[['plain','あきと けい','friend','child'], ['plain','ゆうが 来る','peer.walk']]}},
    {g:2,s:5,t:'「ぼくの ばんだ」と 立った そうたの 手は ふるえて いました。読みおわって 大きな はくしゅを 聞くと、ほっと して すわりました。',q:'そうたの 気もちは どう かわった？',a:'どきどきから あんしんへ',c:['あんしんから どきどきへ','はじめから ずっと どきどき','はじめから ずっと あんしん'],e:'はじめの「手は ふるえて」からは どきどきが、はくしゅの あとの「ほっと して」からは あんしんが つたわるね。',
     scene:{quiz:[['classroom','そうたの ばん','child.paper']], feelings:['どきどき','あんしん'], review:[['classroom','手が ふるえる','child.shake'], ['classroom','はくしゅ','clap'], ['classroom','すわる','child.relief']]}},
    {g:2,s:5,t:'「せが とどかないなあ」と 妹が 本だなを 見て います。兄は いちばん 上の 本を とり、「はい」と 妹に わたしました。',q:'兄が 本を とったのは なぜだと 考えられる？',a:'妹が とれずに こまって いたから',c:['自分で 読みたかったから','本を かたづけたかったから','妹に 本を かえす ため'],e:'妹の「とどかない」と、兄が 妹に 本を わたした ことを つなげて 読もう。',
     scene:{quiz:[['library','兄と 妹と 本だな','older','little']], review:[['room','とどかない','reach'], ['room','兄が わたす','older','book','little']]}},
    {g:2,s:5,t:'あそんだ あとの なわは、まるく まとめます。ボールは 大きな かごに 入れます。さいごに、わすれものが ないか 見ます。',q:'この 文に いちばん あう だいは？',a:'あそんだ あとの かたづけ',c:['なわを まるく まとめる やり方','ボールの かたづけ方','あそぶ 前の もちものの たしかめ方'],e:'なわを まとめる、ボールを しまう、わすれものを しらべる。三つとも あそんだ あとの かたづけだね。',
     scene:{quiz:[['grass','あそんだ あと','rope','ball']], review:[['plain','まとめる','coil'], ['plain','かごへ','basketBall'], ['plain','たしかめる','child']]}},
    {g:2,s:5,t:'はじめは、水に つけた まめの かわに しわが できました。つぎの 日は、まめが ふくらみ、しわが なくなりました。',q:'この 文から わかる ことは？',a:'まめに しわが できて、きえた',c:['まめの しわが きえてから、また できた','まめが ふくらんでも、しわが のこった','まめの かわには しわが できなかった'],e:'はじめの「しわが できました」と つぎの 日の「しわが なくなりました」を くらべて みよう。',
     scene:{quiz:[['water','水に つけた まめ','bean']], review:[['water','はじめ','wrinkle'], ['water','つぎの 日','plump']]}},
    {g:3,s:1,t:'図書館で 本を かりるには、カードが いります。カードは うけつけで 作ります。',q:'カードを 作れる ばしょは？',a:'うけつけ',c:['本だなの 前','本を かえす はこの そば','本を 読む へや'],e:'「カードは」の あとに「うけつけで」と、作る ばしょが 書いて あるね。',
     scene:{quiz:[['library','本と カード','book','card','ask']], review:[['library','うけつけで 作る','adult','card']]}},
    {g:3,s:1,t:'学校で ひまわりを 育てました。春に たねを まくと、夏に 大きな 花が さきました。',q:'学校の ひまわりが さいた きせつは？',a:'夏',c:['春','秋','冬'],e:'春に したのは たねまき。花が さいたのは「夏に」と あるね。',
     scene:{quiz:[['sky','ひまわりが さく きせつは？','sunflower']], review:[['sun','夏の ひまわり','sunflower']]}},
    {g:3,s:2,t:'ペンギンは 鳥の なかまですが、空を とぶ ことは できません。そのかわり、海の 中を じょうずに およぎます。',q:'ペンギンが じょうずに できる ことは？',a:'およぐ こと',c:['空を とぶ こと','水の 上を 走る こと','海で 魚を とる こと'],e:'「そのかわり」の あとに「じょうずに およぎます」と あるね。空を とぶ ことは できないと 書いて あるよ。',
     scene:{quiz:[['plain','ペンギンの とくいな こと','penguin','ask']], review:[['sea','海の 中を およぐ','swimPenguin']]}},
    {g:3,s:2,t:'あすかは 朝 六時に おきて、なわとびを 五十回 とびます。朝ごはんを 食べてから、犬と さんぽを します。',q:'あすかが 朝ごはんの 前に する ことは？',a:'なわとび',c:['さんぽ','べんきょう','そうじ'],e:'なわとび、朝ごはん、さんぽの じゅんだね。朝ごはんより 前なのは なわとびだよ。',
     scene:{quiz:[['plain','おきる','child'], ['plain','朝ごはん前','ask'], ['table','朝ごはん','🍚']], review:[['room','六時','child'], ['grass','なわとび','child.jump'], ['table','朝ごはん','🍚']]}},
    {g:3,s:2,t:'カブトムシは 夜に なると 木に あつまり、木の しるを なめます。昼の あいだは 土の 中で 休んで います。',q:'カブトムシが 昼に いる ばしょは？',a:'土の 中',c:['木の 上','木の かわの あいだ','木の えだの 先'],e:'「昼の あいだは」の つづきが「土の 中で 休んで います」だね。木に あつまるのは 夜だよ。',
     scene:{quiz:[['dark','夜','beetleTree'], ['plain','昼は？','ask']], review:[['dark','夜の 木','beetleTree'], ['soil','昼の 土の 中','beetle']]}},
    {g:3,s:1,t:'町の 図書館は 火曜日から 日曜日まで 開いています。月曜日は 休みです。',q:'図書館が 休みの 曜日は？',a:'月曜日',c:['火曜日','土曜日','日曜日'],e:'「月曜日は 休みです」と 書いて あるよ。',
     scene:{quiz:[['library','図書館の お休みは？','calendar','ask']], review:[['plain','月よう日','closed'], ['library','火〜日よう日','book']], parallel:true}},
    {g:3,s:5,t:'植物の 根には、水や 養分を 取り入れる はたらきと、からだを 支える はたらきがあります。',q:'根の はたらきでは ない ものは？',a:'花を さかせる',c:['水を 取り入れる','養分を 取り入れる','からだを 支える'],e:'本文には、水や 養分を 取り入れ、からだを 支えると あるよ。',
     scene:{quiz:[['garden','植物と 根','roots']], review:[['garden','水や 養分','rootsWater'], ['garden','ささえる','roots']], parallel:true}},
    {g:3,s:3,t:'学校では 紙を へらすため、使い終わった プリントの うらも メモに 使っています。',q:'プリントの うらを 使う 目的は？',a:'紙を へらすため',c:['プリントを 読みやすく するため','メモの 数を へらすため','書いた メモを なくさないため'],e:'「紙を へらすため」と あるね。プリントの うらに メモを 書けば、新しい 紙を 使わずに すむよ。',
     scene:{quiz:[['table','プリントの うら','paper','pencil']], review:[['table','使った 紙','ruled'], ['table','うらに メモ','memo']]}},
    {g:3,s:2,t:'雨が 強く なったので、遠足は 金曜日から 月曜日に かわりました。',q:'遠足は いつに かわった？',a:'月曜日',c:['木曜日','金曜日','日曜日'],e:'「金曜日から 月曜日に かわりました」と あるよ。',
     scene:{quiz:[['rain','金よう日の 遠足','bag'], ['plain','いつに？','ask']], review:[['rain','金よう日','bag'], ['plain','月よう日','bag']]}},
    {g:3,s:2,t:'海の 水の 一部は、水じょう気に なって 空へ 上がります。高い ところで 冷えて 小さな 水の つぶに なり、それが たくさん 集まると 雲が できます。',q:'小さな 水の つぶが 空で 集まって できた ものは？',a:'雲',c:['海の 水','水じょう気','雨の つぶ'],e:'水じょう気が 冷えると 小さな 水の つぶに なるね。その つぶが「たくさん 集まると 雲が できます」と あるよ。',
     scene:{quiz:[['sea','海と 太陽','sun'], ['sky','水じょう気の あと','ask']], review:[['sea','海の 水','sun'], ['sky','水じょう気','vapour'], ['sky','雲','cloud']]}},
    {g:3,s:3,t:'アリは なかまと においで 話を します。えさを 見つけると、においの みちを 作って なかまに 知らせます。',q:'アリが なかまに 知らせる やりかたは？',a:'においの みち',c:['えさを ならべた みち','あしで つけた あと','なかまを よぶ 音'],e:'「においの みちを 作って」の あとに「なかまに 知らせます」と あるね。知らせるのに 使うのは においだよ。',
     scene:{quiz:[['grass','えさを 見つけた アリ','ant','crumb']], review:[['grass','においの みち','trail']]}},
    {g:3,s:2,t:'牛にゅうから バターや チーズが 作られます。どちらも 牛にゅうの あぶらや えいようを あつめた 食べ物です。',q:'バターや チーズの もとに なる ものは？',a:'牛にゅう',c:['たまご','だいず','こむぎ'],e:'「牛にゅうから バターや チーズが 作られます」と あるよ。',
     scene:{quiz:[['plain','何から？','ask'], ['table','バターと チーズ','butter','cheese']], review:[['table','牛にゅう','milk'], ['table','バターと チーズ','butter','cheese']]}},
    {g:3,s:3,t:'雪の 多い 町で、やねの かたむきが 急な 家を 見ました。やねの 雪が しぜんに すべり落ちるように くふうして あります。',q:'やねの かたむきを 急に する わけは？',a:'雪を すべり落とすため',c:['やねに 雪を ためるため','雪を はやく とかすため','雪を 風で とばすため'],e:'「雪が しぜんに すべり落ちるように」と 目てきが 書いて あるよ。',
     scene:{quiz:[['snow','雪の おおい 土地の 家','steepHouse']], review:[['snow','急な やね','steepHouse'], ['snow','すべり落ちる','slidingSnow']]}},
    {g:3,s:1,t:'こん虫の からだは 頭・むね・はらの 三つに 分かれて います。あしは むねから 六本 出て います。',q:'こん虫の あしは 何本？',a:'六本',c:['三本','八本','九本'],e:'「三つ」は 頭・むね・はらの 数だね。「あしは」で はじまる 文には「むねから 六本」と あるよ。',
     scene:{quiz:[['plain','頭・むね・はら','insectBody']], review:[['plain','むねから あしが 六本','insect']]}},
    {g:3,s:4,t:'ゆうかは 三時に 出発して、四十分 歩いて じんじゃに つきました。帰りは バスに のりました。',q:'じんじゃに ついた 時こくは？',a:'三時四十分',c:['三時','三時二十分','四時四十分'],e:'三時は 出発した 時こくだね。そこから 四十分 すすむと 三時四十分。バスに のったのは 帰りだよ。',
     scene:{quiz:[['path','三時に 出発','friend.walk'], ['plain','到着は？','ask']], review:[['path','三時','friend.walk'], ['path','四十分 歩く','friend.walk'], ['plain','三時四十分','shrine']]}},
    {g:3,s:5,t:'同じ たねを 使って 調べました。水、空気、ちょうどよい あたたかさの どれかが かけると、めは 出ません。三つが そろうと、ひりょうが なくても めが 出ました。',q:'この たねから めが 出るとき、なくても よいと わかったのは？',a:'ひりょう',c:['水','空気','ちょうどよい あたたかさ'],e:'水、空気、あたたかさは どれも 必要だね。三つを そろえた とき、ひりょうは なくても めが 出たよ。',
     scene:{quiz:[['garden','たねから めが 出るには？','seed','sprout']], review:[['plain','水','drop'], ['plain','空気','wind'], ['plain','あたたかさ','sun']], parallel:true}},
    {g:3,s:3,t:'図書室の 本だなに、大きな 字で 本の なかまを 書いた 紙を はりました。読みたい 本を すぐ 見つけられるように するためです。',q:'紙を はった 目的は？',a:'本を さがしやすく する',c:['本を 大きさの じゅんに ならべる','本の かり方を 知らせる','本だなに ある 本の 数を 知らせる'],e:'「すぐ 見つけられるように」が 目的だね。本の なかまが わかると、どの 本だなを さがせば よいか わかるよ。',
     scene:{quiz:[['library','本だなに はった 紙','notice']], review:[['library','本の なかま','notice'], ['library','本を 見つける','child.book']]}},
    {g:3,s:3,t:'公園に ごみが 落ちて いたので、みんなで ひろいました。すると、道が きれいに なりました。',q:'道が きれいに なった わけは？',a:'ごみを ひろったから',c:['道を 水で あらったから','風が ごみを とばしたから','ごみを すてる 人が へったから'],e:'「すると」の 前に「みんなで ひろいました」と あるね。ごみを ひろった あと、道が きれいに なったよ。',
     scene:{quiz:[['park','きれいに なった 道']], review:[['park','ごみ','can','paper'], ['park','ひろう','child','bag'], ['park','きれいな 道']]}},
    {g:3,s:4,t:'水の 入った コップと、空の コップを 一つずつ 用意しました。先に 書いた ほうに だけ 氷を 入れました。',q:'氷を 入れたのは どちら？',a:'水が 入って いた ほう',c:['空の コップ','どちらにも 入れた','どちらにも 入れなかった'],e:'「先に 書いた ほう」は、文に 出て くる じゅんに もどって さがそう。水の 入った コップが 先だね。',
     scene:{quiz:[['table','二つの コップ','cup','emptyCup']], review:[['table','前の ほう','cup'], ['table','氷を 入れる','iceCup']]}},
    {g:3,s:4,t:'ななは 青い 紙を おり、赤い 紙を 切りました。切った ほうを 弟に わたしました。',q:'弟が もらった 紙は？',a:'赤い 紙',c:['青い 紙','赤と 青の 紙','どちらの 紙も もらって いない'],e:'弟に わたしたのは 切った 紙だね。何色を 切ったか、前の 文で たしかめよう。',
     scene:{quiz:[['table','ななの 紙','bluePaper','redPaper']], review:[['table','おる','blueFold'], ['table','切って わたす','redCut']], parallel:true}},
    {g:3,s:4,t:'雨なら 体育館で、はれなら 校庭で あそびます。朝は はれて いましたが、今は 雨です。',q:'今 あそぶ ばしょは？',a:'体育館',c:['校庭','教室','図書室'],e:'今は 雨だね。はじめの 文の「雨なら」に つづく ばしょを 読もう。',
     scene:{quiz:[['sun','朝'], ['rain','今は どこ？','ask']], review:[['school','はれは 校庭'], ['gym','雨は 体育館']]}},
    {g:3,s:4,t:'バスは 東口を 出て、学校の 前を 通り、西口に つきます。帰りは 同じ 道を ぎゃくに 走ります。',q:'帰りに 西口の つぎに 通るのは？',a:'学校の 前',c:['東口','西口','学校の うら'],e:'行きは 東口、学校の 前、西口。帰りは ぎゃくに、西口、学校の 前、東口の じゅんだよ。',
     scene:{quiz:[['plain','西口から のる','bus'], ['plain','つぎは？','ask']], review:[['plain','西口','bus'], ['school','学校の 前','bus'], ['plain','東口','bus']]}},
    {g:3,s:5,t:'れいは 何度も せりふを れんしゅうしました。本番の 前、手が ふるえましたが、友だちの えがおが 見えると、声が 出ました。',q:'声が 出た きっかけは？',a:'友だちの えがお',c:['せりふを れんしゅうした こと','自分の 手が ふるえた こと','本番の 時間に なった こと'],e:'「見えると」の 前と あとを 読もう。友だちの えがおを 見た あとに 声が 出たね。',
     scene:{quiz:[['classroom','本番の 前の れい','child.shake']], feelings:['どきどき','ゆうきが 出た'], review:[['classroom','手が ふるえる','child.shake'], ['classroom','友だち','peer.smile'], ['classroom','声が 出る','child.talk']]}},
    {g:3,s:5,t:'花だんで「この 花は 何だろう」と 聞く 子が いました。花に 名前を 書いた ふだを つけました。その 日から、ふだを 見て「これは すみれだね」と 言う 子が ふえました。',q:'この 文の 内容に あう ものは？',a:'ふだを 見て 花の 名前が わかった',c:['ふだを つける 前から 花の 名前を 知って いた','ふだで 花の さく 日が わかった','花の 色を 見て 名前を 決めた'],e:'ふだに 書いたのは 花の 名前だね。名前を よぶ 子が ふえた ことと つなげよう。',
     scene:{quiz:[['yard','花だん','flower','whiteFlower']], review:[['yard','ふだを つける','plantTag'], ['yard','名前を よぶ','friend.talk','plantTag']]}},
    {g:3,s:5,t:'日なたの 雪は とけました。木の 下の 雪は まだ のこって います。二つの ばしょで 雪の とけ方が ちがいました。',q:'この 文で くらべた ものは？',a:'ばしょに よる 雪の とけ方',c:['日なたと 木の 下の 雪の 色','朝と 昼の 雪の とけ方','木の 高さに よる 雪の りょう'],e:'日なたと 木の 下が 出て くるね。どちらの ばしょでも 雪の とけ方を 見て いるよ。',
     scene:{quiz:[['snow','二つの ばしょ','tree']], review:[['sun','日なた','puddle'], ['grass','木の 下','treeSnow']], parallel:true}},
    {g:3,s:5,t:'パンを 小さく 切って、お客さんに 食べて もらいました。「少し あまいね」という 声が 多かったので、店の 人は 次の 日の パンに 入れる さとうを へらしました。',q:'文から わかる 店の 人の くふうは？',a:'いけんを 聞いて 味を かえた',c:['いけんを 聞いて パンの 数を へらした','あまさを へらす ために 小さく 切った','さとうを へらしてから いけんを 聞いた'],e:'小さく 切ったのは 食べて もらう ため。「少し あまいね」と 聞いた あとに さとうを へらしたから、味に いけんを 生かしたと わかるね。',
     scene:{quiz:[['table','お店の パン','🍞']], review:[['table','小さく 切る','breadSlice'], ['plain','いけんを 聞く','adult','child.talk'], ['table','あまさを へらす','🍞']]}},
    {g:3,s:1,t:'町の 図書館では、土曜日の 朝に 絵本を 読む 会を 開きます。会に 出る 人は、二階の 大きな へやに 集まります。',q:'絵本を 読む 会が あるのは いつ？',a:'土曜日の 朝',c:['土曜日の 夕方','日曜日の 朝','日曜日の 夕方'],e:'はじめの 文で「土曜日の 朝に」と、曜日と 時間の 両方を たしかめよう。',
     scene:{quiz:[['library','絵本を 読む 会','adult.book','little']], review:[['library','土曜日の 朝','adult.book','little']]}},
    {g:3,s:1,t:'池の まわりを 歩きました。水の 上には 白い 花が 三つ さいて いました。岸の 草には 小さな 虫が いました。',q:'白い 花が さいて いた ばしょは？',a:'水の 上',c:['岸の 草の 中','水の 中','池の まわりの 道'],e:'「白い 花が」の 前に「水の 上には」と あるね。岸の 草に いたのは 小さな 虫だよ。',
     scene:{quiz:[['plain','白い 花は どこに？','whiteFlower','ask']], review:[['pond','水の 上','waterFlowers'], ['grass','岸の 草','insect']], parallel:true}},
    {g:3,s:1,t:'「この 町で いちばん 古い 建物は 何ですか」と たずねると、町の 人は「川の そばの お寺です」と こたえました。',q:'町の 人が 教えて くれた 建物は？',a:'川の そばの お寺',c:['山の 上の お寺','川の そばの 学校','山の 上の 学校'],e:'町の 人が こたえた あとの「 」を 読もう。ばしょと 建物の 名前が わかるよ。',
     scene:{quiz:[['plain','町の 人に たずねる','child.talk','adult']], review:[['river','川の そばの お寺','temple']]}},
    {g:3,s:1,t:'紙の かざぐるまを 作る 会では、色紙と ぼうを くばります。はさみは 自分で 持って きて ください。',q:'自分で 用意する ものは？',a:'はさみ',c:['色紙','ぼう','色紙と ぼう'],e:'「自分で 持って きて ください」の 前に「はさみは」と あるね。色紙と ぼうは 会で くばるよ。',
     scene:{quiz:[['table','かざぐるまを 作る 会','pinwheel']], review:[['table','くばる','colorPaper','stick'], ['table','持ってくる','scissors']], parallel:true}},
    {g:3,s:2,t:'この 店では、朝は パンを やき、昼は サンドイッチを 作ります。夕方には、次の 日に 使う 小麦こを はかります。',q:'昼に 店の 人が する ことは？',a:'サンドイッチを 作る',c:['パンを やく','小麦こを はかる','次の 日の パンを やく'],e:'「昼は」の あとに「サンドイッチを 作ります」と あるね。パンを やくのは 朝、小麦こを はかるのは 夕方だよ。',
     scene:{quiz:[['table','朝は パン','🍞'], ['table','昼は？','ask']], review:[['table','朝','🍞'], ['table','昼','sandwich'], ['table','夕方','flour']]}},
    {g:3,s:2,t:'白い 紙に ろうそくで 絵を かくと、絵は ほとんど 見えません。上から 青い 色を ぬると、絵が 白く うかび上がりました。',q:'青い 色を ぬった あと、絵は どう 見えた？',a:'白く うかび上がった',c:['青く うかび上がった','ほとんど 見えない ままだった','青い 色で かくれて しまった'],e:'「ほとんど 見えません」は 色を ぬる 前の こと。ぬった 色は 青でも、うかび上がった 絵は 白だね。',
     scene:{quiz:[['table','白い 紙に かく','candle','paper']], review:[['table','ろうそく','candle'], ['table','青を ぬる','brushPaint'], ['table','白い 絵','wax']]}},
    {g:3,s:2,t:'公園の 地図を 作ります。はじめに 道を かきます。木や 花だんの ばしょを 書きこんだ あと、さいごに 方角を 書きます。',q:'道を かいてから 方角を 書くまでに する ことは？',a:'木や 花だんの ばしょを 書く',c:['道の ばしょを かきこむ','木や 花だんの 名前を 書く','道の 方角を 書きこむ'],e:'はじめの 道と、さいごの 方角の あいだを 読もう。「木や 花だんの ばしょを 書きこんだ あと」と あるね。',
     scene:{quiz:[['table','道を かく','roadMap'], ['table','次は？','ask'], ['table','方角','compass']], review:[['table','道','roadMap'], ['table','木と 花だん','parkMap'], ['table','方角','northMap']]}},
    {g:3,s:2,t:'「明日の れんしゅうは 校庭です」と 先生が 言いました。帰りの 会で「校庭を 使えないので、体育館に かえます」と お知らせが ありました。',q:'明日 れんしゅうする ばしょは どこに なった？',a:'体育館',c:['校庭','校庭と 体育館の どちらも','まだ きまって いない'],e:'はじめは 校庭だったね。あとの お知らせで「体育館に かえます」と 言ったから、明日 使うのは 体育館だよ。',
     scene:{quiz:[['school','はじめの 予定'], ['plain','変更先は？','ask']], review:[['school','校庭'], ['gym','体育館']]}},
    {g:3,s:3,t:'えんぴつで 書いた 字が、教室の うしろからは よく 見えません。そこで、ゆなは 太い ペンで 書きなおしました。',q:'ゆなは 何の ために 字を 書きなおした？',a:'うしろからも 読めるように する ため',c:['うしろの 人に 紙を わたす ため','まちがえた 字を なおす ため','書いて ある ことばを かえる ため'],e:'「そこで」の 前を 見よう。うしろからは 字が よく 見えなかったから、太い ペンで 見やすく したよ。',
     scene:{quiz:[['table','ゆなが 使った 道具','pencil','marker']], review:[['classroom','うすい 字','faintText'], ['classroom','太い 字','notice']]}},
    {g:3,s:3,t:'雨の あと、校庭の 低い ところに 水が たまりました。高い ところから 水が ながれて きたのです。',q:'低い ところに 水が たまった わけは？',a:'高い ところから 水が 来たから',c:['低い ところだけ 雨が ふったから','高い ところでは 水が かわいたから','低い ところから 水が 出て きたから'],e:'「高い ところから 水が ながれて きた」と あるね。高い ところが 水の 出発した ばしょで、低い ところが ついた ばしょだよ。',
     scene:{quiz:[['school','雨の あとの 水たまり','puddle']], review:[['grass','高い ところから 低い ところへ','runoff']]}},
    {g:3,s:3,t:'「この 道は 車が 多いね」と 兄が 言いました。弟は「少し 遠いけれど、車の 通らない 川ぞいを 歩こう」と こたえました。',q:'弟が 川ぞいを えらんだ わけは？',a:'車が 通らないから',c:['近道だから','車が 多いから','兄に たのまれたから'],e:'「少し 遠いけれど」の あとに「車の 通らない」と あるね。弟は 近さより、車が 通らない ことを 大事に したよ。',
     scene:{quiz:[['river','兄と 弟の 帰り道','older','little']], review:[['path','車が 多い 道','car','car'], ['river','川ぞい の 道','little.walk']], parallel:true}},
    {g:3,s:3,t:'新聞を すみまで 読む 時間が ない 人も います。そこで、大事な ことが ひと目で わかるように、大きな 字で 見出しを つけました。',q:'見出しを つけた ねらいは？',a:'大事な ことを すぐ つたえる',c:['文を すみまで 読んで もらう','新聞の 字を ぜんぶ 大きく する','新聞を 読む 時間を 長く する'],e:'「大事な ことが ひと目で わかるように」と あるね。時間が ない 人にも すぐ つたわるように したよ。',
     scene:{quiz:[['table','新聞の 見出し','news']], review:[['table','大きな 見出し','boldNews'], ['plain','ひと目で 読む','child.paper']]}},
    {g:3,s:4,t:'工作の 会は 午前と 午後に あります。午前は 三年生まで、午後は 四年生からです。わたしは 三年生で、兄は 五年生です。',q:'わたしと 兄が 会に 出るのは いつ？',a:'わたしは 午前、兄は 午後',c:['わたしは 午後、兄は 午前','二人とも 午前','二人とも 午後'],e:'「三年生まで」に 三年生も 入るから、わたしは 午前だね。五年生の 兄は 午後だよ。',
     scene:{quiz:[['plain','工作の 会','child','older','scissors']], review:[['sun','午前の 三年生','child'], ['sky','午後の 五年生','older']], parallel:true}},
    {g:3,s:4,t:'箱の 中に、木で 作った 車と 紙で 作った 船が あります。けんは その うち、紙で 作った ほうを 青く ぬりました。',q:'けんが 青く ぬったのは？',a:'船だけ',c:['車だけ','車と 船','箱だけ'],e:'「その うち」は 車と 船の ことだね。前の 文で 紙で 作った ものを さがすと 船だよ。',
     scene:{quiz:[['table','車と 船','car','boat']], review:[['table','木の 車','woodCar'], ['table','紙の 船','blueBoat']], parallel:true}},
    {g:3,s:4,t:'駅から 公園までは、本やさん、花やさん、学校の じゅんに 通ります。公園から 同じ 道で 駅へ もどります。',q:'もどる とき、花やさんの すぐ あとに 通るのは？',a:'本やさん',c:['学校','公園','駅'],e:'帰りは 学校、花やさん、本やさんの じゅんだよ。行きと ぎゃくに 読んで みよう。',
     scene:{quiz:[['park','公園から 駅へ','child.walk'], ['plain','花やの 次？','ask']], review:[['yard','花や','flower'], ['plain','本や','book'], ['plain','駅','train']]}},
    {g:3,s:4,t:'赤い ひもは 青い ひもより 長く、白い ひもは 赤い ひもより 長いです。いちばん 長い ひもを 使って、箱を しばりました。',q:'箱を しばったのは どの ひも？',a:'白い ひも',c:['青い ひも','赤い ひも','三本の ひも'],e:'青より 赤が 長く、その 赤より 白が 長いね。短い ほうから 青、赤、白と ならべよう。',
     scene:{quiz:[['plain','箱と 三本の ひも','box','cords']], review:[['plain','長さを くらべる','lengths'], ['table','白い ひも','wrapped']]}},
    {g:3,s:5,t:'「本は すきじゃない」と 言う 弟に、毎日 物語を 読みました。今日は 弟が 本を 持って きて「つづきは まだ？」と 聞きました。',q:'弟の ようすから わかる ことは？',a:'物語の 先を 知りたく なった',c:['今も 物語を 聞きたく ない','ちがう 物語を はじめから 聞きたい','今の 物語を はじめから 聞きたい'],e:'はじめは「すきじゃない」と 言って いたね。今日は 自分で 本を 持って きて「つづき」を 聞きたがって いるよ。',
     scene:{quiz:[['room','「本は すきじゃない」','little.talk']], review:[['room','読んで きかせる','older.book','little'], ['room','「つづきはまだ？」','little.book']]}},
    {g:3,s:5,t:'雨の 日は、入口の ゆかが ぬれて、人が すべる ことが ありました。そこで、ぬれた かさを 入れる ふくろと、くつの 水を すう マットを 用意しました。',q:'二つの くふうは どちらも 何の ため？',a:'雨の 日に 人が すべるのを ふせぐ',c:['ぬれた かさと くつを しまう','かさと くつを 雨から まもる','ぬれた ゆかを そうじする'],e:'ふくろは かさの 水を うけ、マットは くつの 水を すうね。どちらも ゆかが ぬれて 人が すべるのを ふせぐよ。',
     scene:{quiz:[['room','雨の 日の 入口','wetEntry']], review:[['room','かさの ふくろ','cover'], ['room','水を すう マット','mat']], parallel:true}},
    {g:3,s:5,t:'朝と 昼に、同じ 木の かげを しらべました。朝は 長く、昼は 短く なって いました。かげの 先に 石を おくと、朝と 昼で かげの むきも ちがいました。',q:'この 文に あう まとめは？',a:'かげの 長さと むきが かわった',c:['かげの 長さだけが かわった','かげの むきだけが かわった','木の 高さと むきが かわった'],e:'「長く」「短く」は 長さの ことだね。さいごに「むきも ちがいました」と あるので、両方が かわったよ。',
     scene:{quiz:[['grass','同じ 木の かげ','tree']], review:[['grass','朝の かげ','longShadow'], ['grass','昼の かげ','shortShadow']], parallel:true}},
    {g:3,s:5,t:'一年生が 地図を 見て「何の 店？」と 聞きました。魚やさんに 魚の 絵を、花やさんに 花の 絵を つけると、「もう わかるよ」と 言いました。',q:'地図を 作った 人の くふうは？',a:'店で 売る ものを 絵に した',c:['店の 名前を 大きな 字で 書いた','店までの 道に 色を つけた','一年生に 店の 絵を かいて もらった'],e:'魚やさんには 魚、花やさんには 花。どちらも 店で 売る ものの 絵だね。これで 一年生にも 何の 店か わかったよ。',
     scene:{quiz:[['table','「何の 店？」','roadMap','ask']], review:[['table','地図','roadMap'], ['table','店の 絵を つける','shopMap']]}},
    ...this.earlyReadingApplications(),
    ...this.primaryExtendedReading(),
  ];
    return this._readingPassages;
  }
  pickDokkai(p){
    const g=this.effectiveGrade(p),stage=this.topicStage(p,'dokkai');
    // Keep the reading strategy and vocabulary at the selected grade and level.
    const pool=this.readingPassages().filter(item=>item.g===g&&item.s===stage);
    const matching=p._practiceFocus?pool.filter(it=>this.practiceCode({topic:'dokkai',grade:g,prompt:it.q})===p._practiceFocus):[];
    const choices=matching.length?matching:pool;
    const it=choices[this.rand(0,choices.length-1)];
    return{topic:'dokkai',mode:'choices',passageGrade:it.g,readingStage:it.s,
      ...(it.focus?{reading:{focus:it.focus,depth:it.depth}}:{}),
      prompt:it.t+'　もんだい： '+it.q,answer:it.a,choices:this.pick4(it.a,it.c),explanation:it.e};
  }
  earlyReadingApplications(){
    // Keep each set on one reading strategy so a retry can change the scene.
    return [
      {g:1,s:1,t:'あきは「いぬが すき」と いいました。けんは「ねこが すき」と いいました。',q:'けんが すきなのは？',a:'ねこ',c:['いぬ','とり','うさぎ'],e:'けんの ことばは ふたつめの「 」の なかだよ。いぬが すきなのは あきだね。',
       scene:{quiz:[['plain','あきと けん','friend.talk','child.talk']], review:[['plain','あき','friend','dog'], ['plain','けん','child','cat']], parallel:true}},
      {g:1,s:1,t:'りくは あかい くつを はきました。あおい くつは いもうとの ものです。',q:'りくの くつの いろは？',a:'あか',c:['あお','しろ','きいろ'],e:'りくが はいた くつを さがそう。「あかい くつ」と あるね。',
       scene:{quiz:[['plain','りくの くつは？','child','ask']], review:[['plain','りく','redShoes'], ['plain','いもうと','blueShoes']], parallel:true}},
      {g:1,s:1,t:'ももは いすに すわりました。ゆいは ゆかに すわりました。',q:'ゆいが すわったのは？',a:'ゆか',c:['いす','きりかぶ','だいの うえ'],e:'「ゆいは」の つづきを よもう。いすに すわったのは ももだよ。',
       scene:{quiz:[['room','ももと ゆい','friend','child']], review:[['room','ももは いす','friend.seated'], ['room','ゆいは ゆか','child.floor']], parallel:true}},
      {g:1,s:1,t:'くまは さかなを とりました。きつねは きの みを ひろいました。',q:'きの みを ひろったのは？',a:'きつね',c:['くま','りす','さる'],e:'「きの みを」の まえを みよう。「きつねは」と あるよ。',
       scene:{quiz:[['grass','くまと きつね','bear','fox']], review:[['grass','くま','bear','fish'], ['grass','きつね','fox','berry']], parallel:true}},
      {g:1,s:2,t:'「なにを かいたの？」と ゆきが ききました。「うみだよ」と りおが こたえました。',q:'えを かいた りおの こたえは？',a:'うみだよ',c:['なにを かいたの','やまだよ','そらだよ'],e:'ゆきが きいて、りおが こたえたね。あとの「 」が りおの ことばだよ。',
       scene:{quiz:[['table','なにを かいたの？','friend.talk','child.paper']], review:[['plain','ゆきが きく','friend.talk'], ['sea','りお「うみだよ」']]}},
      {g:1,s:2,t:'えんぴつは はこに、けしごむは ふくろに いれました。はこを もって いきます。',q:'もって いく はこの なかは？',a:'えんぴつ',c:['けしごむ','えんぴつと けしごむ','なにも ない'],e:'「はこに」の まえを よもう。けしごむを いれたのは ふくろだよ。',
       scene:{quiz:[['plain','はこと ふくろ','box','bag']], review:[['table','はこ','pencil'], ['table','ふくろ','eraser']], parallel:true}},
      {g:1,s:2,t:'とりが きの うえに います。きの したに ねこが います。ねこが なくと、とりが にげました。',q:'ないた どうぶつは どこに いた？',a:'きの した',c:['きの うえ','そらの うえ','いえの なか'],e:'ないたのは ねこだね。「ねこが います」の まえを みると、ばしょが わかるよ。',
       scene:{quiz:[['plain','とりと ねこ','sparrow','cat']], review:[['grass','きの した','treePets'], ['sky','とりが にげる','sparrow']]}},
      {g:1,s:2,t:'みおは みかんを ふたつ かいました。ひとつは えみに、もう ひとつは たくに あげました。',q:'みかんを もらった ふたりは？',a:'えみと たく',c:['みおと えみ','みおと たく','みおと はは'],e:'「えみに」と「たくに」を みつけよう。みおは みかんを あげた ひとだね。',
       scene:{quiz:[['plain','みおの みかん','friend','orange','orange']], review:[['plain','えみ','orange'], ['plain','たく','orange']], parallel:true}},
      {g:1,s:3,t:'てを あらって、てを ふきました。それから おにぎりを たべました。',q:'てを あらった すぐ あとに したのは？',a:'てを ふいた',c:['おにぎりを たべた','みずを のんだ','てを あらった'],e:'「てを あらって」の つづきは「てを ふきました」だね。たべたのは その あとだよ。',
       scene:{quiz:[['room','てを あらう','wash'], ['plain','つぎは？','ask']], review:[['room','あらう','wash'], ['room','ふく','towel'], ['table','たべる','🍙']]}},
      {g:1,s:3,t:'かえるが とびました。つぎに うさぎが、さいごに ばったが とびました。',q:'うさぎの あとに とんだのは？',a:'ばった',c:['かえる','うさぎ','かえると ばった'],e:'かえる、うさぎ、ばったの じゅんに とんだよ。うさぎの つぎを みよう。',
       scene:{quiz:[['grass','うさぎ','whiteRabbit'], ['grass','あとは？','ask']], review:[['grass','かえる','frog'], ['grass','うさぎ','whiteRabbit'], ['grass','ばった','grasshopper']]}},
      {g:1,s:3,t:'「ぼうしを かぶってから ならんでね」と せんせいが いいました。ならんだら しゅっぱつです。',q:'いちばん さきに するのは？',a:'ぼうしを かぶる',c:['ならぶ','しゅっぱつする','ぼうしを ぬぐ'],e:'「かぶってから」だから、ならぶ まえに ぼうしを かぶるよ。',
       scene:{quiz:[['school','せんせいの はなし','adult.talk','child']], review:[['school','ぼうし','child.redHat'], ['school','ならぶ','child','friend'], ['path','しゅっぱつ','child.walk']]}},
      {g:1,s:3,t:'まるを かきました。まるの なかに めを かきました。おわりに くちを かきました。',q:'めの あとに かいたのは？',a:'くち',c:['め','まる','みみ'],e:'「おわりに」は さいごの ことだよ。めの あとに くちを かいたね。',
       scene:{quiz:[['table','まる','circle'], ['table','め','eyes'], ['table','あとは？','ask']], review:[['table','まる','circle'], ['table','め','eyes'], ['table','くち','face']]}},
      {g:1,s:4,t:'「あめだよ」と あにが いいました。そとを みて、りさは かさを もちました。',q:'りさが かさを もった わけは？',a:'あめが ふって いたから',c:['はれたから','ゆきが やんだから','かぜが やんだから'],e:'あにの ことばは「あめだよ」だね。りさは そとを みて かさを もったよ。',
       scene:{quiz:[['plain','かさを もつ','carriedUmbrella']], review:[['room','あにの ことば','older.talk','rainWindow'], ['rain','かさを もつ','carriedUmbrella']]}},
      {g:1,s:4,t:'たろうの くつに いしが はいりました。「いたいな」と いって くつを ぬぎました。',q:'くつを ぬいだ わけは？',a:'いしが はいって いたかったから',c:['くつが ぬれたから','ねむく なったから','くつが おおきいから'],e:'くつに いしが はいった あと、「いたいな」と いったね。ふたつを つなげて よもう。',
       scene:{quiz:[['plain','くつを ぬぐ','child','shoes']], review:[['plain','くつに いし','shoeStone'], ['plain','ぬぐ','child.sad','shoes']]}},
      {g:1,s:4,t:'「まだ ねて いるね」と すずが いいました。あかちゃんを おこさないように、そっと あるきました。',q:'すずが そっと あるいた わけは？',a:'あかちゃんを おこさない ため',c:['あかちゃんを よぶ ため','はやく つく ため','おとを だす ため'],e:'あかちゃんは ねて いるよ。「おこさないように」が そっと あるいた わけだね。',
       scene:{quiz:[['room','そっと あるく','friend.walk']], review:[['room','ねている','sleepingBaby'], ['room','そっと','friend.walk','sleepingBaby']]}},
      {g:1,s:4,t:'かぜで かみが とびました。ひろって、かみの うえに いしを おきました。',q:'いしを おいた わけは？',a:'かみが また とばないように',c:['かみを とばす ため','いしを かくす ため','いしを とばす ため'],e:'かぜで とんだのは かみだね。いしで おさえると、かみが とびにくく なるよ。',
       scene:{quiz:[['plain','かみと いし','weightedPaper']], review:[['sky','かみが とぶ','windPaper'], ['plain','おさえる','weightedPaper']]}},
      {g:1,s:5,t:'ひなが「りんごが いいな」と いいました。けいは「ぼくも」、まいは「わたしは みかん」と いいました。',q:'ひなと おなじ ものが ほしいのは？',a:'けい',c:['まい','けいと まい','だれも いない'],e:'けいの「ぼくも」は、ひなと おなじ りんごが いいと いう ことだね。',
       scene:{quiz:[['plain','ひな「りんごが いいな」','friend.talk','apple']], review:[['plain','ひな','apple'], ['plain','けい','apple'], ['plain','まい','orange']], parallel:true}},
      {g:1,s:5,t:'あかい はこに まると ほしが あります。あおい はこには ほしだけが あります。',q:'どちらの はこにも ある しるしは？',a:'ほし',c:['まる','まると ほし','さんかく'],e:'あかい はこにも あおい はこにも ほしが あるね。まるは あかい はこだけだよ。',
       scene:{quiz:[['plain','ふたつの はこ','redBox','blueBox']], review:[['plain','あかい はこ','redShapes'], ['plain','あおい はこ','blueStar']], parallel:true}},
      {g:1,s:5,t:'はるは さかなに えさを あげます。ゆうは はなに みずを あげます。きょうは ふたりの しごとを とりかえます。',q:'きょう、はるが するのは？',a:'はなに みずを あげる',c:['さかなに えさを あげる','はなを つむ','さかなを つる'],e:'「とりかえます」だから、きょうの はるは ゆうの しごとを するよ。ゆうの しごとは みずやりだね。',
       scene:{quiz:[['plain','しごとを こうたい','fish','flower']], review:[['water','きょうの ゆう','fish'], ['yard','きょうの はる','waterFlower']], parallel:true}},
      {g:1,s:5,t:'あめなら へやで、はれなら にわで あそびます。あさは あめでした。いまは はれて います。',q:'いま あそぶのは どこ？',a:'にわ',c:['へや','ひろば','うみ'],e:'あさと いまの おてんきを くらべよう。いまは はれだから「はれなら にわで」を みるよ。',
       scene:{quiz:[['rain','あさ'], ['sun','いま']], review:[['rain','あめは へや','roomToy'], ['yard','はれは にわ']]}},
      {g:2,s:1,t:'ゆうの かさは 赤です。風で あいの 青い かさが とびました。',q:'とんだ かさは だれの もの？',a:'あい',c:['ゆう','あいと ゆう','先生'],e:'「あいの 青い かさが とびました」と あるね。',
       scene:{quiz:[['plain','ゆうと あいの かさ','redUmbrella','umbrella']], review:[['plain','ゆう','redUmbrella'], ['sky','あいの かさ','flyingUmbrella']], parallel:true}},
      {g:2,s:1,t:'母は「海に 行きたい」と 言いました。弟は「山が いい」と 言いました。',q:'弟が 行きたい ばしょは？',a:'山',c:['海','川','池'],e:'弟が 言った「山が いい」を 見つけよう。海は 母が 行きたい ところだよ。',
       scene:{quiz:[['plain','家ぞくの はなし','adult.talk','little']], review:[['sea','母'], ['mountain','弟']], parallel:true}},
      {g:2,s:1,t:'一年生の ぼうしは 白です。二年生の そらは 赤い ぼうしです。',q:'そらは 何年生？',a:'二年生',c:['一年生','三年生','四年生'],e:'「そら」の すぐ 前に「二年生の」と あるね。',
       scene:{quiz:[['plain','そらの ぼうし','child.redHat']], review:[['plain','一年生','peer.whiteHat'], ['plain','二年生','child.redHat']], parallel:true}},
      {g:2,s:1,t:'午前は なわとびを しました。午後は 教室で かるたを しました。',q:'午後に した あそびは？',a:'かるた',c:['なわとび','おにごっこ','かくれんぼ'],e:'「午後は」の 文に「かるたを しました」と あるね。',
       scene:{quiz:[['school','午前','rope'], ['plain','午後は？','ask']], review:[['school','午前','rope'], ['classroom','午後の かるた','cards']]}},
      {g:2,s:2,t:'まず 水を かえます。つぎに えさを あげます。さいごに ノートに しるしを つけます。',q:'いちばん さきに する しごとは？',a:'水を かえる',c:['えさを あげる','しるしを つける','ノートを しまう'],e:'「まず」は、いちばん さきに する ことの しるしだよ。',
       scene:{quiz:[['plain','水と えさと ノート','cup','feed','notebook']], review:[['plain','水を かえる','cup'], ['plain','えさ','feed'], ['plain','しるし','checked']]}},
      {g:2,s:2,t:'月曜日に たねを まきました。水曜日は まだ めが 出ません。金曜日に めが 出ました。',q:'たねを まいた あと、水曜日の ようすは？',a:'まだ めが 出て いない',c:['めが 出て いる','花が さいて いる','まだ たねを まいて いない'],e:'「水曜日は まだ めが 出ません」と あるね。めが 出たのは 金曜日だよ。',
       scene:{quiz:[['garden','月よう日','seed'], ['garden','水よう日','ask'], ['garden','金よう日','sprout']], review:[['garden','月よう日','seed'], ['garden','水よう日','soil'], ['garden','金よう日','sprout']]}},
      {g:2,s:2,t:'みきは 本を よみました。すきな ページを メモしてから、本を もどしました。',q:'本を よんだ すぐ あとは？',a:'すきな ページを メモする',c:['本を かりる','本を もどす','つぎの 本を よむ'],e:'「メモしてから」と あるね。本を もどしたのは メモの あとだよ。',
       scene:{quiz:[['room','読んだ あとに？','friend.book']], review:[['room','読む','friend.book'], ['table','メモを する','memo'], ['library','もどす','book']]}},
      {g:2,s:2,t:'バスは 駅を 出て、学校、公園、川の じゅんに とまります。りんは 学校から のり、つぎの ばしょで おりました。',q:'学校を 出た あと、りんが おりたのは？',a:'公園',c:['駅','学校','川'],e:'駅からの じゅんを たどろう。りんが のった 学校の 一つ つぎは 公園だよ。',
       scene:{quiz:[['school','バスに のる','bus'], ['plain','つぎは？','ask']], review:[['plain','駅','bus'], ['school','学校','bus'], ['park','公園','bus'], ['river','川','bus']]}},
      {g:2,s:3,t:'「字が 小さくて よめないよ」と、うしろの 子が 言いました。まいは 大きな 字で お知らせを 書きなおしました。',q:'まいが 書きなおした わけは？',a:'うしろの 子にも よめるように',c:['紙を 小さく する ため','お知らせを かくす ため','字の 数を へらす ため'],e:'うしろの 子が こまったのは 字の 大きさだよ。大きく 書けば、うしろからも よみやすいね。',
       scene:{quiz:[['table','お知らせを 書きなおす','notice','marker']], review:[['classroom','小さい 字','tinyText'], ['classroom','大きい 字','notice']]}},
      {g:2,s:3,t:'朝、げんかんで 二人が 同じ 色の くつを とりちがえました。二人は 自分の くつに 名前を 書きました。',q:'名前を 書いた わけは？',a:'自分の くつが わかるように',c:['くつの 色を かえる ため','くつを 早く かわかす ため','二人で くつを とりかえる ため'],e:'色だけでは どちらの くつか わからなかったね。名前を 見れば まちがえずに すむよ。',
       scene:{quiz:[['room','名前を 書く','shoes','pencil']], review:[['room','とりちがえる','shoes','shoes'], ['room','名前を 書く','shoes','pencil']]}},
      {g:2,s:3,t:'「小さい 子には この たなが 高すぎるね」と 兄が 言いました。妹は おもちゃを 下の たなに うつしました。',q:'妹が おもちゃを うつした わけは？',a:'小さい 子の 手が とどくように',c:['兄の 手が とどかないように','たなを 高く する ため','おもちゃを へらす ため'],e:'兄の「高すぎるね」と、妹が うつした ばしょに 気を つけよう。下の たななら 手が とどきやすいね。',
       scene:{quiz:[['room','おもちゃを うつす','shelfCar']], review:[['room','高い たな','highToy'], ['room','下の たな','lowToy']]}},
      {g:2,s:3,t:'風が つよくて、外では こえが 聞こえません。先生は 教室で「赤い はたが 上がったら 走ってね」と 言いました。',q:'先生が はたを つかう わけは？',a:'こえが 聞こえなくても わかるように',c:['かけっこを やめる ため','風を とめる ため','走る 人を へらす ため'],e:'こえが 聞こえなくても、はたは 目で 見られるね。走り出す ときを はたで 知らせるんだよ。',
       scene:{quiz:[['classroom','先生と 赤い はた','adult.talk','flag']], review:[['sky','強い 風','wind'], ['grass','走る 合図','raisedFlag','child.run']]}},
      {g:2,s:4,t:'りかは つくえの 上に 本を おきました。まことは まどの そばに いすを おきました。ねこは その いすに のりました。',q:'「その いす」を おいたのは？',a:'まこと',c:['りか','ねこ','りかと まこと'],e:'「その いす」の 前の 文で、いすを おいた 人を さがそう。りかが おいたのは 本だよ。',
       scene:{quiz:[['room','いすに のった ねこ','chairCat','ask']], review:[['table','りか','book'], ['room','まこと','chairCat']], parallel:true}},
      {g:2,s:4,t:'はるは 赤い 花を 見つけました。妹が「白い 花も あるよ」と 言いました。二人は その 二つの 花を えに かきました。',q:'「その 二つの 花」の 色は？',a:'赤と 白',c:['赤と 青','白と 青','白と 黄'],e:'「二つ」だから、前の 二つの 文を 見よう。はるが 見つけた 赤と、妹が 言った 白だね。',
       scene:{quiz:[['table','二つの 花を かく','pencil','paper']], review:[['yard','はる','flower'], ['yard','妹','whiteFlower']], parallel:true}},
      {g:2,s:4,t:'校庭の はしに 大きな 木が あります。木の 下には 小さな 池が あります。そこに おたまじゃくしが いました。',q:'「そこ」が さすのは？',a:'小さな 池',c:['木の えだ','校庭の まん中','大きな 川'],e:'「そこ」の すぐ 前の 文で、木の 下に ある ものを さがすと、小さな 池だと わかるよ。',
       scene:{quiz:[['plain','おたまじゃくしは どこ？','tadpole','ask']], review:[['grass','木の 下の 池','treePond']]}},
      {g:2,s:4,t:'「紙を ほそく 切ろう」と けんが 言いました。「それを わに しよう」と ゆいが 言いました。',q:'ゆいの 言う「それ」は なに？',a:'ほそく 切った 紙',c:['まだ 切って いない 紙','はさみ','できた わ'],e:'けんの ことばに もどろう。紙を ほそく 切ってから、その 紙で わを 作るんだね。',
       scene:{quiz:[['table','わに しよう','ring','ask']], review:[['table','けんが 切る','strips'], ['table','ゆいの わ','ring']]}},
      {g:2,s:5,t:'「ひとりで できるかな」と 心ぱいして いた あや。みんなの 前で さいごまで 歌うと、「やった」と えがおに なりました。',q:'歌いおえた ときの あやの 気もちは？',a:'できて うれしい',c:['これから 歌うのが こわい','歌えず くやしい','歌を わすれて こまった'],e:'歌う 前は 心ぱいでも、歌った あとは「やった」と えがおだね。あとの ようすから 考えよう。',
       scene:{quiz:[['classroom','うたう 前の あや','friend.worry']], feelings:['しんぱい','うれしい'], review:[['classroom','心ぱい','friend.worry'], ['classroom','うたう','friend.sing'], ['classroom','「やった」','friend.happy']]}},
      {g:2,s:5,t:'弟が「ぼくの ぼうしが ない」と なみだを うかべました。姉が 見つけて わたすと、弟は「よかった」と ほっと しました。',q:'ぼうしを うけとった 弟の 気もちは？',a:'見つかって あんしんした',c:['見つからず かなしい','とられて おこった','なくしたかと 心ぱいだ'],e:'なみだを うかべたのは さがして いた ときだね。見つかった あとの「よかった」が 手がかりだよ。',
       scene:{quiz:[['room','ぼうしを さがす 弟','little.cry']], feelings:['しんぱい','あんしん'], review:[['room','見つからない','little.cry'], ['room','「よかった」','friend','cap','little.smile']]}},
      {g:2,s:5,t:'「もう 少しで 一ばんだったのに」と りくは くちびるを かみました。友だちが「また 走ろう」と さそうと、「つぎは かつよ」と 言いました。',q:'りくの 気もちに いちばん 近いのは？',a:'くやしいけれど また がんばりたい',c:['一ばんに なれて うれしい','もう 走りたく ない','友だちと 話したく ない'],e:'「だったのに」に くやしさが 出て いるね。「つぎは かつよ」から、また 走る 気もちも わかるよ。',
       scene:{quiz:[['grass','かけっこの あと','child','peer.talk']], feelings:['くやしい','また がんばる'], review:[['grass','もう少し','child.down'], ['grass','また 走ろう','peer.talk'], ['grass','つぎは かつ','child.run']]}},
      {g:2,s:5,t:'雨で 山に 行けず、さやは がっかり しました。父が「来週 行こう」と 言うと、さやは 目を かがやかせて「早く 来週に ならないかな」と 言いました。',q:'父の 話を 聞いた ときの さやの 気もちは？',a:'来週が たのしみだ',c:['山に 行きたく ない','来週が こわい','今日 行けて うれしい'],e:'「目を かがやかせて」と、早く 来週に なって ほしいと いう ことばから、たのしみに して いると わかるよ。',
       scene:{quiz:[['rain','山に 行けない さや','friend.down']], feelings:['がっかり','たのしみ'], review:[['rain','がっかり','friend.down'], ['plain','「来週 行こう」','adult.talk'], ['plain','目が きらり','friend.happy']]}},
      {g:3,s:1,t:'図書室で、みなこは 鳥の 本を、けんは 魚の 本を かりました。教室に もどってから、二人は かりた 本を とりかえて 読みました。',q:'教室で みなこが 読んだ 本は？',a:'魚の 本',c:['鳥の 本','虫の 本','花の 本'],e:'「とりかえて」に 注目しよう。みなこが 教室で 読んだのは、けんが かりた 魚の 本だよ。',
       scene:{quiz:[['library','図書室の 二人','friend','child']], review:[['library','かりた 本','birdBook','fishBook'], ['classroom','とりかえた 本','fishBook','birdBook']], parallel:true}},
      {g:3,s:1,t:'放送で「赤組は 校庭に、白組は 体育館に 集まって ください」と 言いました。りくは 白組で、弟は 赤組です。',q:'りくが 集まる ばしょは？',a:'体育館',c:['校庭','教室','音楽室'],e:'りくは 白組だね。「白組は」の すぐ あとに 体育館と あるね。',
       scene:{quiz:[['plain','りくは 白組','child.whiteHat'], ['plain','集まるのは？','ask']], review:[['school','赤組の 弟','little.redHat'], ['gym','白組の りく','child.whiteHat']], parallel:true}},
      {g:3,s:1,t:'「朝は わたしが 水を やるね」と 姉が 言いました。「では、夕方は ぼくが やるよ」と 弟が こたえました。',q:'弟が する 仕事と その 時間は？',a:'夕方の 水やり',c:['朝の 水やり','夕方の 草とり','朝の 草とり'],e:'弟の「やるよ」は 姉が 言った 水やりの ことだね。弟は 夕方を えらんだよ。',
       scene:{quiz:[['plain','姉と 弟の 水やり','friend','waterCan','little']], review:[['sun','朝の 姉','sisterWaters'], ['sunset','夕方の 弟','brotherWaters']], parallel:true}},
      {g:3,s:1,t:'公園の 東の 門には バスが とまります。西の 門の そばには 店が あります。父は「店の 前で 会おう」と 言いました。',q:'父と 会うのは どの 門の 近く？',a:'西の 門',c:['東の 門','北の 門','南の 門'],e:'父が 言った「店」を 前の 文から さがそう。店が あるのは 西の 門の そばだよ。',
       scene:{quiz:[['park','公園の 門で 会う','adult']], review:[['plain','西の 門','shop'], ['plain','東の 門','bus']], parallel:true}},
      {g:3,s:2,t:'花だんで 花が さいたのは 六月です。四月に たねを まき、五月に はじめて つぼみを 見つけました。七月には 実が できました。',q:'たねを まいた あと、花が さく 前に 見つけたのは？',a:'つぼみ',c:['実','花','たね'],e:'文に 出て くる じゅんと 月の じゅんは ちがうよ。四月と 六月の 間の 五月に つぼみを 見つけたね。',
       scene:{quiz:[['garden','四月','seed'], ['garden','五月は？','ask'], ['garden','六月','flower']], review:[['garden','四月','seed'], ['garden','五月','bud'], ['garden','六月','flower'], ['garden','七月','berry']]}},
      {g:3,s:2,t:'「絵の具を かたづけたら、つくえを ふこう」と さとしが 言いました。「かたづける 前に、ふでを あらおう」と ゆうが 言いました。',q:'二人の 話では、絵の具を かたづけた あとに するのは？',a:'つくえを ふく',c:['絵の具を かたづける','ふでを あらう','ゆかを はく'],e:'絵の具を かたづける 前に ふでを あらい、かたづけた あとに つくえを ふくよ。',
       scene:{quiz:[['table','絵の具と ふで','paint','brushPaint']], review:[['table','あらう','brushPaint'], ['table','かたづける','paint'], ['table','つくえをふく','towel']]}},
      {g:3,s:2,t:'かけっこで、あみは れんより 先に ゴールしました。けいは あみより 先で、なおは れんの あとでした。',q:'四人の 中で いちばん さきに ゴールしたのは？',a:'けい',c:['あみ','れん','なお'],e:'あみは れんより 先だね。その あみより 先の けいが 一番だよ。けい、あみ、れん、なおの じゅんだね。',
       scene:{quiz:[['grass','四人の かけっこ','friend.run','child.run','peer.run','fourth.run']], review:[['grass','けい','peer.run'], ['grass','あみ','friend.run'], ['grass','れん','child.run'], ['grass','なお','fourth.run']]}},
      {g:3,s:2,t:'社会科の 見学では、駅の 次に 市役所へ 行きます。市役所の あとは 図書館です。帰りは 来た 道を ぎゃくに たどります。',q:'帰りに 図書館を 出た あと、次に 通るのは？',a:'市役所',c:['駅','学校','公園'],e:'行きは 駅、市役所、図書館の じゅんだよ。帰りは さいごから たどるので、図書館の 次は 市役所だね。',
       scene:{quiz:[['plain','図書館から 帰る','book'], ['plain','次は？','ask']], review:[['library','図書館'], ['plain','市役所','hall'], ['plain','駅','train']]}},
      {g:3,s:3,t:'「花の 名前を わすれそうだね」と みおが 言いました。そこで、花の 写真を はった ノートに、名前と 見つけた 日を 書きました。',q:'写真の そばに 名前を 書いた わけは？',a:'花の 名前を あとで たしかめる ため',c:['写真を 大きく する ため','花を 早く さかせる ため','ノートを 軽く する ため'],e:'「わすれそう」と いう 心配に つづいて「そこで」と あるね。写真と 名前が いっしょなら、あとで 見て わかるよ。',
       scene:{quiz:[['garden','花を 見つけた みお','friend','flower']], review:[['garden','花の 写真','flowerPhoto'], ['table','名前と 日を 書く','flowerNote']]}},
      {g:3,s:3,t:'行列の うしろの 人が「どこが 先頭か わからない」と 言いました。係の 人は 列の 先頭で 高く はたを かかげました。',q:'係の 人が はたを 高く かかげた わけは？',a:'列の 先頭を うしろからも 見えるように する ため',c:['うしろの 人に 先に 入って もらう ため','列を 二つに 分ける ため','はたの 色を かえる ため'],e:'うしろの 人が さがして いたのは 先頭だね。先頭で はたを 高く かかげると、遠くからも 目じるしに なるよ。',
       scene:{quiz:[['plain','行列と はた','child','peer','friend','raisedFlag']], review:[['plain','列の うしろ','child.worry','peer','friend'], ['plain','先頭に はた','friend','raisedFlag']]}},
      {g:3,s:3,t:'「朝に 水を やったか、昼の 係には わからないよ」と まなが 言いました。話し合って、水を やった 人は 表に 丸を つける ことに しました。',q:'表に 丸を つける わけは？',a:'水を やった ことを 次の 係に 伝える ため',c:['水の 量を はかる ため','花の 数を かぞえる ため','朝の 係を なくす ため'],e:'まなが こまったのは、前の 係が 水を やったか わからない ことだね。丸が あれば 次の 係に 伝わるよ。',
       scene:{quiz:[['yard','花だんの 水やり','waterCan','flower']], review:[['yard','水やり','waterFlower'], ['table','表に 丸','checked'], ['yard','次の 係','peer']]}},
      {g:3,s:3,t:'新聞の 題を 赤い 字で 書きました。白黒で うつすと、ほかの 字と 見分けにくく なりました。そこで、題だけ 太い 字に なおしました。',q:'題を 太い 字に なおした わけは？',a:'色が なくても 題が わかるように',c:['赤い 色を こく する ため','題を 短く する ため','ほかの 字を 大きく する ため'],e:'白黒では 赤い 色が 目じるしに ならなかったね。太さを かえると、色が なくても 題が 目立つよ。',
       scene:{quiz:[['table','新聞の 赤い 題','redNews']], review:[['table','赤い 題','redNews'], ['table','白黒で うつす','news'], ['table','太い 題','boldNews']]}},
      {g:3,s:4,t:'会の はじめは 歌で、その 次が 劇、さいごは クイズの 予定でした。ところが、劇の 用意が おくれ、劇と クイズの じゅんを 入れかえました。',q:'入れかえた あと、歌の すぐ 次に したのは？',a:'クイズ',c:['劇','歌','劇の 用意'],e:'もとの じゅんは 歌、劇、クイズだよ。劇と クイズだけを 入れかえると、歌、クイズ、劇に なるね。',
       scene:{quiz:[['plain','はじめの 予定','sing','play','quiz']], review:[['plain','歌','sing'], ['plain','クイズ','quiz'], ['plain','劇','play']]}},
      {g:3,s:4,t:'「色を ぬったら 紙を はるよ」と まき。「色を ぬる 前に 紙を 切ろう」と たく。「はったら 名前を 書こう」と けいが 言いました。',q:'三人の 話では、色を ぬった あと、名前を 書く 前に するのは？',a:'紙を はる',c:['紙を 切る','名前を 書く','色を ぬる'],e:'まきの 話では 色を ぬってから はるね。けいの 話では はってから 名前を 書くよ。間に 入るのは はる 作業だね。',
       scene:{quiz:[['table','色を ぬる','paint'], ['table','そのあと？','ask'], ['table','名前を 書く','pencil']], review:[['table','切る','scissors'], ['table','ぬる','paint'], ['table','はる','glue'], ['table','書く','pencil']]}},
      {g:3,s:4,t:'リレーでは、ゆうの すぐ あとが みおです。たけしは ゆうの すぐ 前です。四人の うち、さいごに 走るのは りんです。',q:'走る じゅんが 二番目の 人は？',a:'ゆう',c:['たけし','みお','りん'],e:'ゆうの 前と あとを つなぐと、たけし、ゆう、みおだね。さいごに りんが 入るので、二番目は ゆうだよ。',
       scene:{quiz:[['grass','四人の リレー','peer.run','friend.run','child.run','fourth.run']], review:[['grass','たけし','peer.run'], ['grass','ゆう','child.run'], ['grass','みお','friend.run'], ['grass','りん','fourth.run']]}},
      {g:3,s:4,t:'朝の 九時から 読書、十時から 工作、十一時から 歌の 予定です。雨の 日は 工作と 歌の 時間を 入れかえます。今日は 雨です。',q:'今日、読書の あと、工作が はじまるのは 何時？',a:'十一時',c:['十時','九時','十二時'],e:'雨の 日も 読書は 九時の ままだよ。工作と 歌を 入れかえるので、工作は もとの 歌の 時間の 十一時だね。',
       scene:{quiz:[['rain','雨の 日の 予定','calendar']], review:[['plain','九時','book'], ['plain','十時','sing'], ['plain','十一時','scissors']]}},
      {g:3,s:5,t:'「教室で できる あそびに しよう」と まき。「道具を 使わずに できると いいな」と けん。二人で あそびを 決めます。',q:'二人の 考えに 合う あそびは？',a:'教室で しりとり',c:['教室で カードあそび','校庭で おにごっこ','校庭で ボールあそび'],e:'まきは 教室で あそびたいね。教室の あそびの 中で、カードなどの 道具が いらないのは しりとりだよ。',
       scene:{quiz:[['classroom','まきと けんの 相談','friend.talk','child']], review:[['classroom','教室で','friend'], ['plain','道具を 使わずに','child']], parallel:true}},
      {g:3,s:5,t:'本を かりられるのは 月曜日と 木曜日です。昼休みにも かりられるのは 木曜日だけです。あやは 昼休みにしか 行けません。',q:'あやが 本を かりられるのは いつ？',a:'木曜日の 昼休み',c:['月曜日の 昼休み','木曜日の 朝','金曜日の 昼休み'],e:'本を かりられる 二つの 曜日の うち、あやが 行ける 昼休みにも かりられるのは 木曜日だけだね。',
       scene:{quiz:[['library','あやが 行ける 昼休み','friend','calendar']], review:[['plain','月よう日','book'], ['library','木ようの 昼休み','friend.book']], parallel:true}},
      {g:3,s:5,t:'赤い 箱には 大きい 玉と 小さい 玉が あります。青い 箱には 大きい 玉しか ありません。二つの 箱から 同じ 大きさの 玉を 一つずつ 取ります。',q:'二つの 箱から 取る 玉の 組み合わせは？',a:'赤から 大きい 玉、青から 大きい 玉',c:['赤から 大きい 玉、青から 小さい 玉','赤から 小さい 玉、青から 大きい 玉','赤から 小さい 玉、青から 小さい 玉'],e:'青い 箱から 取れるのは 大きい 玉だけだよ。同じ 大きさに するには、赤い 箱でも 大きい 玉を えらぶね。',
       scene:{quiz:[['plain','二つの 箱','redBox','blueBox']], review:[['plain','赤い 箱','bothBalls'], ['plain','青い 箱','bigBall']], parallel:true}},
      {g:3,s:5,t:'川の 水を 朝と 夕方に 調べました。朝は 水が すんで いて、底の 石が 見えました。夕方は 水が にごって 石が 見えません。水の 深さは 同じでした。',q:'朝と 夕方を くらべた まとめで 正しいのは？',a:'石の 見え方は かわり、深さは 同じ',c:['石の 見え方は 同じで、深さが かわった','石の 見え方も 深さも かわった','石の 見え方も 深さも 同じ'],e:'石は「見えました」から「見えません」に かわったね。さいごの 文を 読むと、水の 深さは かわって いないよ。',
       scene:{quiz:[['river','朝と 夕方の 川']], review:[['water','朝の 川','clearRiver'], ['muddy','夕方の 川','cloudyRiver']], parallel:true}},
    ];
  }
  pickEigo(p){
    const stage=this.topicStage(p,'eigo'),Q=[];
    const pick=items=>items[this.rand(0,items.length-1)];
    const mc=(skill,pr,ans,pool,ex,speak,activity)=>({
      topic:'eigo',mode:'choices',skill,prompt:pr,answer:ans,choices:this.pick4(ans,pool),
      explanation:ex,speakChoices:!!speak,activityPrompt:activity||''
    });
    const wq=(skill,words,activity)=>{
      const [english,japanese]=pick(words),others=this.shuffle(words.filter(x=>x[0]!==english)).slice(0,3);
      if(Math.random()<0.5)return mc(skill,'英語「'+english+'」の いみは？',japanese,others.map(x=>x[1]),'「'+english+'」は 「'+japanese+'」だよ。',false,activity);
      return mc(skill,'「'+japanese+'」を 英語で いうと？',english,others.map(x=>x[0]),'「'+japanese+'」は 英語で 「'+english+'」。',true,activity);
    };
    const C=[['red','あか'],['blue','あお'],['yellow','きいろ'],['green','みどり'],['black','くろ'],['white','しろ'],['pink','ピンク'],['orange','オレンジいろ'],['purple','むらさき'],['brown','ちゃいろ']];
    const NUM=[['one','1'],['two','2'],['three','3'],['four','4'],['five','5'],['six','6'],['seven','7'],['eight','8'],['nine','9'],['ten','10']];
    Q.push(()=>wq('color-word',C,'活動：まわりの ものを 1つ えらび、色を 英語で 言おう。'));
    Q.push(()=>wq('number-word',NUM,'活動：ゆびを おりながら、英語で 1から 10まで 数えよう。'));
    if(stage>=2){
      const groups=[
        ['animal-word',[['dog','いぬ'],['cat','ねこ'],['bird','とり'],['fish','さかな'],['rabbit','うさぎ'],['monkey','さる'],['bear','くま'],['horse','うま']]],
        ['food-word',[['apple','りんご'],['banana','バナナ'],['milk','ぎゅうにゅう'],['egg','たまご'],['rice','ごはん']]],
        ['item-word',[['book','本'],['pen','ペン'],['bag','かばん'],['cap','ぼうし'],['ball','ボール'],['pencil','えんぴつ']]],
        ['body-word',[['hand','て'],['eye','め'],['ear','みみ'],['mouth','くち'],['nose','はな'],['foot','あし']]]
      ];
      Q.push(()=>wq(...pick(groups),'活動：ことばの 絵を かいて、英語で 言おう。'));
      Q.push(()=>wq(...pick(groups),'活動：えらんだ ことばと べつの ことばを 1つずつ 英語で 言おう。'));
    }
    if(stage>=3){
      const greetings=[
        ['greet-scene','あさ 会ったときの あいさつは？','Good morning.',['Good night.','Thank you.','Goodbye.'],'あさの あいさつは Good morning. だよ。'],
        ['greet-scene','ねる まえの あいさつは？','Good night.',['Good morning.','Hello.','Thank you.'],'ねる まえは Good night. だよ。'],
        ['courtesy','「ありがとう」を 英語で いうと？','Thank you.',['Sorry.','Hello.','Goodbye.'],'ありがとうは Thank you. だよ。'],
        ['greet-scene','わかれる ときの あいさつは？','Goodbye.',['Hello.','Good morning.','Thank you.'],'わかれる ときは Goodbye. だよ。'],
        ['greet-scene','「こんにちは」に あたる あいさつは？','Hello.',['Goodbye.','Good night.','Sorry.'],'こんにちはは Hello. だよ。'],
        ['ask-profile','なまえを きく いいかたは？','What is your name?',['How are you?','How old are you?','What color do you like?'],'なまえを きくときは What is your name? だよ。'],
        ['ask-profile','「げんきですか」と きく いいかたは？','How are you?',['What is your name?','Good night.','See you.'],'げんきかどうかは How are you? と きくよ。'],
        ['greet-scene','夕方、いっしょに 遊んだ 友だちに「またね」と いうには？','See you.',['Hello.','Good morning.','Thank you.'],'See you. は また 会いたい 友だちと わかれる ときの あいさつだよ。'],
        ['courtesy','「ごめんなさい」を 英語で いうと？','Sorry.',['Hello.','Thank you.','See you.'],'あやまる ときは Sorry. だね。おれいを いう ときと つかいわけよう。'],
        ['ask-profile','「なんさいですか」と きく いいかたは？','How old are you?',['How are you?','What is your name?','What color do you like?'],'年を きく ときは How old で はじめるよ。How are you? は げんきか どうかを きくよ。']
      ];
      Q.push(()=>mc(...pick(greetings),true,'活動：家の人と役を交代しながら、あいさつと名前をたずねる会話をしよう。'));
    }
    if(stage>=4){
      const phrases=[
        ['say-like',[['I like apples.','わたしは りんごが すきです。'],['I like bananas.','わたしは バナナが すきです。'],['I like cats.','わたしは ねこが すきです。'],['I like blue.','わたしは あおが すきです。']]],
        ['say-have',[['I have a dog.','わたしは いぬを かっています。'],['I have a cat.','わたしは ねこを かっています。'],['I have a ball.','わたしは ボールを もっています。'],['I have a pen.','わたしは ペンを もっています。']]],
        ['say-mine',[['This is my book.','これは わたしの 本です。'],['This is my cap.','これは わたしの ぼうしです。'],['This is my pencil.','これは わたしの えんぴつです。'],['This is my ball.','これは わたしの ボールです。']]],
        ['say-can',[['I can swim.','わたしは およげます。'],['I can jump.','わたしは ジャンプできます。'],['I can sing.','わたしは うたえます。'],['I can dance.','わたしは おどれます。']]]
      ];
      Q.push(()=>wq(...pick(phrases),'活動：ものを 見せたり、うごきを まねたり しながら、自分のことを 英語で 言おう。'));
    }
    if(stage>=5){
      const replies=[
        ['How are you?','I am fine.',['Good night.','My name is Ken.','Thank you.'],'元気か きかれたら、今の ちょうしを こたえるよ。'],
        ['What is your name?','My name is Ken.',['I am ten.','Good morning.','I like blue.'],'name は 名まえ。自分の 名まえを 言おう。'],
        ['What color do you like?','I like blue.',['I am fine.','See you.','It is a dog.'],'color は 色。すきな 色を 言おう。'],
        ['What animal do you like?','I like cats.',['I like apples.','I am nine.','My name is Ken.'],'animal は どうぶつ。すきな どうぶつを 言おう。'],
        ['What fruit do you like?','I like bananas.',['I like dogs.','I like green.','I can swim.'],'fruit は くだもの。すきな くだものを 言おう。']
      ];
      Q.push(()=>{
        const [ask,reply,others,why]=pick(replies);
        return mc('reply-detail','しつもん「'+ask+'」に あう こたえは？',reply,others,why+ask+' には '+reply+' と こたえるよ。',true,'活動：質問する人と答える人に分かれ、3往復の会話をしてから役を交代しよう。');
      });
    }
    // Keep the chance of practising a skill independent of how many scenes it has.
    if(!this._eigoScenes)this._eigoScenes=[
      {
        'request-color':[
          ['あおい 色えんぴつを かりたいよ。「□, please.」の □は？','Blue',['Red','Black','White'],'Blue は あお。Blue, please. で あおを おねがい できるよ。','ほしい 色を かえて、さいごに please を つけよう。'],
          ['きいろの クレヨンを かりたいよ。「□, please.」の □は？','Yellow',['Green','White','Brown'],'Yellow は きいろ。おねがい するときは 色の あとに please を つけるよ。','すきな 色の クレヨンを かりる まねを しよう。'],
          ['みどりの カードが ほしいよ。「□, please.」の □は？','Green',['Blue','Red','Black'],'Green は みどり。Green, please. で みどりを おねがい できるよ。','べつの 色の カードも おねがい してみよう。']
        ],
        'request-number':[
          ['カードは 何まい ほしい？ 3まい ほしい ときは？','Three, please.',['Two, please.','Five, please.','Ten, please.'],'Three は 3。ほしい 数を はじめに 言おう。','ゆびを 3本 出して、数を 言おう。'],
          ['シールを 何まい にする？ 5まい おねがい するには？','Five, please.',['Four, please.','Six, please.','Nine, please.'],'Five は 5。ほしい 数を 言ってから please を つけよう。','シールを 4まいに かえて 言おう。'],
          ['色えんぴつが 8本 ほしい ときは、何と 言う？','Eight, please.',['Two, please.','Seven, please.','Ten, please.'],'Eight は 8。何本 ほしいかを はじめに 言うよ。','ほしい 数を 指で 見せながら おねがい しよう。']
        ],
        'count-forward':[
          ['one, two, three と かぞえたよ。つぎは？','four',['one','five','six'],'three は 3。その つぎの 4は four だよ。','one から five まで リズムに のって 言おう。'],
          ['four, five, six と かぞえたよ。つぎは？','seven',['five','six','eight'],'six は 6。ひとつ ふえた 7は seven だよ。','four から eight まで ゆびで かぞえよう。'],
          ['seven, eight, nine と かぞえたよ。つぎは？','ten',['six','eight','nine'],'nine は 9。もう 1本 ゆびを ひらくと 10。英語で ten だよ。','ゆびを 1本ずつ ひらいて、さいごまで かぞえよう。']
        ]
      },
      {
        'color-and-item':[
          ['あかい りんごの カードを えらびます。どの ことばが ぴったり？','red apple',['red pen','green apple','green pen'],'red は あか、apple は りんご。色を 先に 言うよ。','りんごの 色を かえて 言おう。'],
          ['あおい かばんの カードを さがそう。どの ことばが ぴったり？','blue bag',['black bag','blue cap','black cap'],'blue は あお、bag は かばん。色と ものの 両方を 合わせよう。','かばんを ぼうしに かえて 英語で 言おう。'],
          ['しろい うさぎの 絵に 合う ことばは？','white rabbit',['white cat','brown rabbit','brown cat'],'white は しろ、rabbit は うさぎ。色を 先に、どうぶつを あとに 言うよ。','ちゃいろの うさぎなら 何と 言うか 試そう。']
        ],
        'number-and-item':[
          ['いぬが 2ひき いる 絵です。どの ことばが ぴったり？','two dogs',['three dogs','two cats','three cats'],'two は 2。dog は いぬ。2ひきなので dogs と 言うよ。','dogs と cats の さいごの 音を よく きこう。'],
          ['ねこが 3びき いる 絵に 合う ことばは？','three cats',['two cats','three dogs','two dogs'],'three は 3、cat は ねこ。3びき いるので cats と 言うよ。','ねこの 数を かえて 言ってみよう。'],
          ['机に ペンが 4本 あるよ。数と ものが 合うのは？','four pens',['five pens','four books','five books'],'four は 4、pen は ペン。4本 あるので pens と 言うよ。','手もとに ある ペンを かぞえて 英語で 言おう。']
        ],
        'request-food':[
          ['朝ごはんで、ぎゅうにゅうを おねがい したい。何と 言う？','Milk, please.',['Rice, please.','A banana, please.','An egg, please.'],'ぎゅうにゅうは milk。ほしい ものの あとに please を つけよう。','べつの 食べものでも おねがい してみよう。'],
          ['おやつに りんごを ひとつ おねがい するには？','An apple, please.',['A banana, please.','Milk, please.','An egg, please.'],'りんごは apple。ひとつの りんごは an apple と 言うよ。','べつの くだものを ひとつ おねがい しよう。'],
          ['おひるに ごはんを おねがい したい。何と 言う？','Rice, please.',['An egg, please.','A banana, please.','Milk, please.'],'ごはんは rice。Rice, please. で ごはんを おねがい できるよ。','食べたい ものを かえて 言ってみよう。']
        ]
      },
      {
        'courtesy':[
          ['友だちに ぶつかって しまったよ。「ごめんね」と 言うには？','Sorry.',['Hello.','Thank you.','Goodbye.'],'あやまりたい ときは Sorry. と 言うよ。','あやまる ときと おれいを 言う ときの ことばを 言い分けよう。'],
          ['おとした ペンを 友だちが ひろって くれたよ。おれいを 言うには？','Thank you.',['Good morning.','Sorry.','See you.'],'手つだって もらったら、おれいの Thank you. を つかおう。','ペンを わたす 人と もらう 人を 交代しよう。']
        ],
        'greet-and-ask':[
          ['「おはよう」と 言ってから 名まえを きこう。どの じゅん？','Good morning. What is your name?',['Good morning. How are you?','Good night. What is your name?','Hello. How old are you?'],'朝の あいさつは Good morning. だね。name が 入ると 名まえを きけるよ。','あいさつと しつもんの あいだで、ひといき おこう。'],
          ['「こんにちは」と 言ってから、げんきか きこう。どの じゅん？','Hello. How are you?',['Hello. How old are you?','Good night. How are you?','Hello. What is your name?'],'Hello. で あいさつした あと、How are you? で ちょうしを きくよ。','あさ 会った ときの あいさつに かえてみよう。'],
          ['あさ「おはよう」と 言ってから、年を きこう。どの じゅん？','Good morning. How old are you?',['Good morning. How are you?','Good night. How old are you?','Hello. What is your name?'],'あさの あいさつの あと、How old で 年を きくよ。','年の かわりに 名まえを きいてみよう。']
        ],
        'ask-profile':[
          ['友だちの 年を ききたいよ。どの しつもん？','How old are you?',['How are you?','What is your name?','What color do you like?'],'How are you? は げんきか どうか。old を 入れると 年を きけるよ。','old が ある ときと ない ときを ききくらべよう。'],
          ['はじめて 会った 友だちの 名まえを 知りたいな。どの しつもん？','What is your name?',['How old are you?','How are you?','What color do you like?'],'name は 名まえ。What is your name? で 相手の 名まえを きけるよ。','名まえを きいたら、自分の 名まえも 言ってみよう。']
        ]
      },
      {
        'say-like':[
          ['「すきな 色は みどりです」と つたえるには？','I like green.',['I like blue.','I like apples.','I have a green pen.'],'すきな ものは I like の あと。みどりは green だね。','green を 自分の すきな 色に かえよう。'],
          ['「わたしは いぬが すきです」と つたえるには？','I like dogs.',['I like cats.','I have a dog.','I have a cat.'],'すきな ものを 言う ときは I like。いぬの ことを dogs と 言うよ。','すきな どうぶつに かえて 言おう。']
        ],
        'say-have':[
          ['かばんの 中に 本が 1さつ。もっている ものを つたえるには？','I have a book.',['I like books.','I have a pen.','I like pens.'],'I have で もっている ものを つたえるよ。すきな ものなら I like だね。','本を ペンに かえて 言おう。'],
          ['手に ボールが ひとつ。もっていることを つたえるには？','I have a ball.',['I like balls.','I have a cap.','I like caps.'],'ボールを もっている ときは I have a ball. だよ。すきか どうかとは わけて 言おう。','もっている ものを 見せながら 言おう。']
        ],
        'say-can':[
          ['「わたしは 走れます」と できる ことを 言うには？','I can run.',['I can swim.','I like dogs.','I have a ball.'],'できる ことは I can の あと。走るは run、およぐは swim だよ。','走る まねを しながら 言おう。'],
          ['「わたしは うたえます」と できる ことを 言うには？','I can sing.',['I can swim.','I like songs.','I can run.'],'できる ことは I can の あと。うたうは sing と 言うよ。','できる ことを 身ぶりと いっしょに 言おう。']
        ],
        'say-mine':[
          ['自分の かばんを さして「これは わたしの かばんです」と 言うには？','This is my bag.',['This is my cap.','This is my book.','This is your bag.'],'my は「わたしの」、bag は「かばん」。だれの ものかにも 気を つけよう。','自分の ものを さして、This is my に つづけよう。'],
          ['自分の ぼうしを さして「これは わたしの ぼうしです」と 言うには？','This is my cap.',['This is your cap.','This is my bag.','This is your bag.'],'わたしの ものには my を つかうよ。ぼうしは cap。二つを つなげて みよう。','ぼうしを 本に かえて 言ってみよう。']
        ]
      },
      {
        'reply-age':[
          ['How old are you? と きかれたよ。8さいの 子に なって こたえよう。','I am eight.',['I am nine.','I am fine.','My name is Ken.'],'How old で 年を きいているね。8は eight だよ。','9さいの 子なら 何と こたえるか 言おう。'],
          ['How old are you? と きかれたよ。10さいの 子に なって こたえよう。','I am ten.',['I am nine.','I am fine.','I like ten.'],'How old は 年を きく ことば。10さいなら I am ten. だよ。','自分の 年に かえて こたえよう。']
        ],
        'reply-preference':[
          ['Do you like apples? と きかれたよ。りんごが すきなら？','Yes, I do.',['No, I do not.','Yes, I can.','No, I cannot.'],'Do you like で すきか きかれたら、すきな ときは Yes, I do. と こたえるよ。','apples を bananas に かえて、きく 人と こたえる 人の りょうほうを やってみよう。'],
          ['Do you like milk? と きかれたよ。ぎゅうにゅうが すきでは ない ときは？','No, I do not.',['Yes, I do.','No, I cannot.','Yes, I can.'],'Do で すきか きかれたら、すきでは ない ときは No, I do not. で こたえるよ。','すきな ときの こたえも 言おう。']
        ],
        'reply-ability':[
          ['Can you swim? と きかれたよ。およげない と こたえるには？','No, I cannot.',['Yes, I can.','Yes, I do.','No, I do not.'],'Can you で できるかを きいているね。できない ときは No, I cannot. だよ。','できる ときの こたえも 言おう。'],
          ['Can you dance? と きかれたよ。おどれる と こたえるには？','Yes, I can.',['No, I cannot.','Yes, I do.','No, I do not.'],'Can で できるか きかれたら、できる ときは Yes, I can. だね。','おどれない ときは 何と こたえるか 言ってみよう。']
        ],
        'ask-from-answer':[
          ['友だちが I like red. と こたえました。すきな 色を きいたのは どれ？','What color do you like?',['What is your name?','How old are you?','How are you?'],'red は 色の ことば。color と like の 両方が 入った しつもんを さがそう。','すきな 色を きいて、こたえる れんしゅうを しよう。'],
          ['友だちが My name is Ken. と こたえたよ。名まえを きいたのは どれ？','What is your name?',['How old are you?','How are you?','What color do you like?'],'Ken は 人の 名まえ。name が 入った しつもんと つながるよ。','名まえを かえて、しつもんと こたえを つなげよう。'],
          ['友だちが I am nine. と こたえたよ。年を きいたのは どれ？','How old are you?',['How are you?','What is your name?','What animal do you like?'],'nine は 9。9さいと こたえたので、年を たずねる How old が 合うよ。','年を かえて、きく 人と こたえる 人を 交代しよう。']
        ]
      }
    ];
    for(const [skill,scenes] of Object.entries(this._eigoScenes[stage-1])){
      Q.push(()=>{
        const [pr,ans,pool,ex,activity]=pick(scenes);
        return mc(skill,pr,ans,pool,ex,true,'活動：'+activity);
      });
    }
    const q=this.practiceVariant(p,Q);q.difficulty=stage;return q;}
""";
    }
}
