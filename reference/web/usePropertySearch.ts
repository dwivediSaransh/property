// Reference only: adapt to existing generated client and data-fetching conventions.
import {useEffect,useState} from 'react';
type Listing = {id:string;title:string;researchStatus:string};
export function usePropertySearch(query:string, fetcher:(variables:object,signal:AbortSignal)=>Promise<{searchListings:{nodes:Listing[]}}>) {
 const [data,setData]=useState<Listing[]>([]); const [loading,setLoading]=useState(false); const [error,setError]=useState<string|null>(null);
 useEffect(()=>{ const c=new AbortController(); const t=setTimeout(()=>{setLoading(true);setError(null);fetcher({filters:{query:query||null},first:20},c.signal).then(x=>setData(x.searchListings.nodes)).catch(e=>{if(!c.signal.aborted)setError(e?.message||'Unavailable')}).finally(()=>{if(!c.signal.aborted)setLoading(false)});},350);return()=>{clearTimeout(t);c.abort();};},[query,fetcher]);
 return {data,loading,error};
}
