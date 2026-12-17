namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillTypingBankScript()
    {
        return """
  // IME keystrokes for the kana shown on screen. Keep ぢ / づ and を
  // distinct from their sound-alikes even when a voice pronounces them alike.
  drillKanaSpellings(){
    if(this._drillKanaSpellings)return this._drillKanaSpellings;
    this._drillKanaSpellings={
      あ:['a'],い:['i'],う:['u'],え:['e'],お:['o'],
      か:['ka'],き:['ki'],く:['ku'],け:['ke'],こ:['ko'],
      さ:['sa'],し:['shi','si'],す:['su'],せ:['se'],そ:['so'],
      た:['ta'],ち:['chi','ti'],つ:['tsu','tu'],て:['te'],と:['to'],
      な:['na'],に:['ni'],ぬ:['nu'],ね:['ne'],の:['no'],
      は:['ha'],ひ:['hi'],ふ:['fu','hu'],へ:['he'],ほ:['ho'],
      ま:['ma'],み:['mi'],む:['mu'],め:['me'],も:['mo'],
      や:['ya'],ゆ:['yu'],よ:['yo'],
      ら:['ra'],り:['ri'],る:['ru'],れ:['re'],ろ:['ro'],
      わ:['wa'],を:['wo'],ん:['n','nn'],
      が:['ga'],ぎ:['gi'],ぐ:['gu'],げ:['ge'],ご:['go'],
      ざ:['za'],じ:['ji','zi'],ず:['zu'],ぜ:['ze'],ぞ:['zo'],
      だ:['da'],ぢ:['di'],づ:['du'],で:['de'],ど:['do'],
      ば:['ba'],び:['bi'],ぶ:['bu'],べ:['be'],ぼ:['bo'],
      ぱ:['pa'],ぴ:['pi'],ぷ:['pu'],ぺ:['pe'],ぽ:['po']
    };
    return this._drillKanaSpellings;
  }
  drillKanaCombinations(parts){
    return parts.reduce((prefixes,options)=>
      prefixes.flatMap(prefix=>options.map(code=>prefix+code)),['']);
  }
  drillTypingKeys(){
    if(this._drillTypingKeys)return this._drillTypingKeys;
    // Each key shares the finger of its home position on a QWERTY keyboard.
    const fingers={
      A:'ひだりの こゆび',S:'ひだりの くすりゆび',D:'ひだりの なかゆび',F:'ひだりの ひとさしゆび',
      J:'みぎの ひとさしゆび',K:'みぎの なかゆび',L:'みぎの くすりゆび',';':'みぎの こゆび'
    };
    const keyRows=[
      ['まんなかの だん',[
        ['F','F','ふたつの ぽっちの うち、ひだりの キーだよ。'],
        ['J','J','ふたつの ぽっちの うち、みぎの キーだよ。'],
        ['D','D','Fの ひだりどなりだよ。'],
        ['K','K','Jの みぎどなりだよ。'],
        ['S','S','Dの ひだりどなりだよ。'],
        ['L','L','Kの みぎどなりだよ。'],
        ['A','A','Sの ひだりどなりだよ。'],
        ['G','F','Fの みぎどなりだよ。'],
        ['H','J','Jの ひだりどなりだよ。']
      ]],
      ['うえの だん',[
        ['R','F','Fの ななめ ひだりうえだよ。'],
        ['U','J','Jの ななめ ひだりうえだよ。'],
        ['T','F','Rの みぎどなりだよ。'],
        ['Y','J','Tと Uの あいだだよ。'],
        ['E','D','Rの ひだりどなりだよ。'],
        ['I','K','Uの みぎどなりだよ。'],
        ['W','S','Eの ひだりどなりだよ。'],
        ['O','L','Iの みぎどなりだよ。'],
        ['Q','A','Wの ひだりどなりだよ。'],
        ['P',';','Oの みぎどなりだよ。']
      ]],
      ['したの だん',[
        ['V','F','Fの ななめ みぎしただよ。'],
        ['M','J','Jの ななめ みぎしただよ。'],
        ['B','F','Vの みぎどなりだよ。'],
        ['N','J','Bと Mの あいだだよ。'],
        ['C','D','Vの ひだりどなりだよ。'],
        ['X','S','Cの ひだりどなりだよ。'],
        ['Z','A','Xの ひだりどなりだよ。']
      ]]
    ];
    const layout={};
    for(const [sec,keys] of keyRows){
      for(const [letter,home,hint] of keys){
        layout[letter]={sec,home,hint,finger:fingers[home]};
      }
    }
    this._drillTypingKeys=layout;
    return layout;
  }
  buildDrillTypingBank(){
    const list=[];
    const add=(sec,text,accepted,hint,explanation)=>{
      list.push({no:list.length+1,kind:'typing',sec,text,ans:accepted[0],accepted,hint,explanation});
    };
    const layout=this.drillTypingKeys();
    for(const [letter,{sec,home,hint,finger}] of Object.entries(layout)){
      const back=letter===home?'うったら そこで まとう。':'うったら '+home+'に もどそう。';
      add(sec,letter,[letter.toLowerCase()],hint,finger+'で うつよ。'+back);
    }

    // The first spelling is the example. Combine alternatives per kana, so
    // either spelling of ち works with either spelling of つ in ちかてつ.
    const spellings=this.drillKanaSpellings();
    const keySequence=code=>code.toUpperCase().split('').join(' → ');
    const kanaQuestion=(sec,text)=>{
      const parts=Array.from(text,kana=>spellings[kana]);
      const accepted=this.drillKanaCombinations(parts);
      if(parts.length===1){
        const [code,other]=parts[0];
        const tip=other?keySequence(other)+' でも いいよ。':code.length===1?'キーを ひとつ だけ うつよ。':'ひだりから じゅんに うとう。';
        add(sec,text,accepted,layout[code[0].toUpperCase()].hint,'「'+text+'」は '+keySequence(code)+'。'+tip);
        return;
      }
      const first=keySequence(parts[0][0]);
      const chunks=parts.map(options=>options[0].toUpperCase()).join(' ・ ');
      const tips=parts.map(([code,other],i)=>other?'「'+text[i]+'」は '+other.toUpperCase()+' でも いいよ。':'').join('');
      add(sec,text,accepted,'はじめの「'+text[0]+'」は '+first+' だよ。',
        chunks+'。'+(tips||'ひとつの かなずつ、くぎって うとう。'));
    };

    // 24 single kana, then 25 two-kana words and 25 longer words.
    for(const row of ['あいうえお','かきくけこ','さしすせそ','たちつてと','やゆよ']){
      for(const kana of row)kanaQuestion(row[0]+'ぎょう',kana);
    }
    kanaQuestion('んの うちかた','ん');
    const words=[
      ['ふたもじ あいうえお',['あか','いけ','うた','えき','おと']],
      ['ふたもじ おさらい',['かさ','くつ','すし','たこ','つき']],
      ['ふたもじ いきもの',['いぬ','ねこ','うま','とり','かめ']],
      ['ふたもじ からだ',['みみ','はな','くち','あし','ゆび']],
      ['ふたもじ そとで',['やま','そら','ゆき','ふね','にじ']],
      ['いきもの',['うさぎ','きつね','ひつじ','さかな','あひる']],
      ['たべもの',['いちご','りんご','とまと','たまご','おにぎり']],
      ['みのまわり',['つくえ','はさみ','ふくろ','えんぴつ','くつした']],
      ['そとで',['さくら','すなば','くるま','あさがお','ひまわり']],
      ['しあげ',['たけのこ','にわとり','ながぐつ','ともだち','ちかてつ']]
    ];
    for(const [sec,items] of words)for(const word of items)kanaQuestion(sec,word);
    return list;
  }
  drillKanaCourse(){
    return {
      id:'kana',grade:1,total:100,badge:'1年生から',title:'かなと ローマじ',format:'typing',
      sub:'あいうえおから ちいさい っや のばす おとまで',
      cuts:[[20,'あ から と'],[46,'な から ん'],[71,'てんてんと まる'],
        [86,'ちいさい ゃゅょ'],[93,'ちいさい っ'],[100,'のばす おと']],
      color:'#297d96',edge:'#195b77',shade:'#e4f7f7'
    };
  }
  buildDrillKanaBank(){
    const list=[],spellings=this.drillKanaSpellings();
    const add=(sec,text,accepted,hint,explanation)=>{
      list.push({no:list.length+1,kind:'typing',sec,text,speech:text,ans:accepted[0],accepted,hint,explanation});
    };
    const keys=code=>code.toUpperCase().split('').join(' → ');
    const rows=['あいうえお','かきくけこ','さしすせそ','たちつてと','なにぬねの','はひふへほ',
      'まみむめも','やゆよ','らりるれろ','わをん','がぎぐげご','ざじずぜぞ','だぢづでど','ばびぶべぼ','ぱぴぷぺぽ'];
    for(const row of rows){
      for(const kana of row){
        const choices=spellings[kana],code=choices[0],first=code[0].toUpperCase();
        const base=kana.normalize('NFD')[0],mark=base===kana?'':row[0]==='ぱ'?'まる':'てんてん';
        const hint=kana==='ん'?'Nの キーを さがそう。':kana==='を'?'「お」と ちがって Wから はじめよう。':
          mark?'「'+base+'」に '+mark+'が ついたね。'+first+'から はじめよう。':
          code.length===1?'「あいうえお」は A I U E O。ひとつ えらぼう。':first+'から はじめよう。さいごは A I U E Oの どれかな？';
        const extra=choices.length>1?' '+keys(choices[1])+' でも いいよ。':'';
        add(row[0]==='わ'?'わ・を・ん':row[0]+'ぎょう',kana,choices,hint,'「'+kana+'」は '+keys(code)+'。'+extra);
      }
    }

    // A direct syllable and entering the small kana separately are both valid.
    const blends=[
      ['きゃ','kya'],['きゅ','kyu'],['きょ','kyo'],
      ['しゃ','sha','sya'],['しゅ','shu','syu'],['しょ','sho','syo'],
      ['ちゃ','cha','tya','cya'],['ちゅ','chu','tyu','cyu'],['ちょ','cho','tyo','cyo'],
      ['にゃ','nya'],['ひゅ','hyu'],['びょ','byo'],['ぴょ','pyo'],['りゅ','ryu'],['じゃ','ja','jya','zya']
    ];
    for(const [text,...direct] of blends){
      const vowel=direct[0].slice(-1),ending=vowel.toUpperCase(),small=text[1];
      const separate=this.drillKanaCombinations([spellings[text[0]],['xy','ly'],[vowel]]);
      const alternative=direct.length>1?' '+keys(direct[1])+' でも いいよ。':'';
      add('ちいさい '+small,text,direct.concat(separate),
        '「'+text+'」は ふたもじで ひとつの おと。さいごは '+ending+' だよ。',
        '「'+text+'」は '+keys(direct[0])+'。'+alternative+'「'+small+'」だけなら X → Y → '+ending+' だよ。');
    }

    // Keep the doubled consonant tied to the spelling that follows it.
    for(const [text,start,...tails] of [
      ['きって','ki','te'],['ねっこ','ne','ko'],['らっぱ','ra','pa'],['こっぷ','ko','pu'],
      ['ざっし','za','shi','si'],['まっすぐ','ma','sugu'],['まっちゃ','ma','cha','tya','cya']
    ]){
      const doubled=tails.map(tail=>start+tail[0]+tail);
      if(text==='まっちゃ')doubled.push('matcha');
      const explicit=this.drillKanaCombinations([[start],['xtu','ltu','xtsu','ltsu'],tails]);
      const key=tails[0][0].toUpperCase();
      add('ちいさい っ',text,doubled.concat(explicit),
        '「っ」の つぎの おとの はじめを 2かい うとう。',
        keys(doubled[0])+'。'+key+'を 2かい うつと「っ」が はいるよ。「っ」だけなら X → T → U だよ。');
    }

    for(const [text,sound] of [
      ['おばあさま','ばあ'],['しいたけ','しい'],['くうき','くう'],['おねえさま','ねえ'],
      ['せんせい','せい'],['こおり','こお'],['ぼうし','ぼう']
    ]){
      const options=this.drillKanaCombinations(Array.from(text,ch=>spellings[ch]));
      const kana=sound[1],letter=spellings[kana][0].toUpperCase();
      add('のばす おと',text,options,'「'+sound+'」の 2もじめは「'+kana+'」だよ。',
        keys(options[0])+'。「'+sound+'」は '+spellings[sound[0]][0].toUpperCase()+'の あとに '+letter+'を うとう。');
    }
    return list;
  }
""";
    }
}
