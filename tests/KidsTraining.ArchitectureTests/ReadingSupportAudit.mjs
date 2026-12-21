import assert from 'node:assert/strict';

export function auditReadingSupport(Component,observe,violated) {
  const title='reading support separates conditions while keeping every number and the original prompt';
  try {
    observe(title);
    const app=new Component();
    const check=(q,...facts)=>{
      const original=structuredClone(q),text=app.supportedPrompt(q);
      assert.equal(typeof text,'string',q.prompt);
      const lines=text.split('\n');
      assert.ok(lines.length>=2&&lines.length<=4&&lines.every(s=>s.trim()===s&&s.length>0),text);
      assert.ok(lines.at(-1).endsWith('？'),text);
      assert.deepEqual(text.match(/\d+/g),q.prompt.match(/\d+/g));
      assert.equal(app.supportedPrompt({...q,answer:'答えを見せない',explanation:'非公開'}),text);
      assert.deepEqual(q,original);
      for(const fact of facts)assert.ok(text.includes(fact),text);
      return text;
    };
    const stamp={topic:'story',grade:2,prompt:'切手が 6枚、封筒が 15枚 あります。どちらが 何枚 おおいですか？'};
    check(stamp,'きってが 6まい。','ふうとうが 15まい。','どちらが');
    check({...stamp,grade:1,prompt:'どんぐりが 8こ。3こ つかうと のこりは なんこ？'},'どんぐりが 8こ。','3こ つかう','のこりは なんこ？');
    check({...stamp,prompt:'ノートを いくつか もっていました。7さつ もらったので 15さつに なりました。はじめは なんさつ？'},'ノート','7さつ','15さつ','はじめは なんさつ？');
    check({...stamp,prompt:'バスから 7人 おり、3人 のって、いま 24人です。はじめは 何人？'},'7人 おりた','3人 のった','はじめは');
    check({...stamp,grade:3,prompt:'リボンを 307cm 使いました。のこりは 117cm です。もとの 長さは 何cm？'},'307cm','117cm','もとは');
    const compare={...stamp,subtype:'story-compare',visual:{base:30,diff:7,more:false,unit:'こ'},
      prompt:'あおいさんは りんごを 30こ もっています。けんさんは あおいさんより 7こ 少なく もっています。けんさんは なんこ？'};
    check(compare,'けんさんは あおいさんより','7こ すくない','けんさんは なんこ？');
    check({grade:3,topic:'rika',prompt:'はれた日に、かげの むきが 時間で かわる わけは？'},'はれた日','かげの むき','どうして？');
    check({grade:4,topic:'rika',prompt:'同じモーターが10秒間に回った数は、乾電池1個で30回、2個の直列で50回でした。この記録から言えるのは？'},'同じ モーター','2個の 直列で 50回');
    const festival=check({grade:4,topic:'shakai',prompt:'同じ祭りの写真で、30年前は木の橋を、今年は石の橋をみこしが渡っている。写真だけでくらべられるのは？'},
      '同じ 祭り','みこし','30年前は 木の 橋','今年は 石の 橋','写真だけで');
    assert.ok(festival.split('\n').length>=3);
    for(const patch of [{topic:'bun'},{grade:5},{display:{prompt:'別の表記'}},{readingTarget:'切手'},{prompt:stamp.prompt+' べつの条件。'}])
      assert.equal(app.supportedPrompt({...stamp,...patch}),null);
    assert.equal(app.supportedPrompt({...compare,visual:{...compare.visual,more:true}}),null);
    assert.equal(app.supportedPrompt(null),null);
  } catch(error) {
    violated(title,error.message,error.stack);
  }
}
