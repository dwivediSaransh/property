# Technical architecture and entities

- `GeoUnit(Id,Type,DistrictCode,TalukaCode,VillageCode,LocalityId,Alias,PolygonSource,Accuracy,ValidFrom,ValidTo)`.
- `CadastralParcel(Id,GeoUnitId,SurveyGatCTS,Subpart,Area,AreaBasis,Classification,LandUseEvidenceId,PolygonGeometry,BoundaryAccuracy)`.
- `Society(Id,GeoUnitId,CanonicalName,Address,ReviewStatus)`; `SocietyAlias(Alias,Source,Reviewer)`; `Tower(Id,SocietyId,Name)`; `UnitConfiguration(Id,SocietyId,TowerId,BHK,AreaBasis,SourceEvidence,Confidence)`.
- `RegisteredInstrument(Id,DocRef,SRO,RegistrationDate,ExecutionDate,DeedType,Consideration,SourceRightsId,Version,RecordedAt)` + `DeedAssetMatch(Id,InstrumentId,ParcelId?,SocietyId?,TowerId?,BHK?,AreaSqm?,Basis,Confidence,ReviewStatus)`.
- `MarketMetricSnapshot(GeoId,EntityId?,Class,BHK?,Basis,Period,Metric,NullableValue,SampleSize,CoverageState,SourceAsOf,RightsVersion,CalculatedAt)`.
- `SellerIntent(Id,ActorId,AuthorizedAgent,GeoUnitId,ParcelId?,Status,OptInAt,ExpiresAt,ConsentVersion,Visibility)` and `BuyerWantedRequest(Id,ActorId,Region,Radius,Class,Budget,Area,ConsentAt)`.
- SQL Server spatial geography indexed for bounding box queries, ensure SRID 4326 and conversion. H3 helper via approved compatible package or own polygon grids; enforce suppression BEFORE client response.

## GraphQL operations (proposal, adapt to actual schema)
- `geoSearch(q,scope,type): GeoCandidate[]`
- `societyDirectory(geoId,q): SocietyCandidate[]`
- `societyPriceInsight(societyId,towerId?,bhk?,areaBasis,period): TypedMarketInsight`
- `parcelInsight(parcelRef,geoId,period): TypedParcelInsight`
- `marketMapCells(bounds,period,layer,propertyClass,bhk?,basis?): TypedMapCells`
- `createSellerIntent(input): SellerIntentResult`
- `createBuyerWanted(input): BuyerWantedResult`
- `requestIntroduction(intentId): RequestResult`
- `acceptIntroduction(requestId): ContactSessionResult`
Every resolver validates actor permissions AND source right/version; free clients cannot query premium cell payloads by direct GraphQL requests.
