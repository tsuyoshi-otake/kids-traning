import assert from 'node:assert/strict';

// Reach each result via visible controls, so a correct but unreachable
// calculation cannot pass a scenario.
export function auditSecondaryGames(check,playThrough) {
  check('festival receipts require the right fee or both attendance and sales',app=>{
    const price=(...moves)=>playThrough(n=>app.ticketGame(false,n),...moves);
    const add='＋50円',first=[add,add,add];
    assert.equal(price(...first).total,850);
    assert.ok(price(...first,'次の公演へ',...first,add,add).matched);
    const sales=(...moves)=>playThrough(n=>app.ticketGame(true,n),...moves);
    const a='生徒＋',b='一般＋',six=[a,a,a,a,b,b];
    assert.equal(sales(...six).count,6);
    assert.ok(!sales(...six).matched);
    const fixed=[...six,'生徒−',b];
    assert.equal(sales(...fixed).total,2400);
    assert.ok(sales(...fixed,'次の公演へ',...six,a).matched);
  });
  check('both orientations fit the courtyard and a path changes the maximum',app=>{
    const grow='奥行き＋1m',plant='この案で植える';
    const garden=(high,...moves)=>playThrough(n=>app.gardenGame(high,n),...moves,plant);
    const small=[grow,grow],large=[...small,...small,...small];
    assert.ok(!garden(false).matched);
    assert.equal(garden(false,plant,'設計に戻る',...small).area,32);
    assert.equal(garden(false,...large).width,4);
    const best=[...small,grow];
    assert.equal(garden(true,...best).area,50);
    const restricted=garden(true,...best,plant,'通路を確保する',...small);
    assert.ok(restricted.matched&&restricted.area===48);
  });
  check('the seat total accounts for the row count and aisle width',app=>{
    const venue=(...moves)=>playThrough(n=>app.auditoriumGame(n),...moves);
    const a='初項 ＋1',d='公差 ＋1',first=[a,a,a,d,d];
    assert.match(venue(...first,d).guide,/通路/);
    assert.equal(venue(...first).sum,40);
    const next=venue(...first,'次の会場へ',a,a,d,d);
    assert.ok(next.hit&&next.sum===48&&next.last===13);
  });
  check('kayak strokes add vectors, cancel and undo before reaching both buoys',app=>{
    const kayak=(...moves)=>playThrough(n=>app.kayakGame(n),...moves);
    const a='＋a',b='＋b',back='−b';
    assert.equal(kayak(b,back).strokes,0);
    assert.ok(!kayak(a,a,a).reached);
    const first=[a,a,a,'1手戻す',b],at=kayak(...first);
    assert.deepEqual([at.x,at.y],[3,4]);
    const next=kayak(...first,'次のブイへ',a,back,back);
    assert.ok(next.reached&&next.x===4&&next.y===-3);
  });
  check('reflection matches incidence at every mirror angle and each star is reachable',app=>{
    const right='右を上げる',left='左を上げる',next='次の舞台へ';
    for(let i=0;i<21;i++)assert.equal(app.mirrorGame(i).reflection,app.mirrorGame(i).incidence);
    const stage=(...moves)=>playThrough(n=>app.mirrorGame(n),...moves);
    const one=[right,right,right],two=[...one,next,left,left];
    assert.equal(stage(...one).incidence,55);
    assert.equal(stage(...two).incidence,65);
    assert.ok(stage(...two,next,right,right,right,right).hit);
  });
  check('parallel lights draw four times the current, energy also depends on time',app=>{
    const lights=(high,...moves)=>playThrough(n=>app.eventPowerGame(high,n),...moves);
    const volts='電圧を上げる',perform='本番へ',time='1時間延長',power='100W増やす';
    assert.equal(lights(false,volts).current,0.2);
    const live=lights(false,volts,perform,'並列');
    assert.ok(live.matched&&live.current===0.8);
    const rehearsal=[time,time,power];
    assert.equal(lights(true,...rehearsal,power).wattHours,900);
    const show=lights(true,...rehearsal,perform,power,'1時間短縮');
    assert.ok(show.matched&&show.wattHours===600);
  });
  check('coaster return height ignores mass while launch energy scales with mass and speed squared',app=>{
    const launch=(high,...moves)=>playThrough(n=>app.coasterGame(high,n),...moves,'走らせる');
    const higher='高くする',heavy='8kgに変更',faster='加速',run='走らせる';
    assert.ok(!launch(false).hit);
    const light=launch(false,higher),loaded=launch(false,higher,run,heavy);
    assert.ok(light.hit&&loaded.hit&&light.height===loaded.height);
    assert.equal(loaded.energy,4*light.energy);
    assert.equal(launch(true,heavy).energy,16);
    assert.match(launch(true,heavy).guide,/速さを2倍/);
    assert.equal(launch(true,faster,faster).energy,16);
    const second=launch(true,faster,faster,run,'次の目標',faster,faster,faster);
    assert.ok(second.hit&&second.energy===36);
    const alternate=launch(true,heavy,run,'次の目標',heavy,faster);
    assert.ok(alternate.hit&&alternate.energy===second.energy);
  });
  check('twice the water needs twice the heat for the same temperature rise',app=>{
    const heat=(...moves)=>playThrough(n=>app.teaGame(n),...moves,'加熱する');
    const add='＋10秒',half=[add,add,add],twice=[...half,'加熱する','2杯分に挑戦',...half];
    assert.equal(heat(...half).temp,50);
    assert.equal(heat(...twice).temp,35);
    const two=heat(...twice,...half);
    assert.ok(two.ready&&two.energy===25200);
  });
  check('roadworks, a scale error and the walking limit each change the route',app=>{
    const walk=(...moves)=>playThrough(n=>app.commuteGame(n),...moves);
    const closed=['A 3.5cm','C 3cm','工事情報を重ねる'];
    assert.match(walk(...closed).guide,/通行止め/);
    const long=[...closed,'Dに変更','750m','距離を計算し直す','1875m'];
    assert.match(walk(...long).guide,/75mオーバー/);
    assert.match(walk(...long,'AをBに変更','1750m').guide,/登校も完了/);
  });
  check('a demand shift changes equilibrium price and quantity after a shortage',app=>{
    const market=(high,...moves)=>playThrough(n=>app.festivalMarketGame(high,n),...moves,'販売する');
    const raise='50円上げる',sell='販売する';
    assert.equal(market(false).sold,2);
    assert.match(market(false,raise,raise,raise).guide,/売れ残り/);
    const morning=[sell,raise,raise];
    assert.equal(market(false,...morning).sold,6);
    const afternoon=[...morning,sell,'午後に進む'];
    assert.equal(market(true,...afternoon).demand,10);
    const result=market(true,...afternoon,sell,raise);
    assert.ok(result.price===250&&result.supply===result.demand&&result.sold===8);
  });
  check('survey proposals limit claims to respondents and separate intent from usage',app=>{
    const survey=(high,...moves)=>playThrough(n=>app.surveyGame(high,n),...moves);
    const ask='図書室で聞く',submit='校長に提案',edit='主語を変える',both=[ask,'校庭で聞く',submit];
    assert.ok(!survey(false,...both).approved);
    assert.ok(survey(false,...both,'書き直す',edit,submit).approved);
    const draw=[ask,'全校から抽選',edit];
    assert.ok(!survey(true,...draw,submit).approved);
    assert.match(survey(true,...draw,'計画を変える',submit,'試行結果を見る').guide,/5人/);
  });
  check('staff scheduling restores helpers on undo and clears the queue without a high peak',app=>{
    const queue=(...moves)=>playThrough(n=>app.queueGame(n),...moves);
    const normal='通常で進む',help='応援を呼ぶ';
    assert.equal(queue(help,'1分戻す').left,3);
    assert.equal(queue(normal,normal,normal,normal,normal).waiting,5);
    const service=queue(normal,help,help,normal,help);
    assert.ok(service.hit&&service.peak===1&&service.left===0);
  });
  check('reading both updates can recover from lateness or a missed transfer',app=>{
    const movie=(high,...moves)=>playThrough(n=>app.exchangeGame(high,n),...moves,'乗車する');
    const read='時刻の連絡を読む',ride='乗車する',meet="You're right on time!";
    const sunday=["Sorry, I'm busy.",'Sunday is fine!',read];
    assert.match(movie(false,...sunday).speech,/20 minutes late/);
    assert.equal(movie(false,...sunday,ride,'列車を選び直す','1:15 発に変更').speech,meet);
    const early='2:15 発に変更',local=['Sounds good!','各駅停車に乗る',read,early];
    assert.match(movie(true,...local).speech,/already left/);
    assert.equal(movie(true,...local,ride,'最初の列車を変える','急行に乗る',read,'Lake 行きに変更',early).speech,meet);
  });
  check('the sports desk requires evidence when wins and win rate move in opposite directions',app=>{
    const proof='編集長に見せる',rate='勝率を計算',flip='rose / fell';
    const edit=(...moves)=>playThrough(n=>app.sportsDeskGame(n),...moves,proof);
    assert.ok(!edit(flip).approved);
    const first=[flip,proof,'編集に戻る',rate];
    assert.equal(edit(...first).speech,'We won more games. Our win rate fell.');
    const next=edit(...first,proof,'次のチーム',rate,'more / fewer');
    assert.ok(next.approved);
    assert.equal(next.speech,'We won fewer games. Our win rate rose.');
  });
}
