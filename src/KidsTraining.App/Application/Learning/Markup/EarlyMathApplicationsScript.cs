namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // Keep story practice, worked examples and follow-up questions on the existing skill.
    private const string EarlyMathApplicationsScript = """

  addEarlyStoryApplications(p,g,stage,story,builders){
    // Generate numbers only for the chosen scene. A focused retry can go straight
    // to its skill rather than having to rediscover it in the whole story pool.
    const scenes=[];
    const add=(subtype,examples,generate)=>{
      for(const [unit,prompt] of examples){
        const ask=(values,result,why)=>{
          const [a,b,c]=values;
          let visual;
          if(subtype==='story-join')visual={a,b,unit};
          if(subtype==='story-shortage')visual=b===undefined?{a:10,b:a,unit}:{a,b,unit};
          if(subtype==='story-two-changes')visual={start:a,off:b,on:c,unit};
          if(subtype==='story-change-money')visual={a,b,total:c??100};
          if(subtype==='story-combine'||subtype==='story-remainder-round-up')visual={a,b};
          if(subtype==='story-tens')visual={a,b,subtract:g===2};
          if(subtype==='story-product-left'||subtype==='story-share-after')visual={a,b,c};
          return {...story(prompt(...values),result,why+result+unit+'。',visual),subtype};
        };
        scenes.push({subtype,build:()=>generate(ask)});
      }
    };
    if(g===1){
      if(stage===1)add('story-join',[
        ['こ',(a,b)=>'たまいれで あかい たまが '+a+'こ、しろい たまが '+b+'こ はいったよ。あわせて なんこ？'],
        ['まい',(a,b)=>'こうえんで きいろい はを '+a+'まい、あかい はを '+b+'まい ひろったよ。ぜんぶで なんまい？'],
        ['こ',(a,b)=>'おべんとうに ミニトマトを '+a+'こ いれたよ。あと '+b+'こ いれると ぜんぶで なんこ？']
      ],ask=>{
        const a=this.rand(2,7),b=this.rand(1,Math.min(4,10-a));
        return ask([a,b],a+b,'ふたつの かずを あわせよう。'+a+' から '+b+'だけ すすむよ。'+a+' + '+b+' = ');
      });
      if(stage===2)add('story-shortage',[
        ['こ',a=>'たまごの パックは 10こで いっぱい。いま '+a+'こ はいって いるよ。あと なんこ はいる？'],
        ['こ',a=>'スタンプを 10こ あつめると シールが もらえるよ。いま '+a+'こ。あと なんこ？'],
        ['こ',a=>'さかなの えさを 10こ あげます。もう '+a+'こ あげました。あと なんこ あげる？']
      ],ask=>{
        const a=this.rand(2,8);
        return ask([a],10-a,'10に なるまで あと いくつかな。10から '+a+'を ひこう。10 − '+a+' = ');
      });
      if(stage===3)add('story-join',[
        ['まい',(a,b)=>'えを あさに '+a+'まい、ひるに '+b+'まい かいたよ。あわせて なんまい？'],
        ['こ',(a,b)=>'いちごを わたしが '+a+'こ、おとうとが '+b+'こ とったよ。ふたりで なんこ？'],
        ['こ',(a,b)=>'すなばに やまが '+a+'こ あるよ。あと '+b+'こ つくると ぜんぶで なんこ？']
      ],ask=>{
        const a=this.rand(6,9),toTen=10-a,b=this.rand(toTen+1,9);
        return ask([a,b],a+b,b+'を '+toTen+'と '+(b-toTen)+'に わけるよ。'+a+' + '+toTen+' = 10。10 + '+(b-toTen)+' = ');
      });
      if(stage===4)add('story-shortage',[
        ['まい',(a,b)=>'かざりに おりがみが '+a+'まい いるよ。いま '+b+'まい。あと なんまい いる？'],
        ['こ',(a,b)=>'ゆきだまを '+a+'こ つくりたいな。もう '+b+'こ できたよ。あと なんこ つくる？'],
        ['こ',(a,b)=>'おみせに ケーキを '+a+'こ ならべます。もう '+b+'こ ならべました。あと なんこ？']
      ],ask=>{
        const a=this.rand(11,17),b=this.rand(a-9,9);
        return ask([a,b],a-b,a+'は 10と '+(a-10)+'。10から '+b+'を ひくと '+(10-b)+'。'+(10-b)+' + '+(a-10)+' = ');
      });
      if(stage===5)add('story-two-changes',[
        ['こ',(a,b,c)=>'かごに みかんが '+a+'こ。'+b+'こ たべて、'+c+'こ かごに いれたよ。いま なんこ？'],
        ['まい',(a,b,c)=>'トランプを '+a+'まい もって いるよ。'+b+'まい だして、'+c+'まい ひいたよ。いま なんまい？'],
        ['こ',(a,b,c)=>'みせに パンが '+a+'こ。'+b+'こ うれて、あとから '+c+'こ やいて ならべたよ。いま なんこ？']
      ],ask=>{
        const a=this.rand(10,14),b=this.rand(3,7),c=this.rand(1,6);
        return ask([a,b,c],a-b+c,'へった あとは '+a+' − '+b+' = '+(a-b)+'。ふえた ぶんを たして '+(a-b)+' + '+c+' = ');
      });
    }
    if(g===2&&stage===1)add('story-join',[
      ['人',(a,b)=>'うんどう場に 男の子が '+a+'人、女の子が '+b+'人。あわせて 何人？'],
      ['こ',(a,b)=>'たまねぎを きのう '+a+'こ、きょう '+b+'こ とりました。二日で 何こ？'],
      ['まい',(a,b)=>'しゃしんを きのう '+a+'まい、きょう '+b+'まい とりました。あわせて 何まい？']
    ],ask=>{
      const a=this.rand(1,4)*10+this.rand(1,8),b=this.rand(1,4)*10+this.rand(1,9-a%10);
      const tens=a-a%10+b-b%10,ones=a%10+b%10;
      return ask([a,b],a+b,'十のくらいを あわせると '+tens+'、一のくらいは '+a%10+' + '+b%10+' = '+ones+'。'+tens+' + '+ones+' = ');
    });
    if(g===2&&stage===2)add('story-tens',[
      ['まい',(a,b)=>'くじが '+a+'まい。おまつりで '+b+'まい くばりました。のこりは なんまい？'],
      ['こ',(a,b)=>'パンが '+a+'こ。きゅうしょくの 時に みんなで '+b+'こ 食べました。のこりは なんこ？'],
      ['さつ',(a,b)=>'本だなに 本が '+a+'さつ。'+b+'さつ かし出しました。のこりは なんさつ？']
    ],ask=>{
      const a=this.rand(3,9)*10+this.rand(1,9),b=this.rand(1,Math.floor(a/10)-1)*10;
      return ask([a,b],a-b,'10の まとまりを '+b/10+'こ とるよ。一のくらいの '+a%10+'は そのまま。'+a+' − '+b+' = ');
    });
    if(g===2&&stage===3)add('story-shortage',[
      ['こ',(a,b)=>'お楽しみ会に ふうせんが '+a+'こ いります。'+b+'こ ふくらませました。あと 何こ？'],
      ['まい',(a,b)=>'はがきが '+a+'まい いります。いま '+b+'まい あります。あと 何まい いる？'],
      ['円',(a,b)=>'ほしい おかしは '+a+'円です。'+b+'円 もっています。あと 何円 いる？']
    ],ask=>{
      const a=this.rand(4,9)*10+this.rand(1,7),b=this.rand(1,Math.floor(a/10)-2)*10+this.rand(a%10+1,9);
      return ask([a,b],a-b,'十のくらいの 1を 一のくらいの 10に かえます。一のくらいは '+(a%10+10)+' − '+b%10+' = '+(10+a%10-b%10)+'。'+a+' − '+b+' = ');
    });
    const tape=(ask,a,b,why)=>{
      const total=a+b;
      return {...ask([a,b],total,why+a+' + '+b+' = '),
        mode:'choices',isTape:true,tapeParts:[String(a),String(b)],
        choices:this.pick4(String(total),[total-1,total+1,total-10,Math.abs(a-b)].map(String))};
    };
    if(g===2&&stage===4)add('story-reverse',[
      ['まい',(a,b)=>'工作に 色紙を '+a+'まい つかい、'+b+'まい のこりました。テープ図の ぜんぶは なんまい？'],
      ['こ',(a,b)=>'ケーキやで たまごを '+a+'こ つかい、のこりは '+b+'こ。テープ図の ぜんぶは なんこ？'],
      ['本',(a,b)=>'花たばに 花を '+a+'本 つかいました。まだ '+b+'本 あります。テープ図の ぜんぶは なん本？']
    ],ask=>tape(ask,this.rand(11,36),this.rand(12,48),'テープ図の 左が つかった 数、右が のこり。あわせて '));
    if(g===2&&stage===5)add('story-change-money',[
      ['円',(a,b)=>'えん日で '+a+'円の わたあめと '+b+'円の ガムを 買い、100円 はらいました。おつりは 何円？'],
      ['円',(a,b)=>'文ぼうぐやで '+a+'円の ものさしと '+b+'円の キャップを 買いました。100円 出すと おつりは 何円？'],
      ['円',(a,b)=>'やおやで '+a+'円の にんじんと '+b+'円の じゃがいもを 買い、100円 出しました。おつりは 何円？']
    ],ask=>{
      const a=this.rand(32,57),b=this.rand(15,39);
      return ask([a,b],100-a-b,'ふたつの ねだんは '+a+' + '+b+' = '+(a+b)+'円。100円から ひいて 100 − '+(a+b)+' = ');
    });
    if(g===3)this.addThirdGradeStoryApplications(p,stage,add,tape);
    const focused=this.practiceCandidates(p,scenes,row=>({topic:'story',subtype:row.subtype}));
    if(p._practiceFocus&&!focused.length)return;
    if(focused.length)builders.length=0;
    for(const scene of focused.length?focused:scenes)builders.push(scene.build);
  }
  addThirdGradeStoryApplications(p,stage,add,tape){
    if(stage===1)add('story-combine',[
      ['人',(a,b)=>'お話会に 子どもが '+a+'人、大人が '+b+'人 来ました。合わせて 何人？'],
      ['まい',(a,b)=>'学級新聞を きのう '+a+'まい、今日 '+b+'まい くばりました。合わせて 何まい？'],
      ['点',(a,b)=>'ゲームで 赤チームが 前半に '+a+'点、後半に '+b+'点 とりました。合計は 何点？']
    ],ask=>{
      const a=this.rand(2,5)*10+this.rand(3,9),b=this.rand(1,3)*10+this.rand(10-a%10,9);
      const ones=a%10+b%10,tens=a+b-ones;
      return ask([a,b],a+b,'一の位を 足すと '+a%10+' + '+b%10+' = '+ones+'。10を 十の位に くり上げて、'+(tens+10)+' + '+(ones-10)+' = ');
    });
    if(stage===2)add('story-tens',[
      ['m',(a,b)=>'家から 公園まで '+a+'m、公園から 学校まで '+b+'m。家から 公園を 通って 学校まで 何m？'],
      ['g',(a,b)=>'ボウルに こむぎこが '+a+'g。さとうを '+b+'g 入れると、中みは 合わせて 何g？'],
      ['円',(a,b)=>'ちょ金ばこに '+a+'円 あります。さらに '+b+'円 入れると 全部で 何円？']
    ],ask=>{
      const a=this.rand(10,80)*10+this.rand(1,9),b=this.rand(2,9)*10;
      return ask([a,b],a+b,'10の まとまりを '+b/10+'こ ふやします。一の位の '+a%10+'は そのまま。'+a+' + '+b+' = ');
    });
    if(stage===2&&this.topicComplete(p,'mul'))add('story-product-left',[
      ['こ',(a,b,c)=>'クッキーを '+b+'ふくろ 買いました。ひとふくろに '+a+'こずつ 入っています。'+c+'こ 食べると のこりは 何こ？'],
      ['人',(a,b,c)=>'リレーは ひと組 '+a+'人で '+b+'組です。'+c+'人 休んだら、走るのは 何人？'],
      ['本',(a,b,c)=>'ひと箱に '+a+'本ずつ 入った えんぴつが '+b+'箱 あります。'+c+'本 くばると のこりは 何本？']
    ],ask=>{
      const a=this.rand(3,9),b=this.rand(3,8),c=this.rand(1,a-1);
      return ask([a,b,c],a*b-c,'はじめの 数は '+a+' × '+b+' = '+a*b+'。へった 分を 引いて '+a*b+' − '+c+' = ');
    });
    if(stage===3)add('story-shortage',[
      ['m',(a,b)=>'マラソンの コースは '+a+'m。もう '+b+'m 走りました。ゴールまで あと 何m？'],
      ['mL',(a,b)=>'水そうに 水を '+a+'mL 入れたいです。いま '+b+'mL 入っています。あと 何mL？'],
      ['ページ',(a,b)=>'物語の 本は 全部で '+a+'ページ。'+b+'ページ 読みました。あと 何ページ？']
    ],ask=>{
      const a=this.rand(2,4)*100+this.rand(2,9),b=this.rand(11,19)*10+this.rand(0,a%10);
      return ask([a,b],a-b,'十の位が 0なので、百の位の 1を 十の位の 10に かえて 引きます。'+a+' − '+b+' = ');
    });
    if(stage===4)add('story-reverse',[
      ['まい',(a,b)=>'店で 紙ぶくろを '+a+'まい 使い、のこりが '+b+'まい。はじめは 何まい ありましたか？'],
      ['cm',(a,b)=>'リボンを '+a+'cm 使いました。のこりは '+b+'cm です。もとの 長さは 何cm？'],
      ['g',(a,b)=>'カレーに 肉を '+a+'g 使い、'+b+'g のこりました。はじめは 何g ありましたか？']
    ],ask=>tape(ask,this.rand(120,389),this.rand(105,299),'テープ図の 使った 分と のこりを 合わせます。'));
    if(stage===4&&this.topicComplete(p,'div'))add('story-share-after',[
      ['まい',(a,b,c)=>'色画用紙 '+a+'まいの うち '+b+'まいを 見本に のこし、あとは '+c+'人で 同じ 数ずつ 分けます。ひとり 何まい？'],
      ['こ',(a,b,c)=>'みかんが '+a+'こ。'+b+'こを 先生の 分に とり、のこりを '+c+'人で 同じ 数ずつ 分けます。ひとり 何こ？'],
      ['本',(a,b,c)=>'花 '+a+'本の うち '+b+'本を 花びんに さします。あとは '+c+'人に 同じ 数ずつ 配ります。ひとり 何本？']
    ],ask=>{
      const each=this.rand(2,9),people=this.rand(3,9),extra=this.rand(1,8),total=each*people+extra;
      return ask([total,extra,people],each,'分ける 数は '+total+' − '+extra+' = '+(total-extra)+'。人数で わって '+(total-extra)+' ÷ '+people+' = ');
    });
    if(stage===5)add('story-change-money',[
      ['円',(a,b,c)=>'おみやげの キーホルダーが '+a+'円、絵はがきが '+b+'円です。両方 買って '+c+'円 出すと おつりは 何円？'],
      ['円',(a,b,c)=>'花屋で '+a+'円の 花と '+b+'円の はちを 買いました。'+c+'円 はらうと おつりは 何円？'],
      ['円',(a,b,c)=>'食堂で '+a+'円の うどんと '+b+'円の おにぎりを たのみました。'+c+'円 出すと おつりは 何円？']
    ],ask=>{
      const a=this.rand(245,465),b=this.rand(105,199);
      return ask([a,b,1000],1000-a-b,'代金は '+a+' + '+b+' = '+(a+b)+'円。出した お金から 引くと 1000 − '+(a+b)+' = ');
    });
    if(stage===5&&this.topicComplete(p,'div'))add('story-remainder-round-up',[
      ['箱',(a,b)=>'ドーナツ '+a+'こを ひと箱に '+b+'こまで 入れます。全部 入れるには 少なくとも 何箱 いりますか？'],
      ['台',(a,b)=>'お客さん '+a+'人が タクシーで いっしょに 出発します。お客さんは 1台に '+b+'人まで。少なくとも 何台 いりますか？'],
      ['ページ',(a,b)=>'写真 '+a+'まいを アルバムに はります。ひとつの ページに '+b+'まいまで はれます。少なくとも 何ページ いりますか？']
    ],ask=>{
      const limit=this.rand(3,6),full=this.rand(2,9),left=this.rand(1,limit-1),total=limit*full+left;
      return ask([total,limit],full+1,total+' ÷ '+limit+' = '+full+' あまり '+left+'。あまりが あるので もう ひとつ いります。'+full+' + 1 = ');
    });
  }

""";
}
