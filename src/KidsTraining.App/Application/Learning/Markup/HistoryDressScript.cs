namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string HistoryDressScript = """
  historyDress(art,key){
    const {h,path:p,dot:c,oval:o,rect:r}=art;
    const ink='#39364a',hair='#44302e',skin='#ffe1bd',gold='#ffc24d',white='#fff9eb',navy='#27558a',red='#c63f48';
    const colors={woven:'#c98d52',farmer:'#efce8b',official:'#439489',court:'#ec786f',armor:navy,
      peasant:'#708859',robe:'#607dbc',merchant:'#236598',traveler:'#366779',gent:'#38526d',
      worker:'#925a89',cap:'#4280a2',student:'#e95455',shirt:'#f7faf3',apron:'#42a19c'};
    const color=colors[key];
    if(!color)throw Error('Unknown history clothing '+key);
    const long=key==='court',school=key==='student',suit=key==='gent';
    const modern=['shirt','gent','cap','apron'].includes(key);
    const body=[o(31,107,27,5,'#57412846'),
      p('M21 88v15h7l3 -11 3 11h7V88Z',modern||school?ink:'#f9e4b8',ink,1.7),
      o(24,104,7,3.5,'#633c2f'),o(38,104,7,3.5,'#633c2f')];
    if(long||school)body.push(p('M11 54Q6 75 5 99L54 98 51 53Z',hair,ink,2));
    if(key==='traveler'||key==='peasant'||key==='farmer')body.push(r(6,62,20,29,'#dba355','#80502c',2,5));
    body.push(p('M19 67Q30 61 43 67L55 84 44 91 41 78 44 95H17L20 78 16 91 6 84Z',color,ink,2.2),
      c(11,87,4.5,skin,ink,1.6),c(51,87,4.5,skin,ink,1.6));
    if(modern){
      body.push(p('M21 67L31 80 42 67Z',white,ink,1.4),r(16,89,29,7,navy,ink,1.6));
      if(suit)body.push(p('M29 71h5l-1 3 2 8 -4 4 -3 -4 2 -8Z',red),
        p('M19 68l7 12 5 5 6 -6 6 -11M31 85V90','none',ink,1.5));
      if(key==='apron')body.push(p('M22 68l4 9h10l4 -9 3 2 -3 7 5 19H16L22 77 19 70Z',white,navy,1.6),r(25,83,12,7,'#f89070'));
      if(key==='shirt')body.push(p('M32 79v10M40 79v6h-5v-6Z','none',navy,1.4),p('M11 71l29 19','none','#bf623a',3.2));
    }else if(long){
      body.push(p('M22 65L8 71 1 98 16 100 9 104H53L46 99 60 97 54 73 39 64Z','#e45157',ink,1.8),
        p('M19 68L11 91 2 96M42 69L51 91 58 95M14 98H47','none',gold,4.8),
        p('M22 67L17 89 30 96 47 90 39 66Z','#faf3d3','#e88671',2),
        p('M23 68L33 82 40 66M19 89L31 94 45 88','none','#789d58',3.2),
        p('M32 94L19 83Q31 75 45 82Z',gold,'#b35535',1.4));
    }else if(key==='armor'){
      body.push(r(17,67,28,22,navy,ink,2),p('M12 70L3 86 14 91 21 69M42 69L47 91 60 86 50 70',red,ink,2),
        p('M17 87L12 99H49L44 87Z',navy,ink,2),
        ...[73,79,85,92].map(y=>r(17,y,28,2.4,'#ee7853')),c(31,78,4,gold,ink,1.6));
    }else{
      body.push(p('M22 66L33 78M40 66L24 85','none',white,4),
        p('M16 79H45V85H16Z',school?gold:key==='merchant'?gold:'#835336',ink,1.6));
      if(school)body.push(p('M17 80H45L49 98H13Z','#623976',ink,2),
        ...[20,26,32,38].map(x=>p('M'+x+' 83l-1 13','none','#a669a8',1.6)),r(32,74,17,14,navy,ink,1.5),r(34,75,13,2,white));
      if(key==='worker')body.push(p('M15 69L43 88M45 69L16 88','none',white,3));
      if(key==='merchant')body.push(...[20,27,35,41].map(x=>r(x,86,1.4,7,'#8dceec')));
    }
    body.push(c(12,56,4.6,skin,ink,1.6),c(50,56,4.6,skin,ink,1.6),
      o(31,52,20,18,skin,ink,2),p('M11 54Q4 30 28 30Q55 29 51 55L45 47Q34 47 24 41Q21 47 14 47Z',hair,ink,1.8),
      c(23,54,2.2,ink),c(40,54,2.2,ink),o(18,60,3.2,1.7,'#ff9675'),o(45,60,3.2,1.7,'#ff9675'),
      p('M28 60Q31 64 35 60','none',ink,1.8));
    if(long)body.push(p('M30 33Q32 44 14 50V77L9 82Q-1 29 30 29Q57 26 53 79L47 76V49Q32 47 30 33Z',hair));
    if(key==='official')body.push(p('M13 40L13 30 20 29Q22 9 35 14L43 27 49 30V40Z',ink),r(13,34,36,3,'#735048'));
    if(school)body.push(p('M18 31Q-4 16 3 42L18 37Q36 43 30 23Z',red,ink,1.5),c(16,33,4,gold));
    if(key==='armor')body.push(p('M8 44Q13 20 31 22Q50 22 54 44L61 55H49L44 43H16L12 55H2Z',navy,ink,2),
      p('M31 40Q12 35 10 14Q20 28 31 29Q44 26 51 14Q49 35 31 40Z',gold,'#78512b',1.7),c(31,34,5,gold,ink,1.2));
    if(suit)body.push(p('M15 36L13 15Q31 10 47 15L45 36Z',ink),r(15,29,31,6,'#8a6d62'),r(6,35,50,6,ink));
    if(['traveler','peasant','farmer'].includes(key))body.push(p('M2 43L29 19 60 43Z','#efbf5f','#764324',2),
      p('M16 40L29 23 43 40M29 23V41','none','#b87738',1.8));
    if(key==='cap')body.push(p('M9 43Q7 28 29 26Q47 24 51 40L60 44Z',navy,ink,2));
    if(['merchant','robe','woven','worker'].includes(key))body.push(o(29,29,8,7,hair,ink,1.7));
    if(key==='merchant'||key==='woven')body.push(p('M10 41Q30 34 51 41','none',key==='merchant'?white:'#c78342',4));
    return h('g',{'data-history-dress':key},...body);
  }
""";
}
