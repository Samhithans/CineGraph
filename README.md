# CineGraph

CineGraph is a cinematic graph explorer with a .NET Web API backed by Neo4j and a React/Vite visual interface.

## Repository layout

```text
CineGraph/
  CineGraph.API/   .NET 10 Web API, Neo4j repositories, TMDB sync, Dockerfile
  CineGraph.UI/    React, TypeScript, Vite, Tailwind, force graph UI
  CineGraph.slnx   Root solution
```

## Run the API

```powershell
cd CineGraph.API
dotnet run
```

The API uses the launch profiles in `CineGraph.API/Properties/launchSettings.json`.

## Run the UI

```powershell
cd CineGraph.UI
npm install
npm run dev
```

The Vite development proxy forwards `/api` requests to `http://localhost:5251` by default. Set `VITE_API_URL` when the API is hosted elsewhere.

## Build

```powershell
dotnet build CineGraph.slnx
cd CineGraph.UI
npm run build
```
