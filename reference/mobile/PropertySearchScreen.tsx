// V5.4 reference only: adapt to existing React Native repo and codegen setup.
// Demonstrates UI value -> GraphQL variables -> server data -> FlatList.
import React, {useEffect, useMemo, useState} from 'react';
import {ActivityIndicator, Button, FlatList, Text, TextInput, View} from 'react-native';
import {graphqlRequest} from './graphqlClient';

const SEARCH = `query PropertySearch($filters:ListingFiltersInput!,$first:Int!,$after:String){searchListings(filters:$filters,first:$first,after:$after){nodes{id slug title locationLabel askingPrice{amount currency} area{value unit basis} researchStatus}pageInfo{hasNextPage endCursor}totalCount}}`;
type Card = {id:string; slug:string; title:string; locationLabel:string; askingPrice:{amount:number;currency:string}; area:{value:number;unit:string;basis:string}; researchStatus:string};
export function PropertySearchScreen() {
 const [query,setQuery]=useState(''); const [items,setItems]=useState<Card[]>([]);
 const [loading,setLoading]=useState(false); const [error,setError]=useState('');
 useEffect(()=>{
  const abort=new AbortController(); const timer=setTimeout(async()=>{
   setLoading(true); setError('');
   try {
    const data=await graphqlRequest<{searchListings:{nodes:Card[]}}>(SEARCH,{filters:{query:query.trim() || null},first:20,after:null},abort.signal);
    if (!abort.signal.aborted) setItems(data.searchListings.nodes);
   } catch(err){ if (!abort.signal.aborted) setError(err instanceof Error?err.message:'Search unavailable'); }
   finally {if (!abort.signal.aborted) setLoading(false);}
  },350);
  return ()=>{clearTimeout(timer); abort.abort();};
 },[query]);
 return <View style={{flex:1,backgroundColor:'#FAF8F3',padding:16}}>
   <Text accessibilityRole="header" style={{color:'#17312D',fontSize:24,fontWeight:'600'}}>Find properties</Text>
   <TextInput accessibilityLabel="Search locality, society or survey" value={query} onChangeText={setQuery} placeholder="Locality or society" style={{minHeight:48,borderWidth:1,borderColor:'#17614F',padding:12,color:'#17312D'}} />
   {loading && <ActivityIndicator accessibilityLabel="Loading properties" color="#17614F"/>}
   {!!error && <Text accessibilityRole="alert">{error}</Text>}
   {!loading && !error && items.length===0 && <Text>No matching properties in this search. Try broader filters.</Text>}
   <FlatList data={items} keyExtractor={item=>item.id} renderItem={({item})=><View style={{paddingVertical:12}}><Text style={{color:'#17312D'}}>{item.title} — {item.locationLabel}</Text><Text>Asking: {item.askingPrice.currency} {item.askingPrice.amount} (not registered price)</Text><Text>Research: {item.researchStatus==='NOT_ASSESSED'?'Not independently assessed':item.researchStatus}</Text></View>}/>
  </View>;
}
