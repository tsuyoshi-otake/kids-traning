namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string PicnicGameScript = """
  picnicGame(step){
    // Choose a number, then an item. The counter serves the spoken order,
    // even if it differs from the picnic list.
    if(!Number.isInteger(step)||step<0||step>=66)return null;
    const round=Math.floor(step/22),base=22*round,stage=step-base;
    const orders=[[2,0],[1,2],[3,1]],items=['apple','banana','orange'],numbers=['One','Two','Three'];
    const [want,fruit]=orders[round],placed=stage>=13,pair=stage>=4?(stage-4)%9:-1;
    const count=pair<0?stage:1+Math.floor(pair/3),kind=pair<0?-1:pair%3;
    const right=placed&&want===count&&kind===fruit;
    const name=i=>items[i]+(count===1?'':'s');
    const speech=pair>=0?numbers[count-1]+' '+name(kind)+', please.':count?numbers[count-1]:'How many?';
    const actions=[];
    let guide;
    if(!count){
      guide='ピクニックの おかいもの。メモを みて、まずは かずを えいごで えらぼう。';
      numbers.forEach((label,i)=>actions.push({label,step:base+i+1}));
    }else if(pair<0){
      guide=count===1?'ひとつだね。つぎは くだものを えらぼう。':'ふたつ いじょうの ときは、くだものの なまえの おわりに s が つくよ。';
      items.forEach((_,i)=>actions.push({label:name(i),step:base+4+3*(count-1)+i}));
      actions.push({label:'かずを かえる',step:base});
    }else if(!placed){
      guide='さいごに please を つけて おねがいしよう。なんと いえば いいかな？';
      actions.push({label:'ちゅうもんする',step:step+9},{label:'えらびなおす',step:base});
    }else if(!right){
      guide='たのんだ ものが きたよ。'+(kind!==fruit?'メモと くだものが ちがうね。':
        count<want?'メモより すくないね。':'メモより おおいね。');
      actions.push({label:'たのみなおす',step:kind===fruit?base:base+count});
    }else{
      guide=round===2?'ぜんぶ そろった！ ピクニックに しゅっぱつ！':'ぴったり！ つぎの くだものも おねがいしよう。';
      actions.push({label:round===2?'もう いちど':'つぎの メモ',step:round===2?0:base+22});
    }
    const {put,box,line,label,draw,ink,teal,orange}=this.diagramCanvas('picnic');
    const {stamp}=this.readingArt();
    const pic=(id,x,y,size)=>put('g',null,stamp(id,x,y,size));
    const row=(item,n,cx,cy)=>{for(let i=0;i<n;i++)pic(['apple','🍌','orange'][item],cx+(i-(n-1)/2)*42,cy,44);};
    box(0,0,360,207,'#fff2d5','none',14);
    for(let i=0;i<12;i++)box(i*30,0,30,20,i%2?'#4ab7a3':'#fbb959','none',6);
    pic(placed?'friend.happy':'friend.talk',42,63,79);
    box(82,31,270,54,'white',teal,16);
    label(217,65,speech,ink,21);
    box(0,99,360,108,'#dc9860','none',11);
    box(8,106,158,93,'#fffef9','#ae6b3f',8);
    label(87,130,'メモ '+(round+1)+' / 3',ink,17);
    row(fruit,want,87,163);
    line(22,187,152,187,'#a4cced');
    box(183,106,169,93,right?'#dcfae6':'#fff7ec',right?teal:'#ae6b3f',10);
    label(267,130,right?'✓ そろった！':'うけとり',right?teal:orange,17);
    if(placed)row(kind,count,267,163);
    else pic('plate',267,164,64);
    const ja=['りんご','バナナ','みかん'];
    return {title:'くだものやさん',speech,guide,actions,visual:draw(207,
      'メモは '+ja[fruit]+want+'こ。'+speech+(placed?' うけとったのは '+ja[kind]+count+'こ。':''))};
  }
""";
}
