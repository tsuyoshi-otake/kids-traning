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
  } catch(error) {
    violated(key,error.message,error.stack);
  }
}
