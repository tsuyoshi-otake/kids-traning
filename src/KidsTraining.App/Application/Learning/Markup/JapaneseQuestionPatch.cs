namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildJapaneseQuestionScript()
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
  // The list is sorted by reading. Without an order of its own, 医 委 意 never form a group.
  const items=focused.length?focused:this.memoryRows(this.topicStat(p,'kokugo'),this.shuffle(use),
    x=>({topic:'kokugo',subtype:'reading',word:x.word||x.k}),{every:current});
  const it=items[this.rand(0,items.length-1)];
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
  const letters=kind=>(kind==='alphabet'?alphabet:kind==='romaji'?romaji:hira).map(pair=>({kind,pair}));
  const asked=({kind,pair})=>({topic:'moji',subtype:kind,prompt:promptFor(kind,pair)});
  const every=['hiragana','katakana','alphabet','romaji'].flatMap(letters);
  // A letter that was missed on another level is still practised on this one.
  let [letter]=this.practiceCandidates(p,every,asked);
  const words=kinds.includes('kotoba')&&p._practiceFocus===this.practiceCode({topic:'moji',subtype:'kotoba'});
  let subtype=letter?.kind||(words?'kotoba':kinds[this.rand(0,kinds.length-1)]);
  if(!letter&&subtype!=='kotoba'){
    const rows=this.memoryRows(this.topicStat(p,'moji'),every.filter(x=>x.kind===subtype),asked,{every});
    letter=rows[this.rand(0,rows.length-1)];
    subtype=letter.kind;
  }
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
  ];const it=W[this.rand(0,W.length-1)];return{topic:'moji',mode:'choices',subtype:'kotoba',prompt:it[4]+'。ただしい かきかたは どれ？',answer:it[0],choices:this.shuffle(it.slice(0,4)),explanation:'ただしくは 「'+it[0]+'」と かくよ。'};}if(subtype==='romaji'){const it=letter.pair,input=it[2]||'',spell=it[0],others=this.shuffle(romaji.filter(x=>x[1]!==it[1]));return{topic:'moji',mode:'choices',subtype:'romaji',prompt:promptFor(subtype,it),answer:it[1],choices:this.shuffle([it[1]].concat(others.slice(0,3).map(x=>x[1]))),explanation:'ローマ字「'+spell+'」は 「'+it[1]+'」と よむよ。'+(input?'キーボードでは「'+input+'」でも 入力できるよ。':'')};}if(subtype==='alphabet'){const it=letter.pair,others=this.shuffle(alphabet.filter(x=>x[0]!==it[0]));return{topic:'moji',mode:'choices',subtype:'alphabet',prompt:promptFor(subtype,it),answer:it[1],choices:this.shuffle([it[1]].concat(others.slice(0,3).map(x=>x[1]))),explanation:'「'+it[0]+'」は 「'+it[1]+'」と よむよ。'};}const it=letter.pair,others=this.shuffle(hira.filter(x=>x[0]!==it[0]));if(subtype==='katakana'){return{topic:'moji',mode:'choices',subtype:'katakana',prompt:promptFor(subtype,it),answer:it[1],choices:this.shuffle([it[1]].concat(others.slice(0,3).map(x=>x[1]))),explanation:'「'+it[0]+'」は カタカナで 「'+it[1]+'」。'};}return{topic:'moji',mode:'choices',subtype:'hiragana',prompt:promptFor(subtype,it),answer:it[0],choices:this.shuffle([it[0]].concat(others.slice(0,3).map(x=>x[0]))),explanation:'「'+it[1]+'」は ひらがなで 「'+it[0]+'」。'};}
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
""";
    }
}
