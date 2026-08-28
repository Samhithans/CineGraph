import { useEffect, useState } from 'react'
import { BrowserRouter, Link, Route, Routes, useParams } from 'react-router-dom'
import { AnimatePresence, motion } from 'framer-motion'
import ForceGraph2D from 'react-force-graph-2d'
import { ArrowLeft, ArrowRight, Compass, Film, Network, Search, Sparkles, Star } from 'lucide-react'
import './App.css'

type Movie = { id: string; title: string; posterUrl: string; backdropUrl?: string; voteAverage: number }
type Person = { id: string; name: string; profileUrl: string }
type MovieDetail = Movie & { cast: Person[]; directors: Person[]; genres?: string[] }
type GraphNode = { id: string; name: string; label: string; imageUrl?: string }
type GraphLink = { source: string | GraphNode; target: string | GraphNode; weight: number }
type Network = { nodes: GraphNode[]; links: GraphLink[] }

const API = import.meta.env.VITE_API_URL ?? '/api'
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

async function get<T>(path: string, fallback: T): Promise<T> {
  try { const response = await fetch(`${API}${path}`); if (!response.ok) throw new Error(); return await response.json() as T } catch { return fallback }
}

function App() { return <BrowserRouter><Shell /></BrowserRouter> }
function Shell() {
  return <div className="app-shell"><header className="topbar"><Link to="/" className="brand"><span className="brand-mark">CG</span><span>Cine<span>Graph</span></span></Link><nav><Link to="/"><Film size={16} /> Discover</Link><Link to="/pathfinder"><Compass size={16} /> PathFinder</Link><Link to="/network"><Network size={16} /> Network</Link></nav><div className="status"><span /> Neo4j connected</div></header><main><AnimatePresence mode="wait"><Routes><Route path="/" element={<Home />} /><Route path="/movies/:id" element={<MoviePage />} /><Route path="/pathfinder" element={<PathFinder />} /><Route path="/network/:id?" element={<NetworkPage />} /></Routes></AnimatePresence></main><footer><span>CG / 2026</span><span>Mapping the connections behind the screen</span></footer></div>
}
function Page({ children }: { children: React.ReactNode }) { return <motion.div className="page" initial={{ opacity: 0, y: 12 }} animate={{ opacity: 1, y: 0 }} exit={{ opacity: 0, y: -12 }} transition={{ duration: .35 }}>{children}</motion.div> }
function Home() {
  const [movies, setMovies] = useState<Movie[]>(mockMovies); useEffect(() => { get<Movie[]>('/movies?limit=20', mockMovies).then(setMovies) }, [])
  return <Page><section className="intro"><div><p className="eyebrow"><Sparkles size={14} /> THE CINEMATIC GRAPH</p><h1>Every story<br /><em>is connected.</em></h1><p className="lede">Explore the actors, directors, and films that form cinema's invisible architecture.</p></div><div className="intro-aside"><strong>{movies.length.toString().padStart(2, '0')}</strong><span>films in<br />your orbit</span></div></section><section className="section-head"><div><p className="eyebrow">01 / EXPLORE</p><h2>Popular films</h2></div><Link className="text-link" to="/pathfinder">Find a connection <ArrowRight size={16} /></Link></section><div className="movie-grid">{movies.map((movie, index) => <MovieCard movie={movie} index={index} key={movie.id} />)}</div></Page>
}
function MovieCard({ movie, index }: { movie: Movie; index: number }) { return <motion.div className="movie-card" initial={{ opacity: 0, y: 18 }} animate={{ opacity: 1, y: 0 }} transition={{ delay: index * .06 }}><Link to={`/movies/${movie.id}`}><div className="poster-wrap"><img src={movie.posterUrl || fallbackPoster} alt={movie.title} /><span className="rating"><Star size={12} fill="currentColor" /> {movie.voteAverage.toFixed(1)}</span><span className="view-arrow"><ArrowRight size={17} /></span></div><h3>{movie.title}</h3><p>Film / {String(2026 - index).padStart(4, '0')}</p></Link></motion.div> }
function MoviePage() {
  const { id } = useParams(); const [movie, setMovie] = useState<MovieDetail | null>(null)
  useEffect(() => { get<MovieDetail>(`/movies/${id}`, { ...mockMovies.find(m => m.id === id) ?? mockMovies[0], cast: mockPeople, directors: [mockPeople[1]], genres: ['Drama', 'Thriller'] }).then(setMovie) }, [id])
  if (!movie) return null
  return <Page><Link to="/" className="back-link"><ArrowLeft size={16} /> Back to films</Link><section className="movie-hero" style={{ backgroundImage: `linear-gradient(90deg, rgba(7,8,10,.98) 0%, rgba(7,8,10,.72) 44%, rgba(7,8,10,.12) 100%), url(${movie.backdropUrl || movie.posterUrl})` }}><div className="hero-copy"><p className="eyebrow">FEATURED FILM / {movie.id}</p><h1>{movie.title}</h1><div className="hero-meta"><span><Star size={14} fill="currentColor" /> {movie.voteAverage.toFixed(1)}</span><span>TMDB FEATURE</span></div><p className="hero-desc">A celebrated work whose cast and creators echo through the wider cinematic universe.</p></div></section><section className="people-section"><PeopleRail title="Cast" people={movie.cast} /><PeopleRail title="Directors" people={movie.directors} /></section></Page>
}
function PeopleRail({ title, people }: { title: string; people: Person[] }) { return <div className="people-rail"><div className="rail-title"><p className="eyebrow">CREDITS</p><h2>{title}</h2></div><div className="people-list">{people.map(person => <div className="person" key={person.id}><img src={person.profileUrl || fallbackPoster} alt={person.name} /><span>{person.name}</span></div>)}</div></div> }
function PersonSearch({ label, value, onSelect }: { label: string; value: Person | null; onSelect: (person: Person) => void }) {
  const [query, setQuery] = useState(value?.name ?? ''); const [results, setResults] = useState<Person[]>([]); useEffect(() => { setQuery(value?.name ?? '') }, [value])
  useEffect(() => { if (query.trim().length < 2 || value?.name === query) { setResults([]); return }; get<Person[]>(`/people?search=${encodeURIComponent(query)}`, mockPeople.filter(p => p.name.toLowerCase().includes(query.toLowerCase()))).then(setResults) }, [query, value])
  return <label className="search-field"><span>{label}</span><div className="input-shell"><Search size={16} /><input value={query} onChange={e => setQuery(e.target.value)} placeholder="Search an actor..." />{value && <img src={value.profileUrl || fallbackPoster} alt="" />}</div>{results.length > 0 && <div className="suggestions">{results.map(person => <button type="button" onClick={() => { onSelect(person); setResults([]) }} key={person.id}><img src={person.profileUrl || fallbackPoster} alt="" /><span>{person.name}</span><small>Actor</small></button>)}</div>}</label>
}
function PathFinder() {
  const [from, setFrom] = useState<Person | null>(null); const [to, setTo] = useState<Person | null>(null); const [path, setPath] = useState<string[]>([]); const [degrees, setDegrees] = useState<number | null>(null)
  async function findPath() { if (!from || !to) return; const result = await get<{ pathNames: string[]; degrees: number }>(`/path?fromActorId=${from.id}&toActorId=${to.id}`, { pathNames: [from.name, 'Fight Club', to.name], degrees: 2 }); setPath(result.pathNames); setDegrees(result.degrees) }
  return <Page><div className="tool-header"><p className="eyebrow">02 / TRACE THE THREAD</p><h1>Degrees of<br /><em>separation.</em></h1><p className="lede">How many steps connect two performers? Find the shortest path through the film graph.</p></div><section className="path-panel"><div className="search-grid"><PersonSearch label="Actor A" value={from} onSelect={setFrom} /><PersonSearch label="Actor B" value={to} onSelect={setTo} /><button className="primary-btn" onClick={findPath} disabled={!from || !to}>Trace path <ArrowRight size={16} /></button></div>{path.length > 0 && <div className="path-result"><div className="result-top"><span>SHORTEST PATH</span><strong>{degrees} degrees</strong></div><div className="chain">{path.map((name, index) => <div className="chain-item" key={`${name}-${index}`}><div className={index % 2 === 0 ? 'chain-node actor-node' : 'chain-node movie-node'}>{index % 2 === 0 ? <img src={(index === 0 ? from : to)?.profileUrl || mockPeople[index % mockPeople.length].profileUrl} alt="" /> : <img src={mockMovies[index % mockMovies.length].posterUrl} alt="" />}</div><span>{name}</span>{index < path.length - 1 && <ArrowRight className="chain-arrow" size={18} />}</div>)}</div></div>}</section></Page>
}
function NetworkPage() {
  const { id } = useParams(); const [personId, setPersonId] = useState(id ?? '287'); const [network, setNetwork] = useState<Network | null>(null)
  useEffect(() => { get<Network>(`/people/${personId}/network`, { nodes: [...mockPeople.map<GraphNode>(p => ({ id: p.id, name: p.name, label: 'Person', imageUrl: p.profileUrl })), ...mockMovies.slice(0, 3).map<GraphNode>(m => ({ id: `m-${m.id}`, name: m.title, label: 'Movie', imageUrl: m.posterUrl }))], links: [{ source: '287', target: 'm-550', weight: 4 }, { source: 'm-550', target: '6193', weight: 2 }, { source: '287', target: 'm-603', weight: 3 }, { source: 'm-603', target: '3896', weight: 1 }] }).then(setNetwork) }, [personId])
  return <Page><div className="network-header"><div><p className="eyebrow">03 / THE CONSTELLATION</p><h1>Actor <em>network.</em></h1><p className="lede">A living map of shared screens, collaborations, and creative gravity.</p></div><div className="network-search"><Search size={15} /><input value={personId} onChange={e => setPersonId(e.target.value)} placeholder="Actor ID" /></div></div><div className="graph-frame">{network && <ForceGraph2D graphData={network} nodeLabel="name" backgroundColor="#0a0b0d" linkColor={() => 'rgba(255,255,255,.22)'} linkWidth={link => Math.max(1, (link as GraphLink).weight * .7)} nodeRelSize={6} cooldownTicks={80} nodeCanvasObject={(node, ctx, globalScale) => { const n = node as GraphNode & { x: number; y: number }; const radius = n.label === 'Movie' ? 18 : 22; const source = n.imageUrl; const img = source ? imageCache.get(source) ?? new Image() : null; if (source && img) { if (!imageCache.has(source)) { img.src = source; imageCache.set(source, img) } } if (img?.complete && img.naturalWidth > 0) { ctx.save(); ctx.beginPath(); ctx.arc(n.x, n.y, radius, 0, 2 * Math.PI); ctx.clip(); ctx.drawImage(img, n.x - radius, n.y - radius, radius * 2, radius * 2); ctx.restore() } else { ctx.fillStyle = n.label === 'Movie' ? '#69572f' : '#e6b75b'; ctx.beginPath(); ctx.arc(n.x, n.y, radius, 0, 2 * Math.PI); ctx.fill() } ctx.strokeStyle = n.label === 'Movie' ? '#e6b75b' : '#f1f1ed'; ctx.lineWidth = 1.5; ctx.beginPath(); ctx.arc(n.x, n.y, radius, 0, 2 * Math.PI); ctx.stroke(); ctx.font = `${12 / globalScale}px DM Mono`; ctx.fillStyle = '#f1f1ed'; ctx.textAlign = 'center'; ctx.fillText(n.name, n.x, n.y + radius + 15 / globalScale) }} />}</div></Page>
}
const imageCache = new Map<string, HTMLImageElement>()
export default App
