namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string SecondaryScienceQuestionGameScript = """
  secondaryScienceQuestionGame(q,step){
    const {skill,prompt:p}=q;
    const dial=(title,...args)=>this.stemDial(title,step,...args);
    const values=pattern=>Array.from(p.matchAll(pattern),m=>Number(m[1]));
    const round=n=>Number(n.toFixed(6));
    if(skill==='light-path'||skill==='reflection-angle'){
      const [angle]=values(/(\d+)度/g),normal=p.includes('垂直な線'),straight=p.includes('垂直に');
      if(skill==='reflection-angle'&&!straight&&angle===undefined)return null;
      const incidence=straight?0:angle===undefined?45:normal?angle:90-angle;
      const rad=incidence*Math.PI/180,dx=140*Math.sin(rad),y=164-140*Math.cos(rad);
      const {line,label,draw,teal,orange,ink}=this.diagramCanvas('ray-trace');
      line(16,164,344,164,ink,5);
      label(180,190,'鏡',ink,16);
      line(180,10,180,164,'#7594ba',2);
      label(250,21,'垂直な線',ink,14);
      const ray=(x1,y1,x2,y2,color)=>{
        line(x1,y1,x2,y2,color,4);
        const a=Math.atan2(y2-y1,x2-x1),x=(x1+x2)/2,h=(y1+y2)/2;
        for(const s of [-1,1])line(x,h,x-12*Math.cos(a+s*.55),h-12*Math.sin(a+s*.55),color,4);
      };
      ray(180-dx,y,180,164,orange);
      if(step)ray(180,164,180+dx,y,teal);
      const status=step===0?'入射光':step===1?(straight?'同じ道を逆向きに進む':'鏡で光が跳ね返る'):'入射角 '+incidence+'°　反射角 '+incidence+'°';
      return dial('鏡と光',2,[draw(196,status),status],
        '鏡の面に垂直な線を基準に、入る光と出る光の角度を測ろう。',step?'角度を測る':'鏡に当てる','一つ戻す');
    }
    if(['ohm-law','ohm-comparison','series-circuit','parallel-circuit'].includes(skill)){
      const amps=Array.from(p.matchAll(/([\d.]+)(m?)A/g),m=>Number(m[1])/(m[2]?1000:1));
      const volts=values(/([\d.]+)V/g),ohms=values(/([\d.]+)Ω/g);
      const [v,w]=volts,[i,j]=amps,[r,s]=ohms;
      if(skill==='ohm-law'){
        if(!volts.length&&!amps.length&&!ohms.length){
          return dial('オームの法則を実験',4,['抵抗を 2Ω に固定','電流 '+step+'A　電圧 '+step*2+'V'],
            '電流を変えて、電流と抵抗と電圧の関係を調べよう。','電流 ＋1A','電流 −1A');
        }
        if(r&&v)return dial('抵抗に電圧をかける',v,['抵抗 '+r+'Ω ／ 目標 '+v+'V',
          '電圧 '+step+'V → 電流 約'+round(step/r)+'A'],'電圧を抵抗で割った値が電流。電圧を問題の値まで上げよう。','＋1V','−1V');
        if(r&&i)return dial('電流を調節する',i+1,['抵抗 '+r+'Ω ／ 目標 '+i+'A',
          '電流 '+step+'A → 電圧 '+round(step*r)+'V'],'同じ抵抗で電流を増やすと、電圧はどうなる？','＋1A','−1A');
        if(v&&i)return dial('抵抗を探す',Math.ceil(v/i/5)+1,['電圧 '+v+'V ／ 目標 '+i+'A',
          '抵抗 '+(step+1)*5+'Ω → 電流 約'+round(v/((step+1)*5))+'A'],
          '電圧を変えずに、流れる電流を問題の値に合わせよう。','＋5Ω','−5Ω');
        return null;
      }
      if(skill==='ohm-comparison'){
        if(ohms.length===2)return dial('抵抗の比較',2,['同じ電圧をかける',
          '電圧 '+step+'V　'+r+'Ω → '+round(step/r)+'A　'+s+'Ω → '+round(step/s)+'A'],
          '二つの抵抗の電流を同じ電圧で比べよう。','＋1V','−1V');
        const [n]=values(/(\d+)倍/g);
        return dial('電圧と電流の比',n,['抵抗を固定','電圧 '+(step+1)+'倍 → 電流 '+(step+1)+'倍'],
          '同じ抵抗にかける電圧を変えよう。','電圧を元の分だけ増やす','電圧を元の分だけ減らす');
      }
      if(skill==='series-circuit'){
        if(s&&p.includes('電圧'))return dial('直列の電圧計',3,['回路全体に '+step+'A',
          r+'Ω → '+step*r+'V　'+s+'Ω → '+step*s+'V'],
          '電流を変えて、各抵抗の両端の電圧を比べよう。','電流 ＋1A','電流 −1A');
        if(s||w){
          const unit=s?'Ω':'V',a=s?r:v,b=s?s:w;
          return dial('直列の測定範囲',2,['① '+a+unit+' ─ ② '+b+unit,
            ['測定範囲を選ぼう','①のみ　'+a+unit,'①と②　'+round(a+b)+unit][step]],
            '直列のどこからどこまでを測るか、範囲を広げてみよう。',step?'②も含める':'①を測る','範囲を戻す');
        }
        return dial('直列の電流計',3,['電源 ─ ① ─ 抵抗 ─ ② ─ 抵抗 ─ ③',
          step?'測定点 '+step+'　1A':'例として 1A を流す'],
          '測定点を移して、一本道の回路を流れる電流を比較しよう。','次の点を測る','前に戻す');
      }
      if(v)return dial('並列の電圧計',2,['同じ二つの端子につないだ二つの枝',
        step?'枝 '+step+'　'+v+'V':'電圧計をつなごう'],
        'それぞれの枝の両端で電圧を測ろう。','次の枝を測る','前に戻す');
      if(amps.length!==2)return null;
      const split=/前の電流[がは][\d.]+m?A/.test(p),first=split?j:i,second=split?round(i-j):j;
      return dial('枝分かれする電流',2,
        [split?'分岐前　'+i+'A':'分岐後の電流を追う',
          '枝① '+(step?first+'A':'？')+'　枝② '+(step===2?second+'A':'？'),
          step===2?'合流後　'+round(first+second)+'A':'電流計をつなごう'],
        '1A ＝ 1000mA。分岐前と合流後を、二つの枝の合計と比べよう。','枝を測る','測定を戻す');
    }
    if(skill==='mechanical-energy'){
      const js=values(/(\d+)J/g),heights=values(/(\d+)m/g);
      if(js.length===2){
        const [total,part]=js,loss=p.includes('減った');
        const a=loss?'運動':'位置',b=loss?'位置の増加':'運動';
        const now=total-step;
        return dial('エネルギーの配分',total,
          [a+'エネルギー '+now+'J',loss?'失われた力学的エネルギー '+Math.min(step,part)+'J':'合計 '+total+'J',
            b+' '+(loss?Math.max(0,step-part):step)+'J'],
          loss?'損失分を先に取り分ける模型。運動エネルギーが 0J になるまで動かそう。':
          '位置エネルギーを '+part+'J に合わせよう。','1J 移す','1J 戻す',[['5J 移す',step+5],['5J 戻す',step-5]]);
      }
      if(heights.length===2)return dial('物体の高さ',Math.max(...heights),
        ['高さ '+step+'m','位置エネルギー　'+'■'.repeat(step)+'　（高さに比例）'],
        '同じ質量の物体を持ち上げて、二つの高さを比べよう。','1m 上げる','1m 下げる');
      if(p.includes('振り子'))return dial('振り子の動き',2,
        [['端で放す','最も低い所','反対側の端'][step],step===1?'位置 最小　運動 最大':'位置 最大　運動 0'],
        '端と中央で速さがどう変わるか追おう。','進める','戻す');
      if(p.includes('坂')){
        const tracks=p.includes('急な坂');
        return dial('坂のエネルギー',4,
          [tracks?'急な坂とゆるい坂で、下がった高さをそろえて比較':'坂を下る',
            '位置　'+'■'.repeat(4-step)+'□'.repeat(step),'運動　'+'■'.repeat(step)+'□'.repeat(4-step),
            ...(tracks&&step===4?['どちらも運動エネルギーが同じ → 速さが同じ']:[])],
          '摩擦なし。下がった高さと、二つのエネルギーの合計に注目しよう。','一段下る','一段戻る');
      }
      if(p.includes('止まった'))return dial('摩擦で止まるまで',4,
        ['運動　'+'■'.repeat(4-step)+'□'.repeat(step),'熱など　'+'■'.repeat(step)+'□'.repeat(4-step)],
        '摩擦で物体が止まるまで、運動エネルギーの行き先を追おう。','滑らせる','戻す');
      return dial('力学的エネルギーの保存',2,['モデル　初めの力学的エネルギーを 100 とする',
        ['抵抗を選んで比較','摩擦なし　力学的 100 ／ 熱 0','摩擦ありの例　力学的 80 ／ 熱 20'][step]],
        '力学的エネルギーが減るのはどんなとき？',step?'摩擦を加える':'摩擦なしで試す','戻す');
    }
    if(skill==='electrical-energy-forward'||skill==='electrical-energy-inverse'){
      const [w,standby]=values(/(\d+)W/g),[mins,wait]=values(/(\d+)分/g),[target]=values(/(\d+)J/g);
      const [hours]=values(/(\d+)時間/g),[days]=values(/(\d+)日間/g),[lamps]=values(/(\d+)灯/g);
      if(hours&&days){
        const watts=lamps?w*lamps:w-standby;
        if(!Number.isFinite(watts))return null;
        return dial(lamps?'全灯の消費量':'照明の節電量',days,
          [lamps?w+'W × '+lamps+'灯':w+'W − '+standby+'W',watts+'W × '+(step*hours)+'時間',
            step+'日分　'+round(watts*step*hours/1000)+'kWh'],
          '1日ずつ記録を増やそう。1000Wh は 1kWh。','1日進む','1日戻す',[['5日進む',step+5]]);
      }
      if(standby){
        const active=Math.min(step,mins),idle=step-active;
        return dial('映写機の電力量',mins+wait,['上映 '+active+'分　'+w*active*60+'J','待機 '+idle+'分　'+standby*idle*60+'J',
          '合計 '+(w*active+standby*idle)*60+'J'],'上映の後に待機へ切り替えよう。電力と秒数の積を足し合わせる。','1分進む','1分戻す',[['上映終了',mins],['待機終了',mins+wait]]);
      }
      return dial('電球の点灯時間',mins||target/w/60+1,
        ['点灯 '+step+'分 ＝ '+step*60+'秒',w+'W × '+step*60+'秒 ＝ '+w*step*60+'J'],
        target?'目標 '+target+'J に合わせよう。':'指定の分数まで点灯させて消費した電力量を調べよう。','1分進む','1分戻す');
    }
    if(skill==='kinetic-energy-forward'||skill==='kinetic-energy-inverse'){
      const [kg]=values(/(\d+)kg/g),[speed]=values(/(\d+)m\/s/g),[j]=values(/(\d+)J/g);
      return dial('台車の速さ',speed||Math.sqrt(2*j/kg)+1,
        ['速さ '+step+'m/s　速さの2乗 '+step**2,
          '運動エネルギー　'+kg+' × '+step+'² ÷ 2 ＝ '+(kg*step**2/2)+'J'],
        j?'運動エネルギーが '+j+'J になる速さを探そう。':'速さを変えて、運動エネルギーの増え方を調べよう。','＋1m/s','−1m/s');
    }
    if(skill==='heat-capacity-forward'||skill==='heat-capacity-inverse'){
      const [g]=values(/(\d+)g/g),[c]=values(/比熱([\d.]+)J/g),[temp]=values(/(\d+)K/g),[j]=values(/水が(\d+)J/g);
      return dial('水を温める',temp||j/(g*c)+1,
        ['熱容量　'+g+' × '+c+' ＝ '+round(g*c)+'J/K','温度上昇 '+step+'K　受け取る熱量 '+round(step*g*c)+'J'],
        j?'受け取った熱量を '+j+'J に合わせよう。':'温度が 1K 上がるたびに必要な熱量を調べよう。','＋1K','−1K');
    }
    return null;
  }
""";
}
