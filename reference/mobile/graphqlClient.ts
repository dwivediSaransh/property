// Reference only: adapt credential storage, auth refresh and base URL to existing repo.
// API_BASE_URL is build-time configured, NOT a secret. Never ship portal credentials.
const API_BASE_URL = 'https://YOUR-APP-API.example/graphql'; // PLACEHOLDER; do not deploy as-is
export async function graphqlRequest<T>(query:string,variables:Record<string,unknown>,signal?:AbortSignal):Promise<T>{
 const res=await fetch(API_BASE_URL,{method:'POST',headers:{'Content-Type':'application/json'},body:JSON.stringify({query,variables}),signal});
 if(!res.ok)throw new Error(`Network error ${res.status}`);
 const payload=await res.json() as {data?:T;errors?:{message:string;extensions?:{code?:string}}[]};
 if(payload.errors?.length)throw new Error(payload.errors[0].extensions?.code || payload.errors[0].message);
 if(!payload.data)throw new Error('DATA_UNAVAILABLE');
 return payload.data;
}
