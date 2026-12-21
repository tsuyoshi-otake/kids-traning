namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ReadingNatureScript = """
  readingNature(art){
    const {h,path:p,dot:c,oval:o,rect:r,stamp:s,text,add,ink,leaf,water,red,cream,gold,tan}=art;
    add('sun','太陽',()=>[...Array.from({length:8},(_,i)=>h('g',{transform:'rotate('+i*45+' 50 50)'},p('M50 5V15','none','#f69d18',6))),c(50,50,27,'#ffd253','#f49e22',3)]);
    add('cloud','雲',()=>[p('M18 73C-6 68 1 37 21 39C22 16 54 14 62 34C74 22 90 36 86 46C104 53 95 74 83 73Z','#fff','#aac9dc')]);
    add('drop','水',()=>[p('M50 7C49 20 20 46 20 62A30 30 0 0 0 80 62C80 43 55 19 50 7Z',water,'#247baa'),p('M33 57q-4 15 12 20','none','#eefcff',6)]);
    add('wind','かぜ',()=>[p('M5 39H66a14 14 0 1 0-14-14M15 54H81a10 10 0 1 1-10 10M6 68H42a10 10 0 1 1-10 10','none','#3495ba',6)]);
    add('wave','音',()=>[p('M18 39Q30 50 18 61M35 26Q61 50 35 74M54 12Q95 50 54 88','none','#cf5930',7)]);
    add('bubbles','',()=>[c(31,66,15,'#def8ff','#5fb8dc'),c(63,35,9,'#def8ff','#5fb8dc'),c(28,16,6,'#def8ff','#5fb8dc')]);
    add('stone','石',()=>[p('M6 68Q5 43 30 34Q52 7 74 32Q93 36 94 65Q63 84 6 68Z','#899eab',ink),p('M26 44Q38 30 55 33','none','#c5d4da',7)]);
    add('grass','草',()=>[p('M13 89Q19 59 4 38Q30 43 35 65Q23 24 47 5Q42 40 55 63Q61 30 89 20Q76 45 75 69L95 50L86 89Z','#47a669','#247748')]);
    add('tree','木',()=>[p('M35 93L44 48H56L66 93Z','#a26942','#735038'),c(29,42,24,'#4caa62'),c(71,41,23,leaf),c(49,30,28,'#6bbe6e'),
      p('M27 24Q34 12 43 13M62 49l13-5','none','#b9e37d',5),p('M50 75V50M50 67L32 51M50 60L65 46','none','#845731',5)]);
    add('seed','たね',()=>[o(50,73,44,12,'#b8774a'),o(51,49,16,11,'#85522c',ink),p('M40 47q9-9 18-2','none','#eac58a',3)]);
    add('soil','土',()=>[o(50,74,45,14,'#ae7349'),o(38,70,6,3,'#83512f'),o(68,76,6,3,'#83512f')]);
    add('sprout','め',()=>[s('soil'),p('M50 72Q36 44 58 37Q79 38 65 50','none',leaf,8)]);
    add('leaves','はが二まい',()=>[s('soil'),p('M50 74V36','none',leaf,6),p('M50 53Q8 53 9 14Q43 11 50 53Q54 10 90 12Q94 49 50 53Z','#83cf5d','#2d8748')]);
    const flower=(color,open)=>[p('M50 94V38','none',leaf,6),p('M50 83Q18 80 20 54Q45 55 50 83Q56 62 79 61Q76 82 50 83Z',leaf),
      ...(open?[...[[50,17],[32,31],[38,49],[62,49],[68,31]].map(([x,y])=>c(x,y,13,color,ink,1.4)),c(50,35,11,gold,'#b8751d',2)]:[o(50,33,13,21,color,ink)])];
    for(const [id,name,color,open] of [['bud','つぼみ','#89c455',false],['redBud','赤いつぼみ',red,false],['whiteFlower','白い花','white',true],['flower','赤い花',red,true]])add(id,name,()=>flower(color,open));
    add('roots','根',()=>[s('leaves',50,28,72),r(4,48,92,48,'#bf8661'),p('M50 47V92M50 54L26 73 22 87M50 64L76 79 83 92 M35 67L17 64M50 78L38 89M66 75L80 65','none',cream,4)]);
    add('rootsWater','根と水',()=>[s('roots'),s('drop',18,67,23),s('drop',84,74,22)]);
    add('vine','つる',()=>[p('M51 95C8 75 98 72 53 54S26 39 52 30S43 8 40 10','none','#348454',5),o(27,40,15,8,leaf),o(72,69,13,8,leaf)]);
    add('poleVine','ぼうとつる',()=>[r(47,2,9,97,'#c4935a','#89501d',2),s('vine')]);
    add('waterFlower','水をやる',()=>[s('flower',28,63,68),s('waterCan',71,27,55,false,-20),s('drop',44,45,15)]);
    add('puddle','水たまり',()=>[o(50,70,46,15,water),p('M21 68q11 8 31 5','none','#c9f8fb',5)]);
    add('runoff','高い方から流れる水',()=>[p('M2 23L86 84H98V94H2Z','#aa7c51'),p('M9 16L81 70m-17 0h17V52','none','#2c8bca',6),s('puddle',79,77,40)]);
    add('treeSnow','木の下の雪',()=>[s('tree'),o(50,91,49,8,'white','#96c7e6')]);
    add('longShadow','長いかげ',()=>[p('M7 69L76 77 84 93 4 80Z','#4a6561'),s('tree',24,47,76),s('stone',86,83,23)]);
    add('shortShadow','短いかげ',()=>[o(39,80,22,9,'#4a6561'),s('tree',55,47,76),s('stone',16,80,23)]);
    add('poleShadow','ぼうのかげ',()=>[p('M23 77L86 89','none','#597275',7),r(20,12,6,66,tan,ink)]);
    add('waterFlowers','白い花が三つ',()=>[s('whiteFlower',21,59,38),s('whiteFlower',49,43,38),s('whiteFlower',79,59,38)]);
    add('clearRiver','石が見える',()=>[s('stone',37,78,38),s('stone',70,78,38),r(4,28,92,60,'#44bef74d',water)]);
    add('cloudyRiver','石が見えない',()=>[r(4,28,92,60,'#ac936c','#997555')]);
    add('vapour','水じょう気',()=>[p('M22 90V20m-9 12 9-12 9 12M50 75V9m-9 12 9-12 9 12M78 90V20m-9 12 9-12 9 12','none','#4284aa',5)]);
    add('branch','一輪の花',()=>[p('M3 73L91 29M31 60L36 25M55 49L82 60','none','#855233',6),s('flower',65,36,38)]);
    add('petals','花びら',()=>[[15,39],[40,21],[62,55],[74,80],[28,87]].map(([x,y])=>o(x,y,7,4,'#fd948f','#e96060')));
    add('berry','赤い実',()=>[p('M40 54Q41 25 72 10M64 52L52 27','none',leaf,6),o(29,23,24,11,leaf),c(32,63,21,red,ink),c(68,64,20,red,ink),c(26,56,5,cream)]);
    add('orange','みかん',()=>[o(50,58,40,34,'#ff9e23','#b75f18'),o(59,21,18,7,leaf),p('M26 42l-5 10','none','#ffde80',6)]);
    for(const [name,color,label] of [['apple',red,'赤いりんご'],['greenApple','#9bcd43','青いりんご']])
      add(name,label,()=>[p('M50 25C8 4-6 61 28 88Q39 95 50 90Q65 95 74 86C102 54 90 4 50 25Z',color,ink),p('M50 28L46 9','none',ink,5),o(62,14,12,6,leaf),o(29,41,6,9,cream)]);
    add('acorn','どんぐり',()=>[p('M21 43Q19 79 50 96Q82 78 79 43Z','#ce8436',ink),p('M15 43Q16 14 50 14Q83 14 85 43Z','#8e5e3a',ink),p('M50 14L42 5','none',ink,6)]);
  }
""";
}
