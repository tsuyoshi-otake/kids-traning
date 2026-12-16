namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ActivityCoachScript = """
  activityCoachHint(q,answer,miss){
    if(!q?.skill||!(q.grade>=4&&q.grade<=9)||!['eigo','sougou','gijutsu'].includes(q.topic)||(miss!==1&&miss!==2))return '';
    const cue=(focus,step)=>(miss===1?focus:step)+'　';
    const text=String(q.prompt||''),choice=String(answer??'').trim();

    if(q.topic==='eigo'){
      switch(q.skill){
        case 'time-greeting':
          return cue('一日の いつの あいさつかな？','朝、昼、夜の どれかを 決めて、その 時間の ことばを 聞き取ろう。');
        case 'polite-response':
          return cue('お礼を 言うのかな？ お礼に 答えるのかな？ あやまるのかな？','友だちの 役と 自分の 役を 分けて、次の ひとことを 言ってみよう。');
        case 'meet-and-part':
          return cue('会った ところかな？ 帰る ところかな？','初めて 会うときと 手を ふって 帰るときの あいさつを 言い分けよう。');
        case 'ask-preference':
          return cue('好きかどうかと、何が 好きかを 聞き分けよう。','色や 季節など、知りたい ことばが 質問に 入っているか 聞いてみよう。');
        case 'ask-and-tell-time':
          return /答え/.test(text)
            ?cue('時計の 短い はりを 思いうかべよう。','時こくの 数と、その あとに つづく 音を いっしょに 聞こう。')
            :cue('知りたいのは 年かな？ 曜日かな？ 時こくかな？','「3時です」と 返せるのは どの 質問か、声に 出してみよう。');
        case 'how-are-you':
          return /答え|伝える/.test(text)
            ?cue('今の 自分は どんな ようすかな？','その ときの 顔を まねて、自分の ようすを 言う ことばを 選ぼう。')
            :cue('知りたいのは 相手の 今の ようすだね。','友だちが「元気だよ」と 返せる 聞き方を さがそう。');
        case 'ask-for-number':
          return cue('答えは「何さい」かな？「何こ」かな？','年と ものの 数では、How の すぐ あとの ことばが どう ちがうかな？');
        case 'weather':
          return cue('空を 見て 分かるのは どんな ことかな？','天気を 聞く人と 空の ようすを 答える人の どちらかを 決めよう。');
        case 'do-you-like':
          if(/答え/.test(text))return cue(/\bcan/i.test(choice)?'「できるか」を 聞かれたのかな？':'好きかどうか、どちらの 返事を したいかな？','質問の はじめの 音と、はい・いいえの あとの 音を 聞きくらべよう。');
          return cue(/^can/i.test(choice)?'できるかと、好きかは ちがうね。':'好きかどうかを 聞きたい 相手は だれかな？','「はい」「いいえ」で 返せる 聞き方か、ものの 名前も 合うかを 聞こう。');
        case 'state-preference':
          return cue('自分の 好きな ものを 言う 番だね。','「わたしは」「好き」「何を」の じゅんで、声に 出してみよう。');
        case 'count-and-name':
          return cue('何を いくつ 伝えるのかな？','品物を 一つずつ 数える まねを して、数と 品物の 名前を つなげよう。');
        case 'directions':
          return cue('体の むきを 変えるのかな？ そのまま 進むのかな？','自分の 前を 道に 見立てて、聞こえた とおりに 指を 動かそう。');
        case 'alphabet-order':
          return cue('前の文字と次の文字のどちらを探すのかな？','目じるしの文字の少し前から、順に一文字ずつ言ってみよう。');
        case 'letter-case':
          return cue('大文字に直すのかな？ 小文字に直すのかな？','元の文字を一つずつ読み、同じ名前の文字を順に合わせよう。');
        case 'double-letter':
          return cue('となり合う二文字を見よう。','左から一文字ずつずらして、同じ形が続くところで止めよう。');
        case 'birthday':
          return cue('生まれた日を聞く番かな？ 答える番かな？','名前や年と分けて、いつかを聞くことばと月を表すことばを組にしよう。');
        case 'weekday':
          return cue('曜日と月の名前を分けてみよう。','一週間の曜日を順に言って、聞かれた日に合う名前を探そう。');
        case 'school-subjects':
          return cue('時間わりに書く教科の名前を探そう。','教科を一つずつ合わせ、曜日があればそれも確かめよう。');
        case 'daily-routine':
          return cue('一日のどの場面で、何をするのかな？','まず動きを表すことば、次にいつするかを表す部分を合わせよう。');
        case 'want-to-be':
          return cue('今の仕事かな？ 将来のゆめかな？','「なりたい」と「何に」を分けて、仕事の名前の前に置くことばを考えよう。');
        case 'build-introduction':
          return cue('初めて会う人に自分の何を知ってほしいかな？','名前、好きなこと、できることに分け、まだ話していないことを足そう。');
        case 'read-introduction':
          return cue('「好き」と「できる」を分けて読もう。','話す人ごとに、好きなものとできることを別々にメモしよう。');
        case 'follow-up-question':
          return cue('その人が話したのは、何についてかな？','その話題のまま、次に知りたいことを一つ決めて質問を選ぼう。');
        case 'past-event-detail':
          return cue('行った場所と、そこでしたことを分けよう。','二つの動きをつなぐ語の後ろを読んで、したこととその相手や物を探そう。');
        case 'want-destination':
          return cue('行く先を聞かれているね。','行きたいと伝える部分を見つけ、その後ろが場所の名前か確かめよう。');
        case 'want-action':
          return cue('やってみたいのは、どんな動きかな？','「したい」の後ろを読み、何をどうしたいのかを組にしてみよう。');
        case 'main-topic':
          return cue('いくつかの文に共通する話題は何かな？','最初の文と後の文をつなげて、全体に短い題をつけてみよう。');
        case 'read-location':
          return cue('場所の名前がいくつ出てくるかな？','「近く」「となり」の目じるしになる場所を探し、同じ文の初めに戻ろう。');
        case 'show-interest':
          return cue('相手の話にどんな気持ちを返したいかな？','話を聞いた感想か、自分も同じだという返事かを分けて考えよう。');
        case 'ask-to-clarify':
          return cue('聞き取りにくかったとき、何をお願いしたいかな？','回数を変えるのか、話す速さを変えるのかを決めてお願いしよう。');
        case 'sentence-conventions':
          return cue('声に出すと同じでも、書き方にちがいはないかな？','文の初め、語と語の間、文の終わりを指で追って見直そう。');
        case 'describe-place':
          return cue('今、どこの紹介をしているかな？','前の文の場所を思いうかべ、そこにあるものや、そこでの活動を続けよう。');

        case 'possessive-determiner':
          return cue('物の持ち主は話す人かな？ 聞く人かな？','「だれの」と物の名前を組にし、名前の直前に置ける形を探そう。');
        case 'subject-pronoun':
          return cue('その人たちの中に話し手もいるかな？','人数を数え、自分をふくむ場合と、ほかの人だけの場合で言い分けよう。');
        case 'plural-noun':
          return cue('空らんの前の数に注目しよう。','一つのときと二つ以上のときで、物の名前の終わりを比べよう。');
        case 'do-question':
          return cue(/^are\b/i.test(choice)?'気持ちや動作を表す動詞が別にあるね。':'ふだんのことを相手に聞く文だね。','「あなたは～する」という文を作り、質問にするとき何を前に足すか考えよう。');
        case 'event-order':
          return cue('二つの動作をつなぐ語に注目しよう。','それぞれの動作を「先」「後」の二つの箱に置き、聞かれた方を読もう。');
        case 'give-permission':
          return cue('相手は何をしてもよいか聞いているね。','実際に動くのはどちらかを決めて、その人が安心して始められる返事を探そう。');
        case 'meeting-details':
          return cue('集合の指示と持ち物の指示を分けよう。','集まるように伝える文から、場所と時刻を一つずつ拾おう。');
        case 'invitation-response':
          return cue('誘った人と返事をした人を区別しよう。','返事の中で、先に入っている予定と、会える日や時刻を分けて読もう。');
        case 'planned-future':
          return cue('予定を表す部分はすでにどこまで書かれているかな？','予定を表すまとまりの後ろに、動作を表す語の元の形を置いて読もう。');
        case 'will-offer':
          return cue('前からの予定かな？ 今、決めたことかな？','困っている相手の言葉を読み、自分が今からどんな手助けをするか考えよう。');
        case 'infinitive-form':
          return cue('「～するために」「～したい」の動作に注目しよう。','動詞を元の形にして、目的や希望を表すときにその前につく語を考えよう。');
        case 'gerund-object':
          return cue('楽しんでいるのは、どんな動作かな？','動作を「～すること」というまとまりに変え、楽しむという動詞の後に続けよう。');
        case 'no-obligation':
          return cue('「必要がある」というまとまりはどこかな？','「する必要」と「することの禁止」を分け、何を打ち消しているか考えよう。');
        case 'equal-comparison':
          return cue('差があるのかな？ 同じくらいかな？','同じ語に挟まれた部分には、強さを変えずに性質や速さを入れてみよう。');
        case 'superlative-form':
          return cue('比べる数と、その中の何番目を言いたいかに注目しよう。','長い形容詞の前にどの語を足すと、全体の中で一番だと表せるかな？');
        case 'preference-between-two':
          return cue('質問の後半にある二つの候補を見つけよう。','好きな方を一つ選び、もう一方と比べて好きだと伝わるか確かめよう。');
        case 'if-condition':
          return /what if/i.test(text)
            ?cue('予定どおりにできなくなるのは、どんなときかな？','もとの計画をその条件に当てはめ、場所や日を変えてできる案を探そう。')
            :cue('条件を示す語が文のどこにあるかな？','「もし～なら」の部分と「そのときすること」を分けて読もう。');
        case 'identify-opinion':
          return cue('事実と、話し手の考えを分けよう。','「私は～と思う」の目じるしを探し、何をそう思うのかを読み取ろう。');
        case 'arrival-time':
          return cue('開始や出発の時刻と、集合の時刻は同じかな？','早く来てほしい分だけ時計を戻そう。時をまたぐときは60分で考えよう。');
        case 'present-perfect-form':
          return cue('過去に始まって今につながる形を探そう。','主語に合う助動詞を決め、その後ろの動詞が過去分詞か見直そう。');
        case 'perfect-experience':
          return cue('一度の出来事かな？ これまでのことかな？','生まれてから今までの時間を線にして、その中で何をしたかを考えよう。');
        case 'perfect-completion':
          return text.includes('□')
            ?cue('もう終わったかを聞く文かな？ まだだと伝える文かな？','疑問文と否定文のどちらでも、文の最後に置ける完了の目じるしを探そう。')
            :cue('動作が今のどれくらい前に起きたかに注目しよう。','動作を表す語のすぐ前のことばを手がかりに、今の様子を思い浮かべよう。');
        case 'perfect-progressive':
          return cue('動作は終わったのかな？ 今も続いているのかな？','続いている動作を進行形で表し、過去と今をつなぐ完了の形と合わせよう。');
        case 'perfect-result':
          return cue('どこへ行ったかと、今どこにいるかを結びつけよう。','家を出てからの動きを図にして、帰ってきたことまで示されているか考えよう。');
        case 'indirect-question':
          return cue('質問の中にもう一つ短い文が入っているね。','外側の質問をいったん隠し、内側の疑問詞の後は普通の文の語順で読もう。');
        case 'unreal-present':
          return cue('本当に起きたことかな？ 今とちがう場面の想像かな？','今の事実と、もしそうならと思うことを並べ、動詞の形や話す目的を考えよう。');
        case 'survey-summary':
          return cue('調べた全員の数と、ある答えを選んだ人の数を分けよう。','英文を「何人のうち何人」と読み直し、人数も答えの内容も合うか確かめよう。');
        case 'updated-schedule':
          return cue('最初の案内の後で何が変わったかな？','場所と時刻を別々にメモし、新しい知らせで変わった所だけを書き直そう。');
        default:return '';
      }
    }

    if(q.skill==='private-data')return cue('結果を伝えるために、本当に必要な情報はどれかな？','名前を隠しても、残った情報を組み合わせて一人にしぼれないか確かめよう。');
    if(q.topic==='sougou'){
      switch(q.skill){
        case 'next-question':
          return cue('うまくいったことと、まだこまっていることを分けよう。','まだ分からないことを一つ選び、次に何を試せばたしかめられるか考えよう。');
        case 'choose-records':
          return cue('何と何をくらべたいのかな？','表を作るつもりで、数のとなりにどんな見出しがいるか考えよう。');
        case 'survey-question':
          return cue('知りたいのは数かな？ 気持ちや、実際にあったことかな？','自分で答えてみて、決めつけずに知りたいことを一つずつ聞けるか試そう。');
        case 'target-audience':
          return cue('だれが使うときのことを知りたいのかな？','その人の学年や、使ったことがあるかを考えて、聞く相手とくらべよう。');
        case 'order-records':
          return cue('多い順と少ない順のどちらかな？','名前と数を組にして、一番目の数から並べ、となりの数とくらべよう。');
        case 'total-records':
          return cue('何日分を合わせるのかな？','日ごとの数に一つずつ指をあてて、ぬけや重なりがないように足そう。');
        case 'missing-records':
          return cue('数が書いていないところは、どんな意味かな？','数えて一つもなかった日と、数えなかった日を表で見分けられるかな？');
        case 'repeat-study':
          return cue('今の結果は、いつ、だれを調べたものかな？','次に調べたい日や人だけを変え、数え方をそろえられる方法を考えよう。');
        case 'test-usability':
          return cue('使う人が何をできたら、使いやすいと言えるかな？','同じことをしてもらい、できた人の数やかかった時間のどれが役立つか考えよう。');
        case 'unit-rate':
          return cue('「一日あたり」「一人あたり」の一つ分に注目しよう。','合計がいくつ分かを見つけ、その数で同じ大きさに分けてみよう。');
        case 'part-and-whole':
          return /何まい/.test(text)
            ?cue('100％にあたるのは、いつのまい数かな？','割合を小数に直して、もとにするまい数にかけてみよう。')
            :cue('全体はいくつで、そのうち注目するのはいくつかな？','全体を一つにまとめてから、注目する数を全体の数で割ろう。');
        case 'unusual-record':
          return cue('ほかの日や月と大きくちがう数はどれかな？','その数が出た日や月に、いつもとちがうことがなかったか調べよう。');
        case 'remaining-count':
          return cue('全体の数と、すでに分かっている部分の数を分けよう。','分かっている部分を先に足し、全体からその分を取りのぞこう。');
        case 'current-source':
          return cue('その情報は、今も同じかな？','出した人と日づけをくらべ、今、使える内容かを新しい知らせでたしかめよう。');
        case 'multiple-responses':
          return cue('一人でいくつまで選べるのかな？','一人が二つ選んだとき、人数と答えの数がそれぞれいくつ増えるか考えよう。');
        case 'report-process':
          return cue('結果を読んだ人が、同じ調査をやり直せるかな？','問いから結論まで順にたどり、調べ方や根拠がぬけていないか見直そう。');
        case 'user-feedback':
          return cue('使った人が困ったのは、どの場面かな？','その人が「どこで、何に困ったか」を整理し、どこを直すと役立つか考えよう。');
        case 'read-timetable':
          return cue('出発する時刻と、次の便までの長さを分けよう。','隣り合う二つの時刻の差を出そう。時をまたぐときは、まず次の00分まで数えよう。');
        case 'center-values':
          return cue('真ん中の数を探す方法と、等しく分ける方法があるね。','小さい順に並べたときの中央の値と、合計を個数で割った値を別々に求めよう。');
        case 'point-difference':
          return cue('「何倍」かな？ 「何ポイントの差」かな？','同じ目盛りの上に二つの百分率を置き、離れている分を読み取ろう。');
        case 'avoid-double-counting':
          return cue('両方に当てはまる人を、何回数えているかな？','二つの輪を重ねて数を書き、重なる部分が一回分だけ残るようにしよう。');
        default:return '';
      }
    }

    switch(q.skill){
      case 'check-sources':
        return cue('記事の数と、もとの資料の数は同じかな？','どこから写したかをたどり、別に調べた情報でも確かめられるか考えよう。');
      case 'material-properties':
        return cue('その製品を、どこでどのように使うかな？','使うときに必要なことを一つずつ挙げ、材料のどんな性質が役立つか結びつけよう。');
      case 'unit-cost':
        return cue('材料一つから同じ数だけ作れるかな？','それぞれの代金を作れる個数で割り、同じ一個分で比べよう。');
      case 'save-materials':
        return cue('材料のうち、まだ役立つのはどの部分かな？','使い続けられる部分と捨てる部分を分け、捨てる量がどう変わるか比べよう。');
      case 'design-dimensions':
        return cue('図のどこからどこまでが部品の長さかな？','両端を線で示し、部品と空きに分けて長さと単位を図に入れよう。');
      case 'design-goal':
        return cue('だれの、どんな困りごとを解決したいのかな？','完成した物で何ができればよいか、試して分かる言葉にしてみよう。');
      case 'controlled-test':
        return cue('効果を知りたいのは、何を変えたことかな？','二つの試し方を並べ、調べたいところ以外にも差がないか見直そう。');
      case 'measure-growth':
        return cue('同じ植物の変化を、何で確かめるかな？','前の記録と並べ、測り方や周りの条件の違いが結果に影響しないか考えよう。');
      case 'growth-change':
        return cue('高さと葉の数を分けて、前後の記録を見よう。','同じもの同士で差を計算し、変わらなかったものも記録しよう。');
      case 'missing-reading':
        return cue('測った結果がゼロのときと、測れなかったときは同じかな？','あとで記録を読む人が、測った値と予想した値を見分けられるか考えよう。');
      case 'energy-conversion':
        return cue('その機器は何のために使うのかな？','何を受け取り、どんな働きに変えるかを矢印でつなげよう。');
      case 'energy-efficiency':
        return cue('入ってきたエネルギーのうち、何が目的に役立ったかな？','入った量を全体として、役立った分がどれだけをしめるか考えよう。');
      case 'energy-use':
        return cue('電力と使う時間の両方を見よう。','それぞれの電力と時間をかけて、同じ単位で比べよう。');
      case 'sensor-control':
        return cue('周りの何が変わると、装置の動きが変わるかな？','周りの様子から装置の動きまでをたどり、途中で何を判断するか考えよう。');
      case 'condition-boundary':
        return cue('条件の境目とぴったり同じ値だね。','境目の数を数直線に書き、その点を含む言い方かどうか確かめよう。');
      case 'sensor-log':
        return cue('変化を表すグラフの横と縦には何を書くかな？','点を一つ打つのに必要な記録を考え、どの間隔で集めるか決めよう。');
      case 'sharing-permission':
        return cue('だれに何をしてほしい資料かな？','相手ごとに、見るだけでよいか、書きかえる必要もあるかを整理しよう。');
      case 'change-log':
        return cue('後から前の版との違いをたどれるかな？','直す前と後を並べ、いつ何のために直したかが読み取れるか確かめよう。');
      case 'design-constraints':
        return cue('必ず守る条件は何かな？ 境目の値も見よう。','条件を一つずつ書き出し、案や試験ごとに全部を満たすか印をつけよう。');
      case 'accessible-design':
        return cue('今の方法を使いにくい人はどこで困るかな？','その手がかりや機器が使えない場面を想像し、同じ目的を果たせる方法を探そう。');
      case 'lifetime-cost':
        return cue('一度だけ払う費用と、毎年払う費用を分けよう。','毎年の費用に年数をかけ、最初の費用を一度だけ足して比べよう。');
      case 'user-needs':
        return cue('使う人や場面が変わると、何が違ってくるかな？','利用者ごとに「いつ、何をしようとして、どこで困るか」を並べてみよう。');
      case 'design-tradeoffs':
        return cue('便利になる一方で、何か負担も増えないかな？','同じ目的で使うときの良い点と気になる点を挙げ、費用や周りへの影響も比べよう。');
      case 'mean-time':
        return cue('同じ作業を何回試したのかな？','全部の秒数を足して、試した回数で等しく分けよう。');
      case 'test-record':
        return cue('うまくいかなかったときの様子を後からたどれるかな？','同じ試験をやり直すつもりで、試し方と起きたことを組にしてみよう。');
      case 'product-life':
        return cue('一部が傷んだら、残りの部分はどうなるかな？','数年後に直したいときに、どんな部品や助けが必要か考えよう。');
      case 'check-benefits':
        return cue('最初に何を良くしたくて取り入れたのかな？','目標に合う数字を決めて、使う前と後で同じ条件で測れるか考えよう。');
      default:return '';
    }
  }
""";
}
