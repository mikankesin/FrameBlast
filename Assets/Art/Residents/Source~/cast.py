HEAD=3.29  # 帽子なしの背の高さ（元のモデルの大きさ）
def brown_boots(k='Skin',pants='trouser'): return [(k,.33,'boot'),(k,.95,pants)]
def cape(col,trim,z0=2.06,z1=1.36,rx=.60,ry=.42):
    rings('Cape',[(0,.01,z0,.20,.19),(0,.01,z0-.16,.40,.30),(0,.02,(z0+z1)/2-.05,rx*.93,ry*.92),(0,.03,z1,rx,ry)],col,'Torso',12,th=.03)
    rings('CapeHem',[(0,.03,z1+.05,rx+.005,ry+.005),(0,.03,z1-.01,rx+.012,ry+.012)],trim,'Torso',12,th=.035)
    rings('Collar',[(0,-.0,z0-.06,.25,.24),(0,0,z0+.05,.27,.26)],col,'Torso',12,th=.05)
def apron(col,z0=1.62,z1=.62,w=.27,y=-.30):
    vs=[(-w*.72,y,z0),(w*.72,y,z0),(-w*1.15,y-.01,1.12),(w*1.15,y-.01,1.12),(-w*1.3,y-.06,z1),(w*1.3,y-.06,z1)]; vs+=[(a,b+.03,c) for a,b,c in vs]
    add('Apron',vs,[(0,1,3,2),(2,3,5,4),(6,7,9,8),(8,9,11,10),(0,1,7,6),(4,5,11,10),(0,2,8,6),(2,4,10,8),(1,3,9,7),(3,5,11,9)],col,'Hips'); rings('ApronBelt',[(0,.02,1.18,.36,.32),(0,.02,1.09,.365,.325)],'strap','Hips',12,th=.03)
def pouch(x,z=1.0,y=-.12,col='leather'):
    box('Pouch',(x,y,z),(.12,.2,.2),col,'Hips'); box('PouchFlap',(x*1.03,y,z+.06),(.13,.21,.09),'strap','Hips')
def strapband(col='strap'):
    n=16; vs=[];fs=[]
    for i in range(n):
        t=i/n*math.tau; ax=V((.80,0,.60)).normalized(); p=V((0,.02,1.52))+ax*math.cos(t)*.50+V((0,1,0))*math.sin(t)*.36
        for w,r in ((-.04,0),(.04,0)): vs.append(p+V((.6*w,0,-.8*w)))
    fs=[(2*i,2*i+1,(2*i+3)%(2*n),(2*i+2)%(2*n)) for i in range(n)]; add('Strap',vs,fs,col,'Torso')
def keeper():
    take('Doctor_Male_Young',{'Skin':'skin','Main':'moss','Black':'cream','Brown':'trouser'},[('Skin',.33,'boot')]); take('Doctor_Male_Old',{'Hair':'black'}); face('black',4); cape('moss','sand'); rings('Belt',[(0,0,1.16,.345,.285),(0,0,1.08,.35,.29)],'strap','Hips',12,th=.03); pouch(.36); box('Buckle',(0,-.30,1.12),(.11,.04,.09),'gold','Hips'); box('Clasp',(0,-.27,1.93),(.09,.05,.09),'gold','Torso',.785)
    rod('Roll',(-.42,.40,1.78),(.42,.40,1.90),.10,'linen','Torso',10)
def vshop():
    take('Cowboy_Male',{'Skin':'skin','Jacket':'cream','Top':'olive','Pants':'brown'},[('Skin',.33,'boot')]); take('Suit_Male',{'Hair':'blond'}); face('chestnut',5); apron('linen',1.16,.55); pouch(-.39)
def vcraft():
    take('Worker_Male',{'Skin':'skin','Shirt':'cream','Vest':'leather','Pants':'trouser'},brown_boots()); take('Casual3_Male',{'Hair':'dark'}); take('VikingHelmet',{'Hair':'dark'}); face('dark',0); apron('leather',1.2,.5,.29); pouch(.37); box('Hammer',(-.37,-.1,.98),(.07,.07,.34),'linen','Hips'); box('HammerHead',(-.37,-.1,1.17),(.10,.24,.11),'metal','Hips')
def braid(s):
    P=[(s*.47,.06,2.42),(s*.53,.03,2.24),(s*.55,.0,2.06),(s*.55,-.03,1.89)]
    for i,p in enumerate(P):
        r=.105-.012*i; rings('Braid',[(p[0],p[1],p[2]+r*.95,r*.45,r*.45),(p[0],p[1],p[2]+r*.3,r,r),(p[0],p[1],p[2]-r*.4,r*.95,r*.95),(p[0],p[1],p[2]-r,r*.4,r*.4)],'chestnut','Head',7)
    rings('Ribbon',[(s*.55,-.04,1.80,.05,.05),(s*.55,-.04,1.75,.06,.06)],'red','Head',7); rings('Tail',[(s*.55,-.04,1.75,.04,.04),(s*.55,-.05,1.66,.075,.075),(s*.55,-.05,1.58,.02,.02)],'chestnut','Head',7)
def mouth():
    n=8; vs=[V((math.cos(math.pi+i/(n-1)*math.pi)*.085,-.535,2.37+math.sin(math.pi+i/(n-1)*math.pi)*.075)) for i in range(n)]; add('Mouth',vs+[v+V((0,.05,0)) for v in vs],[tuple(range(n)),tuple(range(n,2*n))]+[(i,(i+1)%n,n+(i+1)%n,n+i) for i in range(n)],'red','Head')
def girl():
    take('OldClassy_Male',{'Skin':'skin','Shirt':'cream','Pants':'white'},[('Skin',.33,'boot')]); take('Casual2_Female',{'Hair':'chestnut'}); face('chestnut',12,.03); [braid(s) for s in(-1,1)]
    rings('Skirt',[(0,.02,1.30,.36,.31),(0,.02,1.1,.40,.36),(0,0,.52,.60,.55)],'green','Hips',12,th=.03); rings('Hem',[(0,0,.58,.57,.52),(0,0,.44,.615,.565)],'cream','Hips',12,th=.03)
    vs=[(-.17,-.27,1.68),(.17,-.27,1.68),(-.22,-.33,1.24),(.22,-.33,1.24)]; vs+=[(x,y+.05,z) for x,y,z in vs]; add('Bib',vs,[(0,1,3,2),(4,5,7,6),(0,1,5,4),(0,2,6,4),(1,3,7,5)],'green','Torso')
    for s in(-1,1): vs=[(s*.12,-.275,1.62),(s*.19,-.275,1.62),(s*.17,-.12,1.94),(s*.25,-.12,1.94),(s*.17,.18,1.94),(s*.25,.18,1.94),(s*.12,.33,1.28),(s*.19,.33,1.28)]; add('Sus',vs,[(0,1,3,2),(2,3,5,4),(4,5,7,6)],'green','Torso')
def grandpa():
    take('OldClassy_Male',{'Skin':'skin','Pants':'trouser','Shirt':'linen','Belt':'strap','Hair':'grey'},[('Skin',.33,'boot')]); take('Wizard',{'Hair':'white'}); face('white',14,.02)
    rings('Vest',[(0,.02,1.84,.28,.235),(0,.02,1.62,.345,.29),(0,.02,1.2,.40,.345),(0,.02,.98,.43,.38)],'steel','Torso',12,th=.03)
def tshop():
    take('OldClassy_Male',{'Skin':'skin','Pants':'charcoal','Shirt':'white','Belt':'strap'},[('Skin',.33,'boot')]); take('Casual_Male',{'Hair':'chestnut'}); face('chestnut',5); take('Cowboy_Male',{'Scarf':'navy'})
    rings('Vest',[(0,.02,1.84,.28,.235),(0,.02,1.62,.345,.29),(0,.02,1.2,.40,.345),(0,.02,1.0,.42,.37)],'blue','Torso',12,th=.03); [box('Btn',(0,-.285-.02*i,1.60-.17*i),(.045,.05,.045),'gold','Torso') for i in range(3)]; strapband(); pouch(.40,.95,-.02)
def tcraft():
    take('Worker_Male',{'Skin':'skin','Shirt':'cream','Vest':'rust','Pants':'navy'},[('Skin',.33,'boot'),('Skin',.95,'navy')]); take('Ninja_Male_Hair',{'Hair':'black'}); face('black',2); apron('rust',1.2,.55,.28); pouch(-.37); pouch(.37)
    for s in(-1,1): rod('GogR',(s*.17,-.50,2.98),(s*.18,-.62,3.0),.135,'gold','Head',10); rod('GogG',(s*.18,-.615,3.0),(s*.18,-.635,3.0),.10,'sky','Head',10)
    rings('GogBand',[(0,.0,2.95,.56,.54),(0,.0,3.03,.55,.53)],'strap','Head',14,th=.02)
def woman():
    take('OldClassy_Male',{'Skin':'skin','Shirt':'white','Pants':'white'},[('Skin',.33,'dark')]); take('Suit_Female',{'Hair':'chestnut'}); face('chestnut',10,.02)
    rings('Skirt',[(0,.02,1.30,.36,.31),(0,.02,1.1,.40,.36),(0,0,.24,.60,.55)],'blue','Hips',12,th=.03); rings('Hem',[(0,0,.30,.59,.54),(0,0,.16,.63,.58)],'navy','Hips',12,th=.03); rings('Belt',[(0,.02,1.31,.375,.325),(0,.02,1.21,.395,.345)],'strap','Hips',12,th=.03)
def clock():
    take('Suit_Male',CL,[('Skin',.33,'black')]); take('Doctor_Male_Old',{'Hair':'dark'}); face('dark',1)
    rings('Coat',[(0,0,1.2,.35,.29),(0,.01,1.0,.39,.33),(0,.02,.55,.46,.41)],'navy','Hips',12,th=.03); rings('CoatHem',[(0,.02,.60,.455,.405),(0,.02,.54,.468,.418)],'gold','Hips',12,th=.03); rings('Belt',[(0,0,1.22,.355,.295),(0,0,1.13,.37,.31)],'strap','Hips',12,th=.03); box('Buckle',(0,-.31,1.17),(.10,.05,.09),'gold','Hips')
    [box('Btn',(s*.12,-.27-.01*i,1.72-.18*i),(.05,.05,.05),'gold','Torso') for i in range(3) for s in(-1,1)]
    rings('CapBand',[(0,-.02,2.96,.56,.55),(0,-.02,3.10,.565,.555)],'black','Head',14); rings('CapGold',[(0,-.02,3.07,.575,.565),(0,-.02,3.11,.575,.565)],'gold','Head',14); rings('CapTop',[(0,-.02,3.10,.57,.56),(0,-.03,3.30,.68,.67),(0,-.01,3.38,.60,.58)],'navy','Head',14); box('Badge',(0,-.66,3.21),(.15,.06,.15),'gold','Head',.785)
    n=9; vs=[]
    for r,z,y in((.54,2.98,0),(.74,2.90,-.06)):
        for i in range(n): t=math.radians(205+i*130/(n-1)); vs.append(V((math.cos(t)*r*.95,-.02+math.sin(t)*r+y,z)))
    vs+=[v+V((0,0,-.03)) for v in vs]; fs=[(i,i+1,n+i+1,n+i) for i in range(n-1)]+[(2*n+i,2*n+i+1,3*n+i+1,3*n+i) for i in range(n-1)]+[(n+i,n+i+1,3*n+i+1,3*n+i) for i in range(n-1)]; add('Visor',vs,fs,'black','Head')
CL={'Skin':'skin','Black':'navy','Belt':'strap','Shirt':'white','Details':'black'}
# 姿勢を決めたあとで足すもの
def cane(a):
    h=a.data.bones['Fist.R'].tail_local; x,y=h.x-.02,h.y-.12; rod('Cane',(x,y,.0),(x,y,h.z+.12),.032,'leather','Fist.R',7); rod('CaneTop',(x,y-.13,h.z+.13),(x,y+.10,h.z+.13),.045,'leather','Fist.R',7)
def shawl(a): cape('linen','cream',2.06,1.30,.72,.50); basket(a)
def basket(a):
    h=(a.data.bones['Fist.R'].tail_local+a.data.bones['Fist.L'].tail_local)/2; x,y,z=0,h.y-.10,h.z-.10; rings('Basket',[(x,y,z-.42,.20,.15),(x,y,z-.16,.27,.20)],'sand','Hips',10); rings('Cloth',[(x,y,z-.17,.255,.19),(x,y,z-.09,.12,.09)],'white','Hips',10)
    P=[V((x+math.cos(t)*.24,y,z-.16+math.sin(t)*.24)) for t in [i/6*math.pi for i in range(7)]]; [rod('Handle',p,q,.022,'leather','Hips',6) for p,q in zip(P,P[1:])]
def hands_front(z=0):
    for s,k in(('L',1),('R',-1)): turn('UpperArm.'+s,'X',-30); turn('LowerArm.'+s,'X',-22); turn('LowerArm.'+s,'Z',-52*k)
def cane_arm(): turn('UpperArm.R','X',-28); turn('LowerArm.R','X',-30)
def hips():
    turn('UpperArm.R','Y',30); turn('LowerArm.R','Y',-75); turn('LowerArm.R','X',10)
CAST={'RuinKeeper':(1.72,1,False,keeper,None),'VillageShopkeeper':(1.62,1,True,vshop,None,hips),'VillageCrafter':(1.78,1.14,True,vcraft,None),'VillageGirl':(1.18,1,True,girl,None,hands_front),'VillageGrandpa':(1.52,1,True,grandpa,cane,cane_arm),
 'TownShopkeeper':(1.66,1,True,tshop,None),'TownCrafter':(1.62,1,True,tcraft,None,hips),'TownWoman':(1.60,1,True,woman,shawl,hands_front),'TownClockkeeper':(1.74,1,True,clock,None)}
