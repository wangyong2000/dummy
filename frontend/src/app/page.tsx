'use client'

import { useEffect, useState } from 'react'

export default function Home() {
  const [message, setMessage] = useState('')

  useEffect(() => {
    fetch('http://localhost:5000/api/hello')
      .then(res => res.json())
      .then(data => setMessage(data.message))
  }, [])

  return (
    <main>
      <h1>Next.js Frontend</h1>
      <p>Message from Flask backend: {message}</p>
    </main>
  );
}
