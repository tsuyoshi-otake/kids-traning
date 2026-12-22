import assert from 'node:assert/strict';

// Check the rendered hands, not just the numeric guide. The minute and hour
// hands must agree even across a full turn or when moving backwards.
export function auditClockMotion(Component, observe, violated) {
  const key='clock motion follows the question in both directions without changing it';
  const app=new Component();
  const nodes=t=>Array.isArray(t)?t.flatMap(nodes):t?.type?[t,...nodes(t.children)]:[];
  const cases=[
    [{subtype:'elapsed-cross-hour',interval:{hour:9,start:40,end:20}},580,40,1],
    [{subtype:'elapsed-minutes',interval:{hour:6,start:5,end:25}},365,20,1],
    [{subtype:'elapsed-hours',interval:{start:9,end:3}},540,6,60],
    [{visual:{h:5,m:30,delta:-15}},330,15,-1],
    [{visual:{h:2,m:45,delta:-60}},165,60,-1],
    [{visual:{h:9,m:25,delta:60}},565,60,1],
    [{isClock:true,ask:'hour',h:9,m:0},0,12,60],
    [{isClock:true,ask:'hour',h:12,m:0},360,12,60],
    [{isClock:true,ask:'minute',h:8,m:35},480,60,1],
    [{isClock:true,ask:'both',h:12,m:57},720,60,1]
  ];
  try {
    for (const [data,start,max,unit] of cases) {
      const q={grade:2,topic:'clock',...data};
      const snapshot=structuredClone(q);
      const first=app.learningActivity(q,0);
      assert.equal(first.slider.max,max);
      assert.deepEqual(first,app.learningActivity({...q,answer:'非公開'},0));
      for(let i=0;i<=max;i++){
        const model=app.learningActivity(q,i),art=nodes(model.visual);
        const moving=art.filter(n=>n.props['data-hand']).slice(-2);
        const t=start+unit*i;
        const departure = data.isClock ? (data.ask==='hour' ? data.h-start/60 : data.m) : max;
        const train = art.find(n=>n.props['data-train']);
        assert.equal(train.props['data-train'],i<departure?'wait':i===departure?'go':'late');
        if(i===departure)assert.match(model.guide,/しゅっぱつ/);
        if(!data.isClock){
          assert.doesNotMatch(model.guide,/\d:\d/);
          const now=(Math.floor(t/60)%12||12)+'じ'+(t%60?app.minuteText(t%60):'');
          assert.ok(model.guide.endsWith(now+'。'),model.guide);
        }
        assert.deepEqual(moving.map(n=>n.props.transform),['rotate('+(t%60)*6+')','rotate('+(t%720)/2+')']);
        assert.equal(art.filter(n=>n.props['data-motion-tick']!==undefined).length,i);
        assert.ok(model.actions.every(a=>a.disabled||a.step>=0&&a.step<=max));
        observe(key);
      }
      assert.equal(app.learningActivity(q,max+1),null);
      assert.deepEqual(app.learningActivity(q,0),first);
      assert.deepEqual(q,snapshot);
    }
    for(const data of [{isClock:true,h:2,m:60},{visual:{h:8,m:0,delta:0}},{subtype:'weekday'}])
      assert.equal(app.learningActivity({topic:'clock',grade:2,...data},0),null);
    for(const [prompt,count,value,unit,weekday] of [
      ['金曜日 の つぎの ようびは？',1,1,'日',5],
      ['月曜日 の まえの ようびは？',1,1,'日',6],
      ['日曜日 の 10日あとは 何曜日？',10,10,'日',2],
      ['1分 は 何秒？',6,60,'秒'],['3分50秒 は 何秒？',23,230,'秒'],
      ['1時間 は 何分？',12,60,'分'],['90分 は 何時間何分？',18,90,'分'],
      ['1日 は 何時間？',24,24,'時間'],['ごぜん は 何時間？',12,12,'時間']
    ]){
      const q={grade:3,topic:'clock',prompt,subtype:unit==='日'?'weekday':undefined};
      for(const offset of [-1,0,1]){
        const model=app.learningActivity(q,count+offset);
        const reading=nodes(model.visual).find(n=>n.props['data-time-unit']===unit).props;
        assert.equal(reading['data-time-fit'],['under','exact','over'][offset+1],prompt);
        if(!offset){
          assert.equal(reading['data-time-value'],value);
          assert.equal(reading['data-weekday'],weekday);
        }
      }
      assert.equal(app.learningActivity(q,count+2),null);
    }
  } catch(error) {
    violated(key,error.message,error.stack);
  }
}
