namespace KidsTraining.App.Application.Learning.Markup;

internal static partial class LearningMarkupPatcher
{
    private const string HistorySceneScript = """
  historySceneDiagram(prompt,worked){
    const {questions,panels}=this.historyCatalog();
    const plan=questions.get(prompt);
    if(!plan)return null;
    const keys=worked?plan.review:plan.quiz;
    if(!keys.length)return null;

    const art=this.sceneShapes(),{h,rect,text,path}=art;
    const count=keys.length,gap=6;
    const width=count===1?204:(354-gap*(count-1))/count;
    const height=[0,126,119,107,83][count];
    const heading=count===4?26:31,footer=count===4?24:27;
    const block=heading+height+footer*(worked?2:1)+4;
    const parts=[],names=[];
    const chronological=plan.chronological&&count>1;
    for(const [i,key] of keys.entries()){
      const [title,caption,detail,setting,dress,object,description]=panels[key];
      const selected=worked&&plan.focus===key;
      const x=count===1?(360-width)/2:3+i*(width+gap),cx=x+width/2;
      const stroke=selected?'#08705f':'#91aeba',ink=selected?'#065345':'#21435c';
      const size=(s,max)=>Math.min(max,(width-10)/[...s].length);
      const top=3+heading,bottom=top+height;
      // The buildings can extend into the landscape on wide panels. The
      // figure and its equipment fit within the central 120 x 116 square.
      const scene=h('svg',{x,y:top,width,height,viewBox:'0 0 120 116',overflow:'hidden',
          'data-history-scene':key,'aria-hidden':true},
        this.historyLandscape(art,setting),this.historyObjects(art,object),this.historyDress(art,dress));
      parts.push(rect(x,3,width,block,selected?'#d6f6e8':'#f5faff','none',0,7),scene,
        rect(x,3,width,block,'none',stroke,selected?3:1.5,7),
        text(cx,3+heading-7,title,ink,size(title,count===4?18:21)),
        text(cx,bottom+footer-6,caption,ink,size(caption,count===4?17:19)));
      if(worked)parts.push(text(cx,bottom+2*footer-6,detail,'#06695d',size(detail,count===4?16:18)));
      if(selected)parts.push(path('M'+(x+9)+' 16l4 4 7 -9','none','#08705f',3.2));
      if(i&&chronological){
        const mid=x-gap/2;
        parts.push(path('M'+(mid-6)+' 16h12m-5 -5 5 5 -5 5','none','#fff',6),
          path('M'+(mid-6)+' 16h12m-5 -5 5 5 -5 5','none','#bf5421',2.7));
      }
      names.push((selected?'答えの場面、':'')+title+'、'+caption+'。'+description);
    }
    return h('svg',{viewBox:'0 0 360 '+(block+6),role:'img',focusable:'false',
      'data-diagram':'history-scene','data-panels':count,'aria-label':'くらしの例。'+names.join(chronological?' → ':'。'),
      strokeLinejoin:'round',strokeLinecap:'round'},...parts);
  }
""";
}
