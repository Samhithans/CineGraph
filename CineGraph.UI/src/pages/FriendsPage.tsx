import { useEffect, useState } from 'react'
import { apiFetch } from '../lib/api'

type User = {
  id: string
  displayName: string
  email: string
}

export function FriendsPage() {
  const [friends, setFriends] = useState<User[]>([])
  const [search, setSearch] = useState('')
  const [results, setResults] = useState<User[]>([])

  useEffect(() => {
    const load = async () => {
      const data = await apiFetch<User[]>('/users/me/friends')
      setFriends(data)
    }

    void load()
  }, [])

  useEffect(() => {
    const timeout = setTimeout(() => {
      if (!search.trim()) {
        setResults([])
        return
      }

      void (async () => {
        try {
          const data = await apiFetch<User[]>(`/users?search=${encodeURIComponent(search)}`)
          setResults(data)
        } catch {
          setResults([])
        }
      })()
    }, 200)

    return () => clearTimeout(timeout)
  }, [search])

  const addFriend = async (userId: string) => {
    await apiFetch(`/users/me/friends/${userId}`, { method: 'POST' })
    const next = await apiFetch<User[]>('/users/me/friends')
    setFriends(next)
  }

  return (
    <div className="page">
      <section className="section-head">
        <div>
          <p className="eyebrow">SOCIAL</p>
          <h2>Friends</h2>
        </div>
      </section>

      <div className="friends-shell">
        <div className="friends-list panel-box">
          <h3>Your friends</h3>
          {friends.length === 0 ? <p className="empty-state">No friends yet.</p> : friends.map((friend) => (
            <div key={friend.id} className="friend-row">
              <div>
                <strong>{friend.displayName}</strong>
                <small>{friend.email}</small>
              </div>
            </div>
          ))}
        </div>

        <div className="friends-search panel-box">
          <h3>Find people</h3>
          <input value={search} onChange={(e) => setSearch(e.target.value)} placeholder="Search users..." />
          <div className="user-results">
            {results.map((user) => (
              <div key={user.id} className="friend-row">
                <div>
                  <strong>{user.displayName}</strong>
                  <small>{user.email}</small>
                </div>
                <button className="small-btn" onClick={() => addFriend(user.id)}>Add</button>
              </div>
            ))}
          </div>
        </div>
      </div>
    </div>
  )
}
