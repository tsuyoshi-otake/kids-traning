namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string AdaptiveScienceScript = """
  scienceSkillCheck(skill,conditions,calculate){
    const key=skill.replace(/-(forward|inverse|compare|apply|identify)$/,'');
    switch(key){
      case 'air-compression':
        return ['空気の体積','ふたをしたつつで空気をおすと、小さくなるのは？','空気の体積','空気の重さ','空気は外に出ないね。おして小さくなるのは、空気がしめる場所の大きさだよ。'];
      case 'thermal-expansion':
        return ['温度と大きさ','金属のぼうを温める前と後で、同じにするのは？','使うぼう','ぼうの温度','温度を変えて、同じぼうの長さをくらべると、温めたときの変化が分かるよ。'];
      case 'motor-comparison':
      case 'motor-current':
        return calculate?['1秒あたり','4秒で20回。1秒あたりの回数は？','5回','80回','4秒分を4つに等しく分けよう。20÷4が1秒分だよ。']:
          ['回る速さ','同じ回数だけ回るなら速いのは？','3秒かかるほう','6秒かかるほう','回る数が同じなら、かかる時間が短いほうが速いよ。'];
      case 'motor-direction':
        return ['電流の向き','同じ回路で電池の向きだけを変えた。逆になるのは？','電流の向き','電池の数','電池の＋と−の位置が入れかわると、電流が流れる向きも反対になるよ。'];
      case 'seasonal-observation':
      case 'seasonal-records':
        return ['季節をくらべる','春と秋の虫の数を調べる。そろえるのは？','さがす場所','見つける数','さがす場所や時間を同じにして、季節で数がどう変わるかを調べるよ。'];
      case 'joint-movement':
      case 'muscle-movement':
        return ['うでの動き','骨を引くものと、曲がる場所。筋肉がすることは？','骨を引く','骨どうしをつなぐ','筋肉がちぢんで骨を引くと、骨と骨のつなぎ目の関節で動くよ。'];
      case 'evaporation':
      case 'evaporation-comparison':
      case 'water-state':
      case 'condensation':
        return ['水と水蒸気','水蒸気はそのままで目に見える？','見えない','白く見える','白く見えるのは小さな水のつぶ。水蒸気は冷やされると水にもどるよ。'];
      case 'sky-position':
        return ['空の目じるし','同じ夜に星の位置をくらべる。絵に入れるのは？','同じ建物','動く雲','同じ場所で同じ建物を目じるしにすると、星がどちらに動いたか分かるよ。'];
      case 'solution-mass':
      case 'mass-conservation':
        return conditions?['全体の重さ','食塩水の重さには食塩の分も入る？','入る','水だけ','とけて見えなくなっても、食塩は水の中に残っているよ。']:
          ['重さの合計','水40gに食塩2gをとかした。こぼさなければ？','42g','38g','水と食塩の重さを合わせるよ。40＋2＝42gだね。'];
      case 'pendulum-time':
        return calculate?['1往復の時間','5往復に8秒。1往復の平均を求める式は？','8÷5','5÷8','5往復分の時間を5で割ると1往復分。秒を回数で割ろう。']:
          ['1往復','左のはしから右のはしまで行った。ここまでで？','半分','1往復','左から右へ行き、左にもどるまでが1往復だよ。'];
      case 'pendulum-conditions':
        return ['変える条件','おもりの重さで時間が変わるか調べる。糸の長さは？','そろえる','変える','長さも変えると、重さだけのはたらきが分かりにくくなるよ。'];
      case 'electromagnet-strength':
      case 'electromagnet-comparison':
        return ['電磁石の強さ','同じクリップを多く持ち上げたのは？','強い電磁石','弱い電磁石','同じ重さのクリップで、鉄を引きつける力をくらべるよ。'];
      case 'plant-growth-records':
      case 'plant-growth-conditions':
      case 'germination-conditions':
      case 'germination-rate':
        return ['条件をそろえる','水の量のちがいを調べたい。温度も変える？','変えない','変える','水と温度の両方が変わると、どちらが関係したのか分からないね。'];
      case 'pollination':
      case 'fruit-formation':
        return ['花のつくり','花粉ができるのは？','おしべ','めしべ','おしべの花粉がめしべの先につくのが受粉だよ。'];
      case 'river-transport':
      case 'river-deposition':
      case 'river-erosion':
      case 'river-stones':
        return ['流れる水','砂が水といっしょに下流へ動いた。これは？','運ぶはたらき','積もらせるはたらき','動いているときは運搬。流れがゆるやかになって積もると堆積だよ。'];
      case 'weather-records':
      case 'cloud-movement':
      case 'weather-movement':
        return ['雲の動き','同じ山の西にあった雲が山の上に来た。どちらへ進んだ？','東へ','西へ','山を目じるしに、前の位置から今の位置へたどると、西から東だね。'];
      case 'combustion-oxygen':
      case 'combustion-gases':
        return ['燃える前と後','酸素が21％から18％になった。残っている？','残っている','全部なくなった','割合が小さくなることと、0になることは分けて考えよう。'];
      case 'litmus-color':
      case 'litmus-evidence':
        return ['色の変化','リトマス紙が赤い。これだけで青から赤に変わったといえる？','いえない','いえる','初めから赤い紙もあるよ。変化を知るには、使う前の色も必要だね。'];
      case 'lever-effect':
      case 'lever-balance':
        return calculate?['てこの計算','同じおもり2個を支点から4目もりに置いた。かたむけるはたらきの比べ方は？','2×4','2＋4','おもりの数と支点からの距離をかけて、反対とくらべよう。']:
          ['支点からの距離','同じおもりを一つ置く。かたむけるはたらきが大きいのは？','支点から遠いほう','支点に近いほう','重さが同じなら、支点からの距離が2倍で、かたむけるはたらきも2倍になるよ。'];
      case 'energy-conversion':
      case 'electricity-use':
      case 'electricity-storage':
        return ['電気の利用','電気でモーターを回す。電気を何に変えた？','運動','光','回るのは運動だね。道具が何をしているかに注目しよう。'];
      case 'food-chain':
      case 'ecosystem-roles':
        return ['食べ物のつながり','草を食べる虫を鳥が食べる。草と鳥の間に入るのは？','虫','木の実','食べられるものから食べるものへ、草、虫、鳥とたどろう。'];
      case 'photosynthesis-starch':
      case 'photosynthesis-gases':
      case 'photosynthesis':
        return ['光と養分','葉に日光が当たる部分と当たらない部分を作る。調べたい条件は？','光','水の量','変えたのは葉に光が当たるかどうか。同じ葉ならほかの条件をそろえやすいよ。'];
      case 'moon-light':
      case 'moon-phases':
        return ['月を照らす光','暗い部屋で白い球に右から光を当てる。明るいのは？','球の右側','球の左側','光が来るほうを向いた面が明るくなるよ。見る位置で、明るい部分の見え方が変わるね。'];
      case 'fossil-evidence':
      case 'ash-layers':
      case 'sediment-layers':
      case 'strata-order':
      case 'strata-evidence':
        return ['地層の記録','海の貝の化石が表すのは？','昔の様子','今日の天気','その地層ができたころにどんな生物がいたかを考える手がかりだよ。'];
      case 'density-calculation':
      case 'density-comparison':
        return ['密度の基準','同じ物質が同じ温度で2倍の体積に。質量も2倍なら密度は？','同じ','2倍','密度は質量÷体積。分子と分母に同じ数をかけても値は変わらないよ。'];
      case 'ohm-law':
      case 'ohm-comparison':
        return ['電圧と電流','同じ抵抗で電圧が2倍になると、流れる電流は？','2倍','半分','電流は電圧を抵抗で割った値。抵抗が一定なら電圧に比例するよ。'];
      case 'ion-charge':
      case 'charged-particles':
        return ['電気の符号','原子が電子を一つ失うと電気は？','＋','−','電子が持つ負の電気が一つ減り、正の電気が一つ分多くなる。'];
      case 'motion-speed':
      case 'speed-distance-time':
        return ['単位時間','12mを3秒で進んだ。平均の速さをm/sで表すには？','12÷3','3÷12','1秒に進む道のりに直すので、道のりを時間で割る。'];
      case 'molar-concentration':
        return ['体積の単位','250mLをLに直すと？','0.25L','2.5L','1L＝1000mL。mol/Lで計算する前に、体積の単位を合わせる。'];
      case 'population-balance':
        return ['個体数の変化','ある地域で出生は8、死亡は5、移動はない。増加数は？','3','13','個体数に加わる数から、減る数を引く。移動があれば移入は加え、移出は引く。'];
      case 'seismic-delay':
        return ['波の到着時刻','同じ地点でP波が12秒、S波が19秒で届く。到着の時間差は？','7秒','31秒','同じ起点からの所要時間を比べる。遅い波の到着から早い波の到着を引く。'];
      case 'surface-albedo':
        return ['反射の割合','入射量80に対して20が反射。反射した割合の式は？','20÷80','80÷20','入射した量を全体とし、そのうち反射した量を分子に置く。'];
    }
    return null;
  }
""";
}
