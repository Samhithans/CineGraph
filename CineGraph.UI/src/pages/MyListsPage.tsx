import { useEffect, useState } from 'react'
import { apiFetch } from '../lib/api'
import { Link } from 'react-router-dom'

type Movie = {
  id: string
  title: string
  posterUrl: string
  backdropUrl?: string
  voteAverage: number
}

export function MyListsPage() {
  const [favorites, setFavorites] = useState<Movie[]>([])
  const [watched, setWatched] = useState<Movie[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const load = async () => {
      try {
        const [fav, seen] = await Promise.all([
          apiFetch<Movie[]>('/users/me/favorites'),
          apiFetch<Movie[]>('/users/me/watched'),
        ])
        setFavorites(fav)
        setWatched(seen)
      } finally {
        setLoading(false)
      }
    }

    void load()
  }, [])

  if (loading) {
    return <div className="page"><p className="eyebrow">LOADING</p></div>
  }

  return (
    <div className="page">
      <section className="section-head">
        <div>
          <p className="eyebrow">MY LISTS</p>
          <h2>Favorites & watched</h2>
        </div>
      </section>

      <div className="list-grid">
        <Panel title="Favorites" movies={favorites} />
        <Panel title="Watched" movies={watched} />
      </div>
    </div>
  )
}

function Panel({ title, movies }: { title: string; movies: Movie[] }) {
  return (
    <div className="list-panel">
      <h3>{title}</h3>
      {movies.length === 0 ? <p className="empty-state">No titles yet.</p> : (
        <div className="mini-grid">
          {movies.map((movie) => (
            <Link key={movie.id} to={`/movies/${movie.id}`} className="mini-card">
              <img src={movie.posterUrl} alt={movie.title} />
              <span>{movie.title}</span>
            </Link>
          ))}
        </div>
      )}
    </div>
  )
}
