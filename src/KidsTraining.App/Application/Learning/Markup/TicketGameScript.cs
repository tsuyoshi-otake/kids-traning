namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string TicketGameScript = """
  ticketGame(mixed,step){
    // Reconstruct a theatre receipt from the readable totals. In the
    // two-price variant, both the headcount and the revenue must match.
    if(!Number.isInteger(step)||step<0||step>127||!mixed&&(step%64)>7)return null;
    const second=step>=64,base=second?64:0,a=step&7,b=(step>>3)&7;
    const seats=mixed?(second?7:6):(second?4:3),fee=second?200:100;
    const target=mixed?(second?2500:2400):(second?1600:850);
    const price=100+50*a,count=mixed?a+b:seats;
    const total=mixed?300*a+500*b:price*seats+fee;
    const matched=count===seats&&total===target;
    const guide=matched?(mixed?'人数と売上が一致！ x＋y＝'+seats+' と 300x＋500y＝'+target+' を同時に満たした。':
      '復元成功！ 合計から手数料を引き、枚数で割ると、1枚 '+price+'円。'):
      step===base?(mixed?'文化祭の入場記録を復元しよう。生徒券と一般券の枚数を変えて、人数と売上を両方合わせよう。':
        '演劇部の予約票で単価が消えた。手数料は1回分だけ。チケットの単価を変えて合計を合わせよう。'):
      count!==seats?'人数が'+Math.abs(seats-count)+'人'+(count>seats?'多い。枚数を減らそう。':'足りない。どの券を追加する？'):
      (mixed?'人数は一致。券の種類を入れ替えよう。':'')+'合計が'+Math.abs(total-target)+'円'+(total<target?'足りない。':'多い。');
    const actions=[];
    const adjust=(minus,plus,value,unit)=>{
      actions.push({label:minus,step:value?step-unit:step,disabled:!value},
        {label:plus,step:value<7?step+unit:step,disabled:value===7});
    };
    if(mixed){adjust('生徒−','生徒＋',a,1);adjust('一般−','一般＋',b,8);}
    else adjust('−50円','＋50円',a,1);
    if(matched)actions.push({label:second?'もう一度':'次の公演へ',step:second?0:64});
    const {put,line,label,box,draw,ink,teal,orange,blue}=this.diagramCanvas(mixed?'ticket-sales':'ticket-price');
    box(0,0,360,213,'#173950','none',12);
    box(9,9,342,42,'#fff0c4','none',7);
    const header=(second?'夜':'昼')+'公演　'+seats+(mixed?'人':'枚')+'　合計 '+target+'円';
    label(180,37,header,ink,19);
    for(const [i,n] of (mixed?[a,b]:[seats]).entries()){
      const y=60+50*i,c=i?'#ffd9b7':'#bfeff4';
      box(10,y,340,43,'white','none',6);
      const caption=mixed?(i?'一般 500円':'生徒 300円'):'単価 '+price+'円';
      label(71,y+28,caption,i?orange:blue,18);
      for(let j=0;j<7;j++){
        const x=136+24*j;
        box(x,y+8,19,27,j<n?c:'#edf1f3',j<n?ink:'#d3dfe4',3);
        if(j<n)line(x+3,y+26,x+16,y+26,ink,1.5);
      }
      label(322,y+28,n+'枚',ink,17);
    }
    if(!mixed)label(180,138,'予約手数料　＋'+fee+'円（1回分）','#fff',18);
    box(10,163,340,40,matched?'#c9ffdf':'#f1f6ff','none',8);
    const result=mixed?'現在 '+count+'人　売上 '+total+'円':seats+' × '+price+' ＋ '+fee+' ＝ '+total+'円';
    label(180,190,result,matched?teal:ink,19);
    const detail=mixed?'生徒300円が'+a+'枚、一般500円が'+b+'枚':'単価'+price+'円、手数料'+fee+'円';
    return {title:'文化祭のチケット係',guide,actions,visual:draw(213,header+'。'+detail+'。'+result),total,count,matched};
  }
""";
}
