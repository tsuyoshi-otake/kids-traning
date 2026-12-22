namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string SportsDeskGameScript = """
  sportsDeskGame(step){
    if(!Number.isInteger(step)||step<0||step>=32)return null;
    const second=step>=16,rates=!!(step&4),proof=!!(step&8);
    // Compare the same team across seasons. Wins and win rate can move
    // in opposite directions when the schedule changes.
    const [[w0,g0],[w1,g1]]=second?[[10,25],[9,15]]:[[8,16],[9,20]];
    const p0=100*w0/g0,p1=100*w1/g1;
    const more=!(step&1),rose=!(step&2),wrongCount=more!==(w1>w0),wrongRate=rose!==(p1>p0);
    const approved=proof&&!wrongCount&&!wrongRate&&rates;
    const first='We won '+(more?'more':'fewer')+' games.',last='Our win rate '+(rose?'rose.':'fell.');
    const speech=first+' '+last;
    const guide=!proof?(rates?'試合数も変化した。勝利数と勝率をそれぞれ比べて、英文を校正しよう。':
      '英字新聞の担当として、昨季と今季の成績を報じよう。勝率を計算し、見出しを直して編集長に見せよう。'):
      wrongCount?'差し戻し。勝った試合の数を比べよう。増えたら more、減ったら fewer。':
      !rates?'勝率の裏付けが必要です。勝利数を試合数で割って、計算結果も見せてください。':
      wrongRate?'勝率の変化が逆です。上がれば rose、下がれば fell を使おう。':
      '掲載決定！ 勝利数は'+Math.abs(w1-w0)+'勝'+(more?'増えた':'減った')+'のに、勝率は'+Math.abs(p1-p0)+'ポイント'+(rose?'上がった。':'下がった。');
    const actions=approved?[{label:second?'最初の記事へ':'次のチーム',step:second?0:16}]:
      proof?[{label:'編集に戻る',step:step-8}]:[
        {label:'more / fewer',step:step^1},{label:'rose / fell',step:step^2},
        {label:rates?'勝率を隠す':'勝率を計算',step:step^4},{label:'編集長に見せる',step:step+8}];
    const {box,label,line,draw,ink,blue,orange,teal}=this.diagramCanvas('sports-desk');
    box(0,0,360,221,'#fffdf5','#becad6',10);
    box(4,4,352,33,approved?teal:'#183953','none',7);
    label(91,27,'SPORTS DESK','white',17);
    label(271,27,approved?'掲載決定':proof?'要修正':second?'サッカー部':'バスケ部','#ffe0a4',17);
    for(const [i,w,g,p] of [[0,w0,g0,p0],[1,w1,g1,p1]]){
      const y=61+47*i;
      label(35,y,i?'今季':'昨季',ink,17);
      label(165,y,g+'試合中 '+w+'勝',ink,17);
      label(302,y,rates?p+'%':'？ %',i?teal:blue,18);
      box(22,y+7,316,10,'#d6e1ec','none',3);
      if(rates)box(22,y+7,316*p/100,10,i?teal:blue,'none',3);
    }
    line(14,139,346,139,ink);
    label(180,169,first,proof&&wrongCount?orange:ink,21);
    label(180,201,last,proof&&wrongRate&&rates?orange:ink,21);
    const report=(w,g,p)=>g+'試合中'+w+'勝'+(rates?'、勝率'+p+'%':'');
    return {title:'英字新聞のスポーツ欄',speech,actions,guide,approved,
      visual:draw(222,'昨季'+report(w0,g0,p0)+'。今季'+report(w1,g1,p1)+'。'+speech)};
  }
""";
}
