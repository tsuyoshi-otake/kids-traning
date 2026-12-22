namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string BakeryGameScript = """
  bakeryGame(step){
    // Each afternoon starts with its own stock. A retry restores the same
    // shop and truck, so a second attempt never counts the first load twice.
    const days=[['げつ',5,2],['ど',7,1],['にち',4,4]];
    if(!Number.isInteger(step)||step<0||step>=days.length*16)return null;
    const round=step>>4,load=step&7,open=!!(step&8);
    const [day,demand,stock]=days[round],total=stock+load,sold=Math.min(total,demand);
    const left=total-sold,short=demand-sold,last=round===days.length-1;
    const guide=!open?'きょうは '+day+'ようび。せんしゅうの おなじ ようびと おなじだけ うれるよ。あと いくつ はこぶ？':
      short?short+'こ たりないよ。おきゃくさん みんなが かえるように、もうすこし つもう。':
      left?left+'こ うれのこり。おみせに あった '+stock+'こも かぞえて、はこぶ かずを へらそう。':
      last?'ぴったり！ おみせに ある ぶんで たりたね。うれた きろくと のこりを みると、むだを へらせるよ。':
      'ぴったり！ '+stock+'こに '+load+'こ とどけて、'+sold+'こ ぜんぶ うれたよ。';
    const actions=!open?[
      {label:'＋ 1こ',step:load===7?step:step+1,disabled:load===7},
      {label:'− 1こ',step:load?step-1:step,disabled:!load},
      {label:load?'とどけて うる':'はこばず うる',step:step+8}
    ]:left||short?[{label:'つみなおす',step:step-8}]:
      [last?{label:'もう いちど',step:0}:{label:'つぎの ひへ',step:(round+1)*16}];

    const {put,box,label,line,draw,ink,teal,orange}=this.diagramCanvas('bakery');
    const dot=(cx,cy,r,fill,stroke='none')=>put('circle',{cx,cy,r,fill,stroke,strokeWidth:2});
    const path=(d,fill,stroke=ink)=>put('path',{d,fill,stroke,strokeWidth:2});
    const bread=(x,y)=>{
      box(x-10,y-7,20,14,'#ffbf58','#9c4c23',7);
      for(const dx of [-3,3])line(x+dx-1,y-1,x+dx+2,y-5,'#a85525',2);
    };
    box(0,0,360,210,'#dcf4ff','none',12);
    // Sales ledger. Highlight only the matching weekday, not the order size.
    box(3,9,148,196,'#fffefa',ink,9);
    for(const x of [26,128])box(x-5,3,10,15,'#ffcc58',ink,4);
    label(77,36,'せんしゅうの',ink,17);
    label(77,56,'ごごの きろく',ink,17);
    label(42,80,'ようび',teal,16);
    label(114,80,'うれた',teal,16);
    const record=days.map(([weekday,count],i)=>{
      const y=87+38*i,selected=i===round;
      box(9,y,136,33,selected?'#ffedb3':'#ecf3f9',selected?orange:'none',6);
      label(43,y+23,weekday+'よう',ink,16);
      label(115,y+23,count+'こ',selected?orange:ink,19);
      return weekday+'ようび '+count+'こ';
    });

    // Shop shelf and delivery truck. After the sale, the shelf shows unsold
    // loaves, and the truck's load is replaced by the actual sales tally.
    box(164,16,187,82,'#ffe3b4',ink,6);
    for(let i=0;i<10;i++)box(157+20*i,5,20,23,i%2?'#ff866d':'#fff7d8','none',5);
    const note=!open?'おみせに '+stock+'こ':short?'あと '+short+'こ ほしい':left?'のこり '+left+'こ':'うりきれ！';
    label(257,51,note,open&&(left||short)?orange:ink,18);
    box(171,58,173,32,'#fff6de','#b57347',4);
    const onShelf=open?left:stock;
    for(let i=0;i<onShelf;i++)bread(257+(i-(onShelf-1)/2)*24,74);
    if(open&&!onShelf){
      dot(246,71,2.5,ink);dot(268,71,2.5,ink);
      path(short?'M249 83Q257 73 265 83':'M249 78Q257 88 265 78','none');
    }
    box(155,189,205,21,'#607384','none',6);
    for(let x=163;x<350;x+=38)line(x,201,x+19,201,'white',2);
    box(157,108,142,73,'#fffef8',ink,7);
    label(228,130,open?'うれた '+sold+'こ':'はこぶ '+load+'こ',teal,18);
    const n=open?sold:load;
    for(let i=0;i<n;i++){
      const x=182+(i%4)*31,y=i<4?145:165;
      if(open){
        dot(x,y,8,'#ffd455','#bf7316');
        line(x,y-4,x,y+4,'#ad5e14',3);
      }else bread(x,y);
    }
    path('M299 128H331L355 155V181H299Z','#32b4a9');
    path('M307 135H328L343 154H307Z','#d7f7ff');
    box(343,166,12,8,'#ffe88b',ink,2);
    for(const x of [187,323]){
      dot(x,182,13,ink);
      dot(x,182,6,'#e7f3fa');
    }
    const status=open?'うれた '+sold+'こ。'+note:'おみせに '+stock+'こ、トラックに '+load+'こ。';
    return {title:'パンの はいたつ　'+(round+1)+' / '+days.length,guide,actions,
      visual:draw(210,'せんしゅうの ごごに うれた かず。'+record.join('、')+'。きょうは '+day+'ようび。'+status)};
  }
""";
}
