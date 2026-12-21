namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    // The first factor is the number on one plate. Never swap the factors
    // for layout. The same picture is used for the lesson, quiz and drill.
    private const string MultiplicationDiagramScript = """
  multiplicationDiagram(each,count,worked,fruit='いちご'){
    if(![each,count].every(n=>Number.isInteger(n)&&n>=1&&n<=9))return null;
    const {put,line,label,draw,ink,blue,teal}=this.diagramCanvas('multiplication');
    const columns=count<=5?count:Math.ceil(count/2),rows=Math.ceil(count/columns);
    const spacing=Math.min(90,346/columns),r=Math.min(34,spacing*.45);
    const title=(fruit?fruit+'を ':'')+each+'こずつ、'+count+'さらぶん';
    label(180,21,title,ink,18);
    const from=180-columns*spacing/2+5,to=360-from;
    put('path',{d:'M'+from+' 39V32H'+to+'V39 M180 32V27',stroke:blue,strokeWidth:2,fill:'none'});
    const e=React.createElement;
    const berry=e('g',{},
      e('path',{fill:'#db3347',d:'M-8 -2Q-8 -8 0 -6Q8 -8 8 -2Q7 5 0 9Q-7 5 -8 -2Z'}),
      e('path',{fill:'#14844e',d:'M-1 -6L-6 -9L-4 -5L-7 -3L-1 -4L0 -1L3 -5L7 -4L4 -8L1 -6L0 -10Z'}),
      e('path',{stroke:'#fff5a6',strokeWidth:1.6,strokeLinecap:'round',d:'M-4 -1v1M3 -1v1M-1 3v1'}));
    const apple=e('g',{},e('path',{fill:'#db3347',d:'M0 -5C14 -12 8 12 0 8C-8 12 -14 -12 0 -5Z'}),
      e('path',{fill:'#188452',d:'M0 -5Q-2 -11 7 -10Q6 -5 0 -5'}));
    const item=fruit==='いちご'?berry:fruit==='りんご'?apple:e('circle',{r:7,fill:teal});
    const layout=[[1],[2],[1,2],[2,2],[2,1,2],[3,3],[2,3,2],[3,2,3],[3,3,3]][each-1];
    const size=r*(each<=3?.69:each===4?.59:.45);
    const height=2*r+23;
    for(let plate=0;plate<count;plate++){
      const row=Math.floor(plate/columns),inRow=Math.min(columns,count-row*columns);
      const x=180+spacing*(plate%columns-(inRow-1)/2),y=43+r+height*row;
      put('circle',{cx:x,cy:y,r,fill:'#deefff',stroke:blue,strokeWidth:2,'data-plate':plate+1});
      put('circle',{cx:x,cy:y,r:r-4,fill:'#fff',stroke:'#8ebddf',strokeWidth:1.4});
      for(const [i,n] of layout.entries())for(let j=0;j<n;j++){
        const cx=x+size*(j-(n-1)/2),cy=y+size*(i-(layout.length-1)/2);
        put('g',{'data-fruit':plate+1,transform:'translate('+cx+' '+cy+') scale('+(size/20)+')'},item);
      }
      label(x,y+r+17,each+'こ',blue,16);
    }
    const bottom=43+rows*height;
    const sum=Array(count).fill(each).join('＋'),product=each*count;
    if(worked){
      line(14,bottom+2,346,bottom+2,'#a4c4d8',1);
      if(count>1)label(180,bottom+26,sum+' ＝ '+product,teal,count>=8?17:20);
      label(180,bottom+(count>1?54:30),each+' × '+count+' ＝ '+product,ink,22);
    }
    return draw(bottom+(worked?(count>1?64:40):4),title+'。'+(worked?sum+' ＝ '+product+'。'+each+' × '+count+' ＝ '+product:''));
  }
""";
}
