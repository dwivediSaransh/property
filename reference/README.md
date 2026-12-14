# Optional reference code (NOT integrated)

The 3 reference routes illustrate how a screen calls a GraphQL endpoint and receives typed values. Do **not** copy into production without validating the actual app structure, provider/service implementations, generated types, authenticated transport and tests. Backend snippets reference placeholder interfaces by design, not complete runnable C#.

Mobile example uses intentionally basic `fetch`; production should use the chosen typed client, auth/refresh in secure OS storage, correlation IDs and server-enforced policies. Never ship `YOUR-APP-API.example` as a real endpoint.
