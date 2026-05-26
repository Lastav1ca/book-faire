import { useState, useEffect } from 'react';

function App() {
  const [books, setBooks] = useState([]);

  useEffect(() => {
    fetch('http://localhost:5171/api/books')
      .then(res => res.json())
      .then(data => setBooks(data));
  }, []);

  return (
    <div style={{ padding: '20px', fontFamily: 'sans-serif' }}>
      <h1>Sajam knjiga</h1>
      <ul>
        {books.map(book => (
          <li key={book.id}>
            <strong>{book.naslov}</strong> — {book.autor} ({book.godina}) — {book.cena} din
          </li>
        ))}
      </ul>
    </div>
  );
}

export default App;