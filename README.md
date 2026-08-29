# CineGraph

CineGraph is a graph-backed movie discovery and social recommendation app. It combines a .NET 10 API, Neo4j graph data, and a React/Vite frontend to help users discover films, track watched and liked titles, connect with friends, and get personalized recommendations based on graph relationships.

## What is implemented

### Backend features
- Neo4j-backed movie catalog and user graph
- TMDB sync pipeline for importing popular movies and related people
- JWT-based authentication and user registration/login
- User profile and search APIs
- Favorites and watched tracking per user
- Friend management and friend-only favorite visibility
- Personalized user recommendations from graph signals
- Movie-to-movie recommendations based on shared cast/director/genre relationships

### Frontend features
- Discover page with movie grid and detail pages
- Login and registration flow
- Protected routes for authenticated views
- Recommendations page
- My Lists page for favorites and watched movies
- Friends page and friend favorites pages
- Auth session persistence in local storage

## Architecture

```text
CineGraph/
  CineGraph.API/      ASP.NET Core Web API
    Config/           JWT, TMDB, Neo4j config models
    Controllers/      Auth, Users, Movies, Recommendations, Sync
    Repositories/     Graph database access and TMDB sync logic
    Services/         Business logic for auth, sync, users, recommendations
    Models/           Domain, DTO, TMDB payload models
  CineGraph.UI/       React + TypeScript + Vite app
  CineGraph.slnx      Solution file
  IMPLEMENTATION_STATUS.md  Current implementation summary
```

## Stack

- .NET 10 / ASP.NET Core Web API
- Neo4j via the official .NET driver
- JWT authentication
- React + TypeScript
- Vite
- TMDB API integration

## Configuration

The API reads settings from `appsettings.json` and environment-specific overrides such as `appsettings.Development.json`.

Expected configuration values include:

```json
{
  "CognoDb": {
    "Uri": "bolt://localhost:7687",
    "Username": "neo4j",
    "Password": "your-password"
  },
  "Tmdb": {
    "ApiKey": "your-tmdb-key",
    "BaseUrl": "https://api.themoviedb.org/3",
    "ImageBaseUrl": "https://image.tmdb.org/t/p/original"
  },
  "Jwt": {
    "Issuer": "CineGraph",
    "Audience": "CineGraphUsers",
    "SigningKey": "super-secret-cinegraph-signing-key",
    "ExpiryMinutes": 60
  },
  "Cors": {
    "AllowedOrigins": [
      "http://localhost:5173"
    ]
  }
}
```

> The signing key must be set or JWT generation will fail.

## Run the API

```powershell
cd CineGraph.API
dotnet restore
dotnet run
```

The API uses launch profiles from `CineGraph.API/Properties/launchSettings.json`.

## Run the UI

```powershell
cd CineGraph.UI
npm install
npm run dev
```

The frontend expects the API to be available at the configured origin. By default the project includes Vite proxying or a configured API base URL via `VITE_API_URL`.

## Build and verify

```powershell
dotnet build CineGraph.slnx
cd CineGraph.UI
npm run build
```

## Primary API endpoints

### Auth
- `POST /api/auth/register`
- `POST /api/auth/login`

### Movies
- `GET /api/movies`
- `GET /api/movies/{id}`
- `GET /api/movies/{id}/recommendations`

### User and social
- `GET /api/users/me`
- `GET /api/users?search={term}`
- `GET /api/users/me/favorites`
- `POST /api/users/me/favorites/{movieId}`
- `DELETE /api/users/me/favorites/{movieId}`
- `GET /api/users/me/watched`
- `POST /api/users/me/watched/{movieId}`
- `DELETE /api/users/me/watched/{movieId}`
- `GET /api/users/me/friends`
- `POST /api/users/me/friends/{userId}`
- `DELETE /api/users/me/friends/{userId}`
- `GET /api/users/{userId}/favorites`
- `GET /api/users/me/recommendations`

## Recommendation logic

The app uses a graph-based recommendation approach:
- Content similarity from shared genres / cast / directors around a movie or favorite
- Collaborative signals from users who have similar favorites
- Exclusion of movies already watched or liked by the current user
- Fallback to popular unseen movies when the user has no meaningful graph history yet

### Recommendation score

The number shown on recommendation cards is not the movie’s TMDB rating. It is a relevance score generated from the graph relationship data.

In practice, the score is higher when a movie matches the user’s existing graph interests in stronger ways, such as:
- multiple shared genres with watched or liked movies
- shared actors or directors
- collaborative overlap with friends or users who have similar tastes

This score is used only to rank the recommended results. Titles already marked as watched or favorite are filtered out before ranking, so the score represents the strength of the match, not the movie’s popularity or a user rating.

## Notes

- This project has evolved from a pathfinder-style graph prototype into a user-centric social movie application.
- The backend and frontend both build successfully in the current state.
- For local development, Neo4j and TMDB credentials must be valid in configuration.

## Suggested next steps

- Validate full user flows against real Neo4j data
- Add richer recommendation scoring explanations in the UI
- Expand social features such as friend recommendations and shared watch parties
- Add automated integration tests for auth and recommendation endpoints

- Link to the demo - 
https://github.com/user-attachments/assets/9a414ac0-f66b-4d78-8291-0e5a63bfb5a9




