namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private static string BuildDrillEnglishWordsScript() => """
  drillEnglishWords(){
    return [
      // Stage 1
      ['cat','ねこ','🐱','My cat likes to sleep.'],
      ['dog','いぬ','🐶','My dog can run.'],
      ['pig','ぶた','🐷','The pig is pink.'],
      ['cow','うし','🐮','The cow eats grass.'],
      ['fox','きつね','🦊','The fox has a big tail.'],

      ['ant','あり','🐜','I see a tiny ant.'],
      ['bee','はち','🐝','A bee is on the flower.'],
      ['bat','こうもり','🦇','A bat flies at night.'],
      ['owl','ふくろう','🦉','The owl has big eyes.'],
      ['fish','さかな','🐟','The fish can swim.'],

      ['sun','たいよう','🌞','The sun is warm.'],
      ['moon','つき','🌙','I can see the moon.'],
      ['star','ほし','⭐','Look at that bright star.'],
      ['tree','き','🌳','This tree is tall.'],
      ['egg','たまご','🥚','I eat an egg for breakfast.'],

      ['car','くるま','🚗','This car is red.'],
      ['bus','バス','🚌','I take the bus to school.'],
      ['ear','みみ','👂','Touch your ear.'],
      ['leg','あし','🦵','Stand on one leg.'],
      ['key','かぎ','🔑','I found my key.'],

      ['cap','ぼうし','🧢','I wear my cap outside.'],
      ['box','はこ','📦','Open the box.'],
      ['cup','コップ','🥤','My cup is full.'],
      ['ball','ボール','⚽','Kick the ball.'],
      ['book','ほん','📕','I like this book.'],

      // Stage 2
      ['duck','かも','🦆','A duck swims in the pond.'],
      ['frog','かえる','🐸','The frog can jump.'],
      ['bear','くま','🐻','The bear is big.'],
      ['lion','ライオン','🦁','I can hear a lion.'],
      ['goat','やぎ','🐐','The goat eats leaves.'],

      ['horse','うま','🐴','I can ride a horse.'],
      ['tiger','とら','🐯','The tiger has black stripes.'],
      ['panda','パンダ','🐼','The panda eats bamboo.'],
      ['sheep','ひつじ','🐑','The sheep has soft wool.'],
      ['mouse','ねずみ','🐭','A mouse is under the bed.'],

      ['rice','ごはん','🍚','I like rice.'],
      ['bread','パン','🍞','This bread smells good.'],
      ['milk','ぎゅうにゅう','🥛','I drink milk every day.'],
      ['cake','ケーキ','🍰','May I have some cake?'],
      ['apple','りんご','🍎','This apple is sweet.'],

      ['pear','ようなし','🍐','I want a pear.'],
      ['peach','もも','🍑','The peach is soft.'],
      ['corn','とうもろこし','🌽','We grow corn.'],
      ['melon','メロン','🍈','Cut the melon in half.'],
      ['pizza','ピザ','🍕','We share a pizza.'],

      ['boat','ふね','⛵','The boat is on the lake.'],
      ['bike','じてんしゃ','🚲','I ride my bike to the park.'],
      ['train','でんしゃ','🚆','Here comes the train.'],
      ['plane','ひこうき','🛫','A plane is in the sky.'],
      ['truck','トラック','🚚','The truck is here.'],

      // Stage 3
      ['snake','へび','🐍','The snake is long.'],
      ['zebra','しまうま','🦓','A zebra has stripes.'],
      ['camel','らくだ','🐪','The camel walks on the sand.'],
      ['koala','コアラ','🐨','A koala sleeps in the tree.'],
      ['rabbit','うさぎ','🐰','The rabbit has long ears.'],

      ['snail','かたつむり','🐌','The snail moves slowly.'],
      ['crab','かに','🦀','A crab walks sideways.'],
      ['whale','くじら','🐳','I see a whale in the sea.'],
      ['shark','サメ','🦈','The shark has sharp teeth.'],
      ['turtle','かめ','🐢','A turtle has a shell.'],

      ['lemon','レモン','🍋','The lemon is sour.'],
      ['banana','バナナ','🍌','I peel a banana.'],
      ['orange','オレンジ','🍊','I eat an orange after lunch.'],
      ['grapes','ぶどう','🍇','These grapes are purple.'],
      ['tomato','トマト','🍅','We put a tomato in the salad.'],

      ['carrot','にんじん','🥕','The rabbit eats a carrot.'],
      ['potato','じゃがいも','🥔','This potato is hot.'],
      ['onion','たまねぎ','🧅','I put an onion in the soup.'],
      ['cheese','チーズ','🧀','I like cheese on my pizza.'],
      ['cookie','クッキー','🍪','Would you like a cookie?'],

      ['hand','て','✋','Raise your hand.'],
      ['clock','とけい','🕒','Look at the clock.'],
      ['chair','いす','🪑','Please sit on this chair.'],
      ['dress','ワンピース','👗','She wears a new dress.'],
      ['shoe','くつ','👟','Where is my other shoe?'],

      // Stage 4
      ['elephant','ぞう','🐘','The elephant has big ears.'],
      ['giraffe','きりん','🦒','A giraffe has a long neck.'],
      ['penguin','ペンギン','🐧','The penguin dives into the water.'],
      ['dolphin','イルカ','🐬','The dolphin jumps out of the sea.'],
      ['octopus','たこ','🐙','An octopus has eight arms.'],

      ['gorilla','ゴリラ','🦍','The gorilla is strong.'],
      ['kangaroo','カンガルー','🦘','A kangaroo can jump high.'],
      ['parrot','オウム','🦜','My parrot can talk.'],
      ['chicken','にわとり','🐔','The chicken eats corn.'],
      ['monkey','さる','🐵','The monkey climbs a tree.'],

      ['sandwich','サンドイッチ','🥪','I made a sandwich for lunch.'],
      ['pancakes','パンケーキ','🥞','We eat pancakes on Sundays.'],
      ['cherries','さくらんぼ','🍒','These cherries are sweet.'],
      ['popcorn','ポップコーン','🍿','We eat popcorn at the movies.'],
      ['broccoli','ブロッコリー','🥦','I like broccoli with cheese.'],

      ['guitar','ギター','🎸','I play the guitar.'],
      ['violin','バイオリン','🎻','She plays the violin.'],
      ['trumpet','トランペット','🎺','He plays the trumpet in a band.'],
      ['camera','カメラ','📷','I take pictures with my camera.'],
      ['basket','かご','🧺','Put the apples in the basket.'],

      ['rocket','ロケット','🚀','The rocket flies into space.'],
      ['balloon','ふうせん','🎈','The balloon floats in the air.'],
      ['diamond','ダイヤモンド','💎','The diamond shines in the light.'],
      ['umbrella','かさ','☔','Take your umbrella today.'],
      ['rainbow','にじ','🌈','We see a rainbow after the rain.']
    ];
  }
""";
}
