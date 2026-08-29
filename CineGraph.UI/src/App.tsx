import { useEffect, useState } from 'react'
import { BrowserRouter, Link, NavLink, Route, Routes, useParams } from 'react-router-dom'
import { AnimatePresence, motion } from 'framer-motion'
import { ArrowLeft, ArrowRight, Eye, Heart, LogOut, Sparkles, Star } from 'lucide-react'
import './App.css'
import { AuthProvider, useAuth } from './auth/AuthContext'
import { ProtectedRoute } from './components/ProtectedRoute'
import { AuthPage } from './pages/AuthPage'
import { FriendFavoritesPage } from './pages/FriendFavoritesPage'
import { FriendsPage } from './pages/FriendsPage'
import { MyListsPage } from './pages/MyListsPage'
import { RecommendationsPage } from './pages/RecommendationsPage'
import { apiFetch } from './lib/api'

type Movie = { id: string; title: string; posterUrl: string; backdropUrl?: string; voteAverage: number }
type Person = { id: string; name: string; profileUrl: string }
type MovieDetail = Movie & { cast: Person[]; directors: Person[]; genres?: string[] }
type Recommendation = { movieId: string; title: string; posterUrl: string; voteAverage: number; score: number }

const image = 'https://image.tmdb.org/t/p/w500'
const fallbackPoster = `${image}/pB8BM7pdSp6B6Ih7QZ4DrQ3PmJK.jpg`
const mockMovies: Movie[] = [
  { id: '550', title: 'Fight Club', posterUrl: `${image}/pB8BM7pdSp6B6Ih7QZ4DrQ3PmJK.jpg`, backdropUrl: `${image}/hZkgoQYus5vegHoetLkCJzb17zJ.jpg`, voteAverage: 8.4 },
  { id: '603', title: 'The Matrix', posterUrl: `${image}/f89U3ADr1oiB1s9GkdPOEpXUk5H.jpg`, backdropUrl: `${image}/icmmSD4vTTDKOq2vvdulafOGw93.jpg`, voteAverage: 8.2 },
  { id: '680', title: 'Pulp Fiction', posterUrl: `${image}/d5iIlFn5s0ImszYzBPb8JPIfbXD.jpg`, backdropUrl: `${image}/suaEOtk1N1sgg2MTM7oZd2cfVp3.jpg`, voteAverage: 8.5 },
  { id: '155', title: 'The Dark Knight', posterUrl: `${image}/qJ2tW6WMUDux911r6m7haRef0WH.jpg`, backdropUrl: `${image}/nMKdUUepR0i5zn0y1T4CsSB5ez.jpg`, voteAverage: 8.5 },
  { id: '13', title: 'Forrest Gump', posterUrl: `${image}/arw2vcBveWOVZr6pxd9XTd1TdQa.jpg`, backdropUrl: `${image}/3h1JZGDhZ8nzxdgvkxha0qBqi05.jpg`, voteAverage: 8.5 },
  { id: '278', title: 'The Shawshank Redemption', posterUrl: `${image}/9cqNxx0GxF0bflZmeSMuL5tnGzr.jpg`, backdropUrl: `${image}/zfbjgQE1uSd9wiW3gVCwKVQ9j0p.jpg`, voteAverage: 8.7 },
]
const mockPeople: Person[] = [
  { id: '287', name: 'Brad Pitt', profileUrl: `${image}/cckcYc2v0cK2v5rR0d0H9w2wM2q.jpg` },
  { id: '6193', name: 'Leonardo DiCaprio', profileUrl: `${image}/wo2hJpn04vbtmh0T3y3bYvQK0c2.jpg` },
  { id: '3896', name: 'Liam Neeson', profileUrl: `${image}/9mdAq3tI0j4tZ0F6w6j0lU4mO5x.jpg` },
]

function App() {
  return (
    <AuthProvider>
      <BrowserRouter>
        <Shell />
      </BrowserRouter>
    </AuthProvider>
  )
}

function Shell() {
  const { isAuthenticated, logout, session } = useAuth()

  return (
    <div className="app-shell">
      <header className="topbar">
        <Link to="/" className="brand">
          <span className="brand-mark">CG</span>
          <span>Cine<span>Graph</span></span>
        </Link>

        <nav className="main-nav">
          <NavLink to="/">Discover</NavLink>
          {isAuthenticated && <NavLink to="/recommendations">Recommendations</NavLink>}
          {isAuthenticated && <NavLink to="/my-lists">My Lists</NavLink>}
          {isAuthenticated && <NavLink to="/friends">Friends</NavLink>}
        </nav>

        <div className="topbar-actions">
          {isAuthenticated ? (
            <>
              <span className="user-pill">{session?.user.displayName}</span>
              <button className="logout-btn" onClick={logout}>
                <LogOut size={14} />
                Logout
              </button>
            </>
          ) : (
            <Link to="/login" className="login-link">Login</Link>
          )}
        </div>
      </header>

      <main>
        <AnimatePresence mode="wait">
          <Routes>
            <Route path="/" element={<Home />} />
            <Route path="/login" element={<AuthPage />} />
            <Route path="/movies/:id" element={<MoviePage />} />
            <Route path="/recommendations" element={<ProtectedRoute><RecommendationsPage /></ProtectedRoute>} />
            <Route path="/my-lists" element={<ProtectedRoute><MyListsPage /></ProtectedRoute>} />
            <Route path="/friends" element={<ProtectedRoute><FriendsPage /></ProtectedRoute>} />
            <Route path="/friends/:userId/favorites" element={<ProtectedRoute><FriendFavoritesPage /></ProtectedRoute>} />
          </Routes>
        </AnimatePresence>
      </main>

      <footer>
        <span>CG / 2026</span>
        <span>Mapping the connections behind the screen</span>
      </footer>
    </div>
  )
}

function Page({ children }: { children: React.ReactNode }) {
  return (
    <motion.div className="page" initial={{ opacity: 0, y: 12 }} animate={{ opacity: 1, y: 0 }} exit={{ opacity: 0, y: -12 }} transition={{ duration: 0.35 }}>
      {children}
    </motion.div>
  )
}

function Home() {
  const [movies, setMovies] = useState<Movie[]>(mockMovies)
  const [likedMovieIds, setLikedMovieIds] = useState<string[]>([])
  const [watchedMovieIds, setWatchedMovieIds] = useState<string[]>([])
  const { isAuthenticated } = useAuth()

  useEffect(() => {
    const load = async () => {
      try {
        const data = await apiFetch<Movie[]>('/movies?limit=60')
        setMovies(data)
      } catch {
        setMovies(mockMovies)
      }
    }

    void load()
  }, [])

  useEffect(() => {
    if (!isAuthenticated) {
      setLikedMovieIds([])
      setWatchedMovieIds([])
      return
    }

    const loadUserMovieLists = async () => {
      try {
        const [favorites, watched] = await Promise.all([
          apiFetch<Movie[]>('/users/me/favorites'),
          apiFetch<Movie[]>('/users/me/watched'),
        ])
        setLikedMovieIds(favorites.map((movie) => movie.id))
        setWatchedMovieIds(watched.map((movie) => movie.id))
      } catch {
        setLikedMovieIds([])
        setWatchedMovieIds([])
      }
    }

    void loadUserMovieLists()
  }, [isAuthenticated])

  const toggleLike = async (movieId: string) => {
    if (!isAuthenticated) return

    const isLiked = likedMovieIds.includes(movieId)

    try {
      if (isLiked) {
        await apiFetch(`/users/me/favorites/${movieId}`, { method: 'DELETE' })
        setLikedMovieIds((current) => current.filter((id) => id !== movieId))
      } else {
        await apiFetch(`/users/me/favorites/${movieId}`, { method: 'POST' })
        setLikedMovieIds((current) => [...current, movieId])
      }
    } catch (error) {
      console.error('Unable to update like state:', error)
    }
  }

  const toggleWatched = async (movieId: string) => {
    if (!isAuthenticated) return

    const isWatched = watchedMovieIds.includes(movieId)

    try {
      if (isWatched) {
        await apiFetch(`/users/me/watched/${movieId}`, { method: 'DELETE' })
        setWatchedMovieIds((current) => current.filter((id) => id !== movieId))
      } else {
        await apiFetch(`/users/me/watched/${movieId}`, { method: 'POST' })
        setWatchedMovieIds((current) => [...current, movieId])
      }
    } catch (error) {
      console.error('Unable to update watched state:', error)
    }
  }

  return (
    <Page>
      <section className="intro">
        <div>
          <p className="eyebrow"><Sparkles size={14} /> THE CINEMATIC GRAPH</p>
          <h1>Every story<br /><em>is connected.</em></h1>
          <p className="lede">Explore the actors, directors, and films that shape cinema as a living network.</p>
        </div>
        <div className="intro-aside">
          <strong>{movies.length.toString().padStart(2, '0')}</strong>
          <span>films in<br />your orbit</span>
        </div>
      </section>

      <section className="section-head">
        <div>
          <p className="eyebrow">01 / EXPLORE</p>
          <h2>Popular films</h2>
        </div>
      </section>

      <div className="movie-grid">
        {movies.map((movie, index) => (
          <MovieCard
            key={movie.id}
            movie={movie}
            index={index}
            isLiked={likedMovieIds.includes(movie.id)}
            isWatched={watchedMovieIds.includes(movie.id)}
            onToggleLike={toggleLike}
            onToggleWatched={toggleWatched}
          />
        ))}
      </div>
    </Page>
  )
}

function MovieCard({
  movie,
  index,
  isLiked,
  isWatched,
  onToggleLike,
  onToggleWatched,
}: {
  movie: Movie
  index: number
  isLiked: boolean
  isWatched: boolean
  onToggleLike: (movieId: string) => void
  onToggleWatched: (movieId: string) => void
}) {
  const { isAuthenticated } = useAuth()

  return (
    <motion.div className="movie-card" initial={{ opacity: 0, y: 18 }} animate={{ opacity: 1, y: 0 }} transition={{ delay: index * 0.06 }}>
      <Link to={`/movies/${movie.id}`}>
        <div className="poster-wrap">
          <img src={movie.posterUrl || fallbackPoster} alt={movie.title} />
          <span className="rating"><Star size={12} fill="currentColor" /> {movie.voteAverage.toFixed(1)}</span>
          <span className="view-arrow"><ArrowRight size={17} /></span>
        </div>
      </Link>
      <div className="movie-card-body">
        <Link to={`/movies/${movie.id}`} className="movie-card-link">
          <h3>{movie.title}</h3>
          <p>Film / {String(2026 - index).padStart(4, '0')}</p>
        </Link>

        {isAuthenticated && (
          <div className="movie-action-row">
            <button
              type="button"
              className={`movie-action-btn ${isWatched ? 'active' : ''}`}
              onClick={() => onToggleWatched(movie.id)}
              aria-label={isWatched ? `Mark ${movie.title} as not watched` : `Mark ${movie.title} as watched`}
            >
              <Eye size={14} />
              <span>{isWatched ? 'Watched' : 'Watched'}</span>
            </button>

            <button
              type="button"
              className={`movie-action-btn ${isLiked ? 'active' : ''}`}
              onClick={() => onToggleLike(movie.id)}
              aria-label={isLiked ? `Unlike ${movie.title}` : `Like ${movie.title}`}
            >
              <Heart size={14} fill={isLiked ? 'currentColor' : 'none'} />
              <span>{isLiked ? 'Liked' : 'Like'}</span>
            </button>
          </div>
        )}
      </div>
    </motion.div>
  )
}

function MoviePage() {
  const { id } = useParams()
  const { isAuthenticated } = useAuth()
  const [movie, setMovie] = useState<MovieDetail | null>(null)
  const [recommendations, setRecommendations] = useState<Recommendation[]>([])
  const [likedMovieIds, setLikedMovieIds] = useState<string[]>([])
  const [watchedMovieIds, setWatchedMovieIds] = useState<string[]>([])

  useEffect(() => {
    const load = async () => {
      if (!id) return

      try {
        const [detail, related] = await Promise.all([
          apiFetch<MovieDetail>(`/movies/${id}`),
          apiFetch<Recommendation[]>(`/movies/${id}/recommendations`),
        ])
        setMovie(detail)
        setRecommendations(related)
      } catch {
        const fallback = mockMovies.find((entry) => entry.id === id) ?? mockMovies[0]
        setMovie({
          ...fallback,
          cast: mockPeople,
          directors: [mockPeople[1]],
          genres: ['Drama', 'Thriller'],
        })
        setRecommendations([])
      }
    }

    void load()
  }, [id])

  useEffect(() => {
    if (!isAuthenticated || !id) {
      setLikedMovieIds([])
      setWatchedMovieIds([])
      return
    }

    const loadUserMovieLists = async () => {
      try {
        const [favorites, watched] = await Promise.all([
          apiFetch<Movie[]>('/users/me/favorites'),
          apiFetch<Movie[]>('/users/me/watched'),
        ])
        setLikedMovieIds(favorites.map((movie) => movie.id))
        setWatchedMovieIds(watched.map((movie) => movie.id))
      } catch {
        setLikedMovieIds([])
        setWatchedMovieIds([])
      }
    }

    void loadUserMovieLists()
  }, [id, isAuthenticated])

  const toggleLike = async (movieId: string) => {
    if (!isAuthenticated) return

    const isLiked = likedMovieIds.includes(movieId)

    try {
      if (isLiked) {
        await apiFetch(`/users/me/favorites/${movieId}`, { method: 'DELETE' })
        setLikedMovieIds((current) => current.filter((id) => id !== movieId))
      } else {
        await apiFetch(`/users/me/favorites/${movieId}`, { method: 'POST' })
        setLikedMovieIds((current) => [...current, movieId])
      }
    } catch (error) {
      console.error('Unable to update like state:', error)
    }
  }

  const toggleWatched = async (movieId: string) => {
    if (!isAuthenticated) return

    const isWatched = watchedMovieIds.includes(movieId)

    try {
      if (isWatched) {
        await apiFetch(`/users/me/watched/${movieId}`, { method: 'DELETE' })
        setWatchedMovieIds((current) => current.filter((id) => id !== movieId))
      } else {
        await apiFetch(`/users/me/watched/${movieId}`, { method: 'POST' })
        setWatchedMovieIds((current) => [...current, movieId])
      }
    } catch (error) {
      console.error('Unable to update watched state:', error)
    }
  }

  if (!movie) return null

  return (
    <Page>
      <Link to="/" className="back-link"><ArrowLeft size={16} /> Back to films</Link>

      <section className="movie-hero" style={{ backgroundImage: `linear-gradient(90deg, rgba(7,8,10,.98) 0%, rgba(7,8,10,.72) 44%, rgba(7,8,10,.12) 100%), url(${movie.backdropUrl || movie.posterUrl})` }}>
        <div className="hero-copy">
          <p className="eyebrow">FEATURED FILM / {movie.id}</p>
          <h1>{movie.title}</h1>
          <div className="hero-meta">
            <span><Star size={14} fill="currentColor" /> {movie.voteAverage.toFixed(1)}</span>
            <span>{movie.genres?.join(' • ') || 'TMDB FEATURE'}</span>
          </div>
          <p className="hero-desc">A celebrated work whose cast and creators echo through the wider cinematic universe.</p>

          {isAuthenticated && id && (
            <div className="movie-action-row detail-action-row">
              <button
                type="button"
                className={`movie-action-btn ${watchedMovieIds.includes(id) ? 'active' : ''}`}
                onClick={() => toggleWatched(id)}
              >
                <Eye size={14} />
                <span>{watchedMovieIds.includes(id) ? 'Watched' : 'Watched'}</span>
              </button>

              <button
                type="button"
                className={`movie-action-btn ${likedMovieIds.includes(id) ? 'active' : ''}`}
                onClick={() => toggleLike(id)}
              >
                <Heart size={14} fill={likedMovieIds.includes(id) ? 'currentColor' : 'none'} />
                <span>{likedMovieIds.includes(id) ? 'Liked' : 'Like'}</span>
              </button>
            </div>
          )}
        </div>
      </section>

      <section className="people-section">
        <PeopleRail title="Cast" people={movie.cast} />
        <PeopleRail title="Directors" people={movie.directors} />
      </section>

      <section className="recommendation-section">
        <div className="section-head compact-head">
          <div>
            <p className="eyebrow">02 / RELATED</p>
            <h2>Recommended films</h2>
          </div>
        </div>

        {recommendations.length === 0 ? (
          <p className="empty-state">No related recommendations available right now.</p>
        ) : (
          <div className="movie-grid recommendations-grid">
            {recommendations.map((item) => (
              <Link key={item.movieId} to={`/movies/${item.movieId}`} className="movie-card">
                <div className="poster-wrap">
                  <img src={item.posterUrl || fallbackPoster} alt={item.title} />
                  <span className="rating"><Heart size={12} fill="currentColor" /> {item.score}</span>
                </div>
                <h3>{item.title}</h3>
                <p>{item.voteAverage.toFixed(1)} / 10</p>
              </Link>
            ))}
          </div>
        )}
      </section>
    </Page>
  )
}

function PeopleRail({ title, people }: { title: string; people: Person[] }) {
  return (
    <div className="people-rail">
      <div className="rail-title">
        <p className="eyebrow">CREDITS</p>
        <h2>{title}</h2>
      </div>
      <div className="people-list">
        {people.map((person) => (
          <div className="person" key={person.id}>
            <img src={person.profileUrl || fallbackPoster} alt={person.name} />
            <span>{person.name}</span>
          </div>
        ))}
      </div>
    </div>
  )
}

export default App
