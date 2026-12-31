import csv,json
D={int(x['#']):x for x in csv.DictReader(open('Action.csv'))}
base=json.load(open('tools/RaidRecast.registry.json'))
jobs=dict(zip('paladin monk warrior dragoon bard whitemage blackmage arcanist summoner scholar rogue ninja machinist darkknight astrologian samurai redmage bluemage gunbreaker dancer reaper sage viper pictomancer'.split(),range(19,43)))
roles={'tank':[19,21,32,37],'melee':[20,22,30,34,39,41],'magical ranged':[25,27,35,42]}
out=[]
def add(k,g,owner,priority,rules):
 for a,l,h,s in rules:
  x=D[a]
  assert x['IsPvP']=='False' and int(x['Icon']) and (int(x['Recast100ms'])==10*s or l==88)
  icon={15998:16004,34685:34686}.get(a,a)
  out.append(dict(Key=k,Group=g,Jobs=owner,Priority=priority,Order=len(out),Id=a,Label=D[icon]['Name'],Icon=int(D[icon]['Icon']),Min=l,Max=h,Seconds=s))
for a in base['actions']:
 o=a['owner']
 add(a['canonicalId'],int(a['segment']=='mitigation'),roles[o] if o in roles else [jobs[o]],a['priority'],[(r['startId'],r['minLevel'],r['maxLevel'],r['seconds']) for r in a['rules']])
for g,ids in [(1,[7385,2887,25857,34685]),(2,[3569,3571,7433,16536,25862,16537,16538,188,3583,3585,3586,3587,16543,16545,25868,37014,3613,7439,16553,16557,16559,25874,24288,24298,24299,24300,24301,24310,24311,24318,37035,65,16015,16014])]:
 for p,i in enumerate(ids):
  x=D[i];l={34685:88}.get(i,int(x['ClassJobLevel']));r=[(i,l,100,int(x['Recast100ms'])//10)]
  if i in [3585,24300]:r=[(i,l,87,120),(i,88,100,90)]
  if i==24288:r=[(i,l,59,60),(24302,60,100,60)]
  add(i,g,[20 if i==65 else int(x['ClassJob'])],7+p,r)
for g in range(3):
 print(g,len(set(x['Key'] for x in out if x['Group']==g)))
for level in range(1,101):
 active=[r for r in out if r['Min']<=level<=r['Max']]
 assert len(active)==len(set(x['Id'] for x in active))==len(set(x['Key'] for x in active))
json.dump(out,open('RaidRecast/Actions.json','w'),indent=1)
