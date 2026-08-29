import { useEffect, useState } from 'react'
import { Link, useParams } from 'react-router-dom'
import { apiFetch } from '../lib/api'

type Movie = {
  id: string
  title: string
  posterUrl: string
  voteAverage: number
}

export function FriendFavoritesPage() {
  const { userId } = useParams()
  const [movies, setMovies] = useState<Movie[]>([])
  const [userName, setUserName] = useState('')

  useEffect(() => {
    if (!userId) return

    const load = async () => {
      const data = await apiFetch<Movie[]>(`/users/${userId}/favorites`)
      setMovies(data)
      const user = await apiFetch<{ displayName?: string }>(`/users?search=${encodeURIComponent(userId)}`)
      setUserName(Array.isArray(user) && user.length ? user[0].displayName : 'Friend')
    }

    void load()
  }, [userId])

  return (
    <div className="page">
      <section className="section-head">
        <div>
          <p className="eyebrow">FRIEND FAVORITES</p>
          <h2>{userName || 'Friend'}'s favorites</h2>
        </div>
      </section>

      {movies.length === 0 ? <p className="empty-state">No favorites shared.</p> : (
        <div className="movie-grid recommendations-grid">
          {movies.map((movie) => (
            <Link key={movie.id} to={`/movies/${movie.id}`} className="movie-card">
              <div className="poster-wrap">
                <img src={movie.posterUrl} alt={movie.title} />
              </div>
              <h3>{movie.title}</h3>
              <p>{movie.voteAverage.toFixed(1)} / 10</p>
            </Link>
          ))}
        </div>
      )}
    </div>
  )
}
