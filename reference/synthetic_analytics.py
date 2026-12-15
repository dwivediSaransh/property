"""Synthetic-only reference metrics. Do NOT use to value a real property."""
from statistics import mean, median

def percentile(values, p):
    if not values: return None
    s=sorted(values)
    rank=(len(s)-1)*p
    lo=int(rank)
    hi=min(lo+1,len(s)-1)
    return s[lo]+(s[hi]-s[lo])*(rank-lo)

def metrics(records, min_n=10):
    # only eligible same-class / same-area-basis positive records
    valid=[float(r['consideration_inr'])/float(r['area'])
        for r in records if r.get('eligible') and r.get('area',0)>0]
    n=len(valid)
    return {'n':n,'state':'AVAILABLE' if n>=min_n else 'THIN',
      'mean':round(mean(valid),2) if n>=min_n else None,
      'median':round(median(valid),2) if n>=min_n else None,
      'p25':round(percentile(valid,.25),2) if n>=min_n else None,
      'p75':round(percentile(valid,.75),2) if n>=min_n else None}

def monthly_document_counts(events):
    seen=set();result={}
    for e in events:
        if not e.get('eligible'):continue
        key=(e['source'],e['sro'],e['year'],e['doc_no'])
        if key in seen:continue
        seen.add(key)
        m=e['registration_date'][:7]
        result[m]=result.get(m,0)+1
    return dict(sorted(result.items()))
