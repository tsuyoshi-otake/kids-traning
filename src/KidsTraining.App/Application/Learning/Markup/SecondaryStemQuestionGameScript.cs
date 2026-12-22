namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string SecondaryStemQuestionGameScript = """
  // Step is the position of a dial, ruler or time cursor, never a quiz answer.
  // Keep the controls reversible so the learner can test a prediction twice.
  stemDial(title,step,limit,rows,guide,forward,back,extra=[]){
    if(!Number.isSafeInteger(limit)||limit<1||limit>100||step>limit)return null;
    const actions=[];
    if(step<limit)actions.push({label:forward,step:step+1});
    if(step>0)actions.push({label:back,step:step-1});
    for(const [label,n] of extra){
      if(n!==step&&Number.isSafeInteger(n)&&n>=0&&n<=limit&&!actions.some(a=>a.step===n))actions.push({label,step:n});
    }
    return {title,visual:this.questionGameBoard(title,rows),guide,actions};
  }
  secondaryStemQuestionGame(q,step){
    if(!Number.isSafeInteger(step)||step<0||step>100)return null;
    const {skill,prompt:p}=q;
    if(q.topic==='rika'||q.unitId?.startsWith('science.'))return this.secondaryScienceQuestionGame(q,step);
    const dial=(title,...args)=>this.stemDial(title,step,...args);
    const balance=(actual,target,unit='')=>actual===target?'ぴったり！ 条件を満たしているよ。':
      '目標より '+Math.abs(target-actual)+unit+(actual<target?' 少ない。':' 多い。');
    if(skill==='linear-unit-price'){
      const m=p.match(/ノート(\d+)冊と(\d+)円のペンで(\d+)円/);
      if(!m)return null;
      const [,count,pen,target]=m.map(Number),price=10*step,total=price*count+pen;
      return dial('ノートの代金',Math.ceil(target/count/10),
        ['ノート '+count+'冊 × '+price+'円 ＋ ペン '+pen+'円','合計 '+total+'円 ／ 目標 '+target+'円'],
        '1冊の値段を調整しよう。'+balance(total,target,'円'),'＋10円','−10円',[['＋50円',step+5],['−50円',step-5]]);
    }
    if(skill==='linear-two-step'){
      const m=p.match(/^(\d+)x([+-]\d+)=(\d+)/);
      if(!m)return null;
      const [,a,b,c]=m.map(Number),left=a*step+b;
      return dial('等式の天びん',Math.ceil((c-b)/a)+2,
        ['x ＝ '+step,'左辺　'+a+' × '+step+m[2]+' ＝ '+left,'右辺　'+c],
        left===c?'左右がつり合った！':'左辺が右辺より'+(left>c?'大きい。':'小さい。')+' x を動かしてつり合わせよう。','x ＋1','x −1');
    }
    if(skill==='mixed-price-count'){
      const m=p.match(/(\d+)円のパンと(\d+)円のパンが合わせて(\d+)個で(\d+)円/);
      if(!m)return null;
      const [,low,high,n,target]=m.map(Number),total=(n-step)*low+step*high;
      return dial('パンの入れ替え',n,
        [low+'円のパン '+(n-step)+'個　'+high+'円のパン '+step+'個','合計 '+total+'円 ／ 目標 '+target+'円'],
        '合計の個数を保って入れ替えよう。'+balance(total,target,'円'),high+'円に1個替える',low+'円に1個替える');
    }
    if(skill==='substitution'||skill==='eliminate-by-addition'){
      const sub=p.match(/y=(\d+)x、x\+y=(\d+)/),sum=p.match(/x\+y=(\d+)、x-y=(\d+)/);
      if(!sub&&!sum)return null;
      const x=step,y=sub?Number(sub[1])*x:Number(sum[1])-x,observed=sub?x+y:x-y,target=Number((sub||sum)[2]);
      return dial('二つの式を合わせる',Number(sub?sub[2]:sum[1]),
        [(sub?'y＝'+sub[1]+'x':'x＋y＝'+sum[1])+' を保つ','x ＝ '+x+'　y ＝ '+y,
          (sub?'x＋y':'x−y')+' ＝ '+observed+' ／ 目標 '+target],
        'x を動かすと y も動く。'+balance(observed,target),'x ＋1','x −1');
    }
    if(skill==='direct-proportion-value'||skill==='direct-proportion-constant'){
      const value=p.match(/y=(-?\d+)x/),point=p.match(/点\((-?\d+),\s*(-?\d+)\)/),goal=p.match(/x=(-?\d+)/);
      if(!value&&!point)return null;
      if(point&&!goal){
        const x=Number(point[1]),y=Number(point[2]),a=-step;
        if(x*y>=0)return null;
        return dial('比例の傾き',Math.ceil(Math.abs(y/x))+2,
          ['比例定数 a ＝ '+a,'x ＝ '+x+' で y ＝ '+a*x+' ／ 目標 '+y],
          a*x===y?'指定の点を通った！':'y ＝ ax の傾きを変えて指定の点を通そう。','a −1','a ＋1');
      }
      if(!goal)return null;
      const a=value?Number(value[1]):Number(point[2])/Number(point[1]),x0=point?Number(point[1]):0,x=x0+step;
      return dial('比例の表',Number(goal[1])-x0,
        [point?'y ÷ x ＝ '+point[2]+' ÷ ('+point[1]+') ＝ '+a:'比例定数 '+a,
          'x ＝ '+x+'　→　y ＝ '+a*x],
        'x が 1 増えるたびに y がどう変わるか確かめよう。','x ＋1','x −1');
    }
    if(skill==='quadratic-factorization'){
      const m=p.match(/^x²([+-]\d+)x([+-]\d+)=0/);
      if(!m)return null;
      const b=Number(m[1]),c=Number(m[2]),pairs=[];
      if(Math.abs(c)>100||!c)return null;
      for(let i=1;i<=Math.sqrt(Math.abs(c));i++){
        if(c%i===0)pairs.push([i,c/i],[-i,-c/i]);
      }
      const [r,t]=pairs[step]||[];
      if(!r)return null;
      const factor=n=>'(x'+(n>0?'+':'')+n+')';
      return dial('因数の組を探す',pairs.length-1,[factor(r)+factor(t),
        '積 '+r*t+' ／ 目標 '+c,'和 '+(r+t)+' ／ 目標 '+b],
        r+t===b?'積も和も一致！ それぞれのかっこを 0 にする x を探そう。':'積を変えずに、和が x の係数になる組を探そう。','次の組','前の組');
    }
    if(skill==='quadratic-rectangle'||skill==='quadratic-maximum-model'){
      const extra=p.match(/たてより(\d+)(?:cm|m)長/),perimeter=p.match(/(?:周りは|長さ)(\d+)m/);
      const goal=p.match(/面積[がはを](\d+)(cm|m)²/),maximize=skill==='quadratic-maximum-model';
      if(!extra&&!perimeter||!maximize&&!goal)return null;
      const a=step+1,b=extra?a+Number(extra[1]):Number(perimeter[1])/2-a,unit=goal?.[2]||'m',area=a*b;
      const max=extra?Math.ceil(Math.sqrt(Number(goal[1]))):Math.floor(Number(perimeter[1])/(maximize?2:4))-(maximize?1:0);
      if(b<=0||!maximize&&a>=b)return null;
      const scale=170/(extra?max+Number(extra[1]):Number(perimeter[1])/2-1),h=React.createElement;
      const shape=h('div',{role:'img','aria-label':a+unit+' × '+b+unit,
        style:{margin:'auto',width:(b*scale)+'px',height:(a*scale)+'px',background:'#adebd9',border:'2px solid #137868',borderRadius:3}});
      return dial('長方形を変形',max-1,[shape,'たて '+a+unit+' × 横 '+b+unit+' ＝ '+area+unit+'²'],
        maximize?'周りを変えずに面積を比べよう。たてと横が同じになるとどうなる？':
        '目標 '+goal[1]+unit+'²。'+(area===Number(goal[1])?'一致！ 問われた辺を確認しよう。':area<Number(goal[1])?'まだ小さい。':'大きすぎる。'),
        'たて ＋1'+unit,'たて −1'+unit);
    }
    if(skill==='closed-interval-max'){
      const text=p.replaceAll('－','-').replaceAll('＋','+').replaceAll('＝','=');
      const vertex=text.match(/=(-?)\(x-(\d+)\)²\+(\d+)/),standard=text.match(/=(-?\d+)x²\+(\d+)x\+(\d+)/);
      const end=text.match(/0≦x≦(\d+)|正午から午後(\d+)時まで/);
      if(!end||!vertex&&!standard)return null;
      const max=Number(end[1]||end[2]),axis=vertex?Number(vertex[2]):-Number(standard[2])/(2*Number(standard[1]));
      const y=vertex?(vertex[1]?-1:1)*(step-axis)**2+Number(vertex[3]):Number(standard[1])*step**2+Number(standard[2])*step+Number(standard[3]);
      const label=p.includes('利益')?'利益 '+y+'千円':p.includes('温度')?'温度 '+y+'℃':p.includes('噴水')?'高さ '+y+'m':'y ＝ '+y;
      return dial('区間を調べる',max,['0 ≦ x ≦ '+max+'　軸 x ＝ '+axis,'x ＝ '+step+'　'+label],
        '左右の端と、区間に含まれる場合は頂点での値も比べよう。','x ＋1','x −1',[['左端',0],['右端',max],['頂点',axis]]);
    }
    if(skill==='arithmetic-term'||skill==='arithmetic-series'){
      const m=p.match(/初項(\d+)、公差(\d+).*第(\d+)項/);
      if(!m)return null;
      const [,a,d,n]=m.map(Number),k=step+1,last=a+d*step,series=skill==='arithmetic-series';
      return dial('等差数列を伸ばす',n-1,
        [Array.from({length:k},(_,i)=>a+i*d).join(' → '),'第'+k+'項　'+a+' ＋ '+step+' × '+d+' ＝ '+last,
         ...(series?['和　('+a+' ＋ '+last+') × '+k+' ÷ 2 ＝ '+(a+last)*k/2]:[])],
        series?'両端の平均に項数をかけて和を確かめよう。':'初項から公差を足した回数と項の番号を比べよう。','次の項','前の項',[['3項進む',step+3]]);
    }
    if(skill==='vector-linear-combination'){
      const m=p.match(/a=\((\d+),(\d+)\)、b=\((\d+),(\d+)\).*?(\d+)a-(\d+)b/);
      if(!m)return null;
      const [,ax,ay,bx,by,n,k]=m.map(Number),a=Math.min(n,step),b=step-a;
      return dial('ベクトルをつなぐ',n+k,
        ['a ＝ ('+ax+', '+ay+')　−b ＝ ('+(-bx)+', '+(-by)+')',
          a+'a − '+b+'b ＝ ('+(a*ax-b*bx)+', '+(a*ay-b*by)+')'],
        'a を'+n+'回、−b を'+k+'回つなぎ、成分ごとの移動を見よう。',step<n?'a を足す':'b を引く','一つ戻す');
    }
    if(skill==='map-distances'||skill==='gis-overlays'){
      const scales=Array.from(p.matchAll(/(\d+)万(\d*)分の1/g),m=>(Number(m[1])*10000+Number(m[2]))/100);
      const lengths=Array.from(p.matchAll(/(\d+)cm/g),m=>Number(m[1])),km=p.match(/([\d.]+)km/);
      if(!scales.length||!lengths.length&&!km)return null;
      if(km)lengths.push(Number(km[1])*1000/scales[0]);
      if(scales.length!==lengths.length)return null;
      return dial('地図のものさし',Math.max(...lengths),
        scales.map((ratio,i)=>{
          const cm=Math.min(step,lengths[i]),m=ratio*cm;
          return (scales.length===2?(i?'イ　':'ア　'):'')+'1cm あたり '+ratio+'m　'+cm+'cm → '+m+'m（'+m/1000+'km）';
        }),km?'実際の長さが指定の距離になるまで伸ばそう。':'地図を1cmずつ進み、それぞれの道の終点で実際の距離を確認しよう。','1cm 進む','1cm 戻る');
    }
    if(skill==='queue-simulation'){
      const pattern=p.match(/待ち(\d+)件.*毎回(\d+)件追加.*?(\d+)件を処理.*?(\d+)回後/);
      const series=p.match(/待ちは(\d+)件。到着は順に([\d、]+)件。.*最大(\d+)件/);
      const drain=p.match(/初めに(\d+)件待っている。毎回(\d+)件到着.*最大(\d+)件/);
      const m=pattern||series||drain;
      if(!m)return null;
      const first=Number(m[1]),cap=Number(m[3]),incoming=m[2].split('、').map(Number);
      const rounds=series?incoming.length:drain?Math.ceil(first/(cap-incoming[0])):Number(m[4]);
      let waiting=first,added=0,served=0;
      for(let i=0;i<step;i++){
        if(i%2===0){added=series?incoming[i/2]:incoming[0];waiting+=added;}
        else{served=Math.min(cap,waiting);waiting-=served;}
      }
      return dial('行列のシミュレーション',2*rounds,
        [!step?'開始時':Math.ceil(step/2)+'回目　'+(step%2?'到着 ＋'+added+'件':'処理 −'+served+'件'),
          '待ち '+waiting+'件　'+'●'.repeat(Math.min(20,waiting))],
        '到着してから最大 '+cap+'件を処理する。空いた枠は次の回には使えないよ。',step%2?'処理する':'到着を受け付ける','一つ戻す');
    }
    return null;
  }
""";
}
