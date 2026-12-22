namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string QueueGameScript = """
  queueGame(step){
    // Record one staffing choice per minute. Replay the five short turns
    // so undo also restores the queue, peak and remaining helper time.
    const incoming=[1,5,3,1,4],budget=3;
    if(!Number.isInteger(step)||step<0||step>=63)return null;
    const history=(step+1).toString(2).slice(1);
    const t=history.length,done=t===incoming.length;
    let waiting=0,peak=0,left=budget;
    const records=[];
    for(let i=0;i<t;i++){
      const help=Number(history[i]);
      left-=help;
      const capacity=2+2*help;
      waiting=Math.max(0,waiting+incoming[i]-capacity);
      peak=Math.max(peak,waiting);
      records.push({waiting,capacity});
    }
    if(left<0)return null;
    const hit=done&&!waiting&&peak<=2;
    const guide=hit?'混雑を解消！ 毎分の処理後に残る人数を2人以内に抑え、最後は全員に渡せた。':
      done||peak>2?'処理後の列を毎分2人以内、最後は0人にしよう。到着が集中する直前まで応援を残せる？':
      '学食の弁当渡し。到着後に毎分2人、応援で4人に渡せる。毎分の処理後は待ち2人以内、最後は0人を目指そう。';
    const actions=done?[]:[{label:'通常で進む',step:2*step+1},{label:'応援を呼ぶ',step:2*step+2,disabled:!left}];
    if(t)actions.push({label:'1分戻す',step:Math.floor((step-1)/2)});
    if(done)actions.push({label:'別の配置を試す',step:0});
    const {put,box,line,label,draw,ink,orange,teal,blue}=this.diagramCanvas('lunch-queue');
    box(0,0,360,218,'#edf5ff','none',12);
    box(3,3,354,66,'#203b57','none',10);
    label(68,28,'待ち '+waiting+'人','#fff',18);
    label(68,54,'応援 あと'+left+'回','#ffdc8b',16);
    for(let i=0;i<8;i++){
      const x=146+27*i,col=i>=waiting?'#4c6681':i>=2?'#ffa482':'#72e9d4';
      put('circle',{cx:x,cy:25,r:8,fill:col});
      box(x-10,36,20,18,col,'none',7);
    }
    box(3,76,354,139,'#fff','#afcada',9);
    if(!done)box(85+t*54,80,50,131,'#fff0c7','none',8);
    for(const [i,s] of ['経過','到着','対応枠','待ち'].entries()){
      const y=104+i*33;
      label(42,y,s,ink,16);
      if(i<3)line(12,y+9,348,y+9,'#cedee5',1);
      incoming.forEach((n,j)=>{
        const value=[(j+1)+'分',n,records[j]?.capacity,records[j]?.waiting][i];
        label(110+j*54,y,value??'─',i===3&&value>2?orange:i===3?teal:i===1?blue:ink,17);
      });
    }
    const desc='到着は毎分 '+incoming.join('、')+' 人。'+t+'分経過。応援あと'+left+'回。処理後の待ちは'+waiting+'人、最大'+peak+'人。';
    return {title:'学食の行列を減らそう',guide,actions,waiting,peak,left,hit,visual:draw(218,desc)};
  }
""";
}
