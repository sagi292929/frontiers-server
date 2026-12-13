# Frontiers Server

Frontiers Server is an ASP.NET Core REST API backed by MongoDB. It stores and serves map markers and polygon zones for the Frontiers-client project.

## Prerequisites

- MongoDB Compass must be installed and running. Compass is a graphical client;
  the MongoDB database server must also be running separately.
- No manual database or collection creation is needed.
- The .NET 11 SDK is required to build and run the server.

The server connects to MongoDB at `mongodb://localhost:27017` by default. On startup, 
it checks that MongoDB is available and creates the `FrontiersDb` database collections (`MarkersCollection` and `ZonesCollection`) 
if they do not already exist. Compass can be used to view the data; it is not the database server itself.

## Run the server

From the repository root:

```sh
cd Frontiers-server
dotnet run --launch-profile http
```

The HTTP launch profile listens at `http://localhost:5099`; the HTTPS profile also listens at `https://localhost:7063`. The server enables OpenAPI in the Development environment at `/openapi/v1.json`.

The MongoDB connection string can be changed with the `ConnectionStrings:MongoDb` configuration value (for example, the `ConnectionStrings__MongoDb` environment variable). For a deployed client origin, set `Cors:ClientOrigin` (or `Cors__ClientOrigin`) to its HTTP or HTTPS origin. Development also permits `http://localhost:8080` and `http://localhost:5173`.

## REST API

All responses and request bodies use JSON. The API validates required fields and returns `400 Bad Request` for invalid payloads. Save operations insert each supplied item; use unique IDs when saving new items. Delete requests use a JSON body and report only IDs that were actually deleted.

| Method | Route | Action |
| --- | --- | --- |
| `GET` | `/health` | Checks that the API is responding; returns `{ "status": "ok" }`. |
| `GET` | `/api/markers` | Returns all saved markers in a `markers` array. |
| `POST` | `/api/markers` | Saves one or more markers. |
| `DELETE` | `/api/markers` | Deletes markers by ID. |
| `GET` | `/api/zones` | Returns all saved polygon zones in a `zones` array. |
| `POST` | `/api/zones` | Saves one or more polygon zones. |
| `DELETE` | `/api/zones` | Deletes zones by ID. |

### Markers

A marker has an `id`, a `position` with latitude (`lat`) and longitude (`lng`), an optional `file_id` integer (defaults to `0`), and an optional `isStandard` boolean (defaults to `false`). For example:

```json
{
  "markers": [
	{
	  "id": "marker-1",
	  "position": { "lat": 32.37749, "lng": 34.94502 },
	  "file_id": 1,
	  "isStandard": true
	}
  ]
}
```

Send this shape to `POST /api/markers`. To delete, send `DELETE /api/markers` a body such as `{ "markerIds": ["marker-1"] }`. The response includes `success`, `deletedIds`, and `deletedCount`.

### Polygon zones

Zones represent polygons as an `id` and an array of coordinate objects in `positions`. Each position has numeric `lat` and `lng` values; at least one position is required. For example:

```json
{
  "zones": [
	{
	  "id": "zone-1",
	  "positions": [
		{ "lat": 32.39184, "lng": 35.20392 },
		{ "lat": 32.35241, "lng": 35.43203 },
		{ "lat": 32.09454, "lng": 35.32759 }
	  ]
	}
  ]
}
```

Send this shape to `POST /api/zones`. To delete, send `DELETE /api/zones` a body such as `{ "zoneIds": ["zone-1"] }`. The response includes `success`, `deletedIds`, and `deletedCount`.
