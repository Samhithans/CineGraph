import { useEffect, useState } from 'react'
import { Link } from 'react-router-dom'
import { apiFetch } from '../lib/api'

type Recommendation = {
  movieId: string
  title: string
  posterUrl: string
  voteAverage: number
  score: number
}

export function RecommendationsPage() {
  const [items, setItems] = useState<Recommendation[]>([])
  const [loading, setLoading] = useState(true)

  useEffect(() => {
    const load = async () => {
      try {
        const data = await apiFetch<Recommendation[]>('/users/me/recommendations')
        setItems(data)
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
          <p className="eyebrow">PERSONALIZED</p>
          <h2>Recommended for you</h2>
        </div>
      </section>

      {items.length === 0 ? (
        <p className="empty-state">No recommendations yet. Like or watch a few movies to get started.</p>
      ) : (
        <div className="movie-grid recommendations-grid">
          {items.map((movie) => (
            <Link key={movie.movieId} to={`/movies/${movie.movieId}`} className="movie-card">
              <div className="poster-wrap">
                <img src={movie.posterUrl} alt={movie.title} />
                <span className="rating">{movie.score}</span>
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
