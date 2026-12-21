namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string ReadingAnimalScript = """
  readingAnimals(art){
    const {path:p,dot:c,oval:o,rect:r,stamp:s,text,add,ink,leaf,water,red,cream,gold,tan}=art;
    const pet=(cat,nap)=>[
      p(cat?'M44 82Q98 97 89 56':'M45 80Q87 68 86 36','none',ink,13),
      p(cat?'M44 82Q98 97 89 56':'M45 80Q87 68 86 36','none',cat?gold:tan,8),
      o(53,nap?72:66,32,nap?16:24,cat?gold:tan,ink),
      o(30,86,15,6,cream,ink),o(62,86,13,6,cream,ink),
      art.h('g',{transform:nap?'translate(-2 28) rotate(-8 35 42)':'translate(0 0)'},
        cat?p('M11 35L11 8 29 19Q39 16 48 19L65 8 64 35Q75 64 39 64Q2 64 11 35Z',gold,ink):
          o(39,39,28,27,'#f4b867',ink),
        cat?p('M17 24L16 17 23 22M53 22L60 17 59 24','#f99b8a'):p('M18 16Q4 12 3 43Q19 50 25 20M54 17Q79 6 77 41Q61 50 54 17','#ac5d2d',ink),
        o(39,51,17,12,cream),
        ...(nap?[p('M18 41q5 5 10 0M48 41q5 5 10 0','none',ink,3),text(82,25,'z',ink,15),text(92,13,'z',ink,11)]:
          [c(25,37,3.5,ink),c(52,37,3.5,ink)]),
        o(39,46,cat?3.5:6,cat?2.5:4,ink),
        p('M39 49Q32 56 29 51M39 49Q44 55 48 51','none',ink,2),
        ...(cat?[p('M19 48H4M19 53L5 57M57 48H74M57 54L73 58M33 20v7m10-7v6','none','#89511c',2)]:
          [p('M34 54Q39 70 45 54','#ff8796')]))
    ];
    add('napCat','ねているねこ',()=>pet(true,true));
    add('cat','ねこ',()=>pet(true,false));
    add('dog','いぬ',()=>[...pet(false,false),p('M81 24l-4-8m13 12l5-6','none',ink,3)]);
    for(const [id,name,color] of [['whiteRabbit','しろいうさぎ','white'],['blackRabbit','くろいうさぎ','#393c51']]){
      const face=id==='whiteRabbit'?ink:cream;
      add(id,name,()=>[o(36,29,11,26,color,ink),o(64,29,11,26,color,ink),o(36,27,5,17,'#ffc2bc'),o(64,27,5,17,'#ffc2bc'),
        o(50,81,18,15,color,ink),o(50,60,34,25,color,ink),c(33,60,3,face),c(67,60,3,face),p('M46 69l4-3 4 3','none',face,3)]);
    }
    add('fish','青いさかな',()=>[p('M32 51L4 29V76Z',water,ink),p('M39 33L58 13 69 35Z',water,ink),
      o(60,53,35,25,'#379ddb',ink),p('M58 47L39 53 58 65Z','#81d8f5',ink),c(78,46,7,'white'),c(80,46,4,ink)]);
    const bird=(color,nap)=>[p('M25 52L5 38 11 61 28 69Z',color,ink),o(45,59,32,26,color,ink),c(64,39,22,color,ink),
      o(37,59,18,11,cream,ink),p('M84 35L98 43 84 46Z',gold,ink),p('M41 85v7H50M60 82v10H69','none',ink,3),
      nap?p('M67 35q5 5 9 0','none',ink,3):c(72,35,3,color===ink?cream:ink)];
    for(const [id,name,color] of [['sparrow','すずめ',tan],['crow','からす',ink],['chick','ひよこ',gold]])add(id,name,()=>bird(color,false));
    add('chickRun','走るひよこ',()=>[s('chick',57,55,81),p('M8 33h20M3 49h15','none',ink,4)]);
    add('chickNap','ねむるひよこ',()=>[...bird(gold,true),text(86,16,'z',ink,21)]);
    add('bear','くま',()=>[c(21,22,17,tan,ink),c(79,22,17,tan,ink),c(50,53,41,tan,ink),c(34,49,4,ink),c(66,49,4,ink),o(50,70,19,15,cream),o(50,65,9,6,'black')]);
    add('frog','かえる',()=>[o(50,58,43,30,'#7bbe62',ink),...([27,73].flatMap(x=>[c(x,33,16,'#7bbe62',ink),c(x,33,10,'white'),c(x,33,5,ink)])),p('M27 63Q50 86 73 63','none',ink,3)]);
    add('squirrelNut','どんぐりをかじるりす',()=>[s('squirrel'),s('acorn',74,61,33)]);
    add('frogBoat','ふねにのったかえる',()=>[s('frog',55,34,54),s('boat',50,66,87)]);
    add('treeCat','木の上のねこ',()=>[s('tree'),p('M49 62L92 55','none','#8c562b',7),s('napCat',72,36,47)]);
    add('treeBirds','木の下にすずめ、えだにからす',()=>[s('tree'),s('sparrow',27,76,40),s('crow',69,32,39)]);
    add('treePets','木の上にとり、下にねこ',()=>[s('tree'),s('sparrow',58,16,34),s('cat',24,70,47)]);
    add('tiedDog','木にひもがからまった犬',()=>[s('tree',34,45,82),p('M28 55l14 4-17 5 41 8','none','#c85a38',4),s('dog',73,70,52)]);
    add('treeChild','木の下の人',()=>[s('tree'),s('child.relief',68,73,47)]);
    add('treePond','木の下の小さな池',()=>[s('tree',40,41,80),o(61,81,38,15,water),s('tadpole',60,78,32)]);
    add('tadpole','おたまじゃくし',()=>[p('M42 55Q52 32 72 53T96 29Q93 77 68 63T42 67Z',ink),c(26,58,22,ink),c(19,52,4,cream)]);
    const insect=[c(22,50,16,'#73442f',ink),o(50,50,12,17,'#ab6731',ink),o(79,50,18,22,'#7f4c30',ink),c(16,46,3,'white')];
    add('insectBody','頭、むね、はら',()=>insect);
    add('insect','六本のあし',()=>[p('M47 40L32 16H21M50 39V8M54 40L68 16H82M46 60L31 86H19M50 60V94M55 60L68 86H82','none',ink,4),...insect]);
    add('beetleTree','木のカブトムシ',()=>[s('tree'),s('beetle',48,64,43)]);
    add('trail','アリとにおいのみち',()=>[p('M7 75Q28 23 90 60','none',tan,6),s('ant',21,64,39),s('ant',61,52,39),s('crumb',89,53,20)]);
    add('swimPenguin','泳ぐペンギン',()=>[s('penguin',50,56,79,false,68)]);
  }
""";
}
