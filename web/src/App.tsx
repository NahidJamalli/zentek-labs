import { useEffect, useMemo, useState } from 'react';
import type { FormEvent } from 'react';
import './styles.css';

type Product = {
  id: string;
  name: string;
  colour: string;
  price: number;
  createdAt: string;
};

const apiBaseUrl = import.meta.env.VITE_API_BASE_URL ?? 'http://localhost:5215';
const apiKey = import.meta.env.VITE_PRODUCTS_API_KEY ?? 'dev-products-api-key';

export function App() {
  const [products, setProducts] = useState<Product[]>([]);
  const [colour, setColour] = useState('');
  const [name, setName] = useState('');
  const [newColour, setNewColour] = useState('');
  const [price, setPrice] = useState('0');
  const [status, setStatus] = useState('Loading products');

  const productsUrl = useMemo(() => {
    const url = new URL('/api/products', apiBaseUrl);
    if (colour.trim()) {
      url.searchParams.set('colour', colour.trim());
    }

    return url;
  }, [colour]);

  async function loadProducts() {
    setStatus('Loading products');
    const response = await fetch(productsUrl, {
      headers: { 'X-Api-Key': apiKey },
    });

    if (!response.ok) {
      setStatus(`API returned ${response.status}`);
      return;
    }

    const data = (await response.json()) as Product[];
    setProducts(data);
    setStatus(`${data.length} product${data.length === 1 ? '' : 's'} loaded`);
  }

  async function createProduct(event: FormEvent<HTMLFormElement>) {
    event.preventDefault();
    const response = await fetch(new URL('/api/products', apiBaseUrl), {
      method: 'POST',
      headers: {
        'Content-Type': 'application/json',
        'X-Api-Key': apiKey,
      },
      body: JSON.stringify({
        name,
        colour: newColour,
        price: Number(price),
      }),
    });

    if (!response.ok) {
      setStatus(`Create failed with ${response.status}`);
      return;
    }

    setName('');
    setNewColour('');
    setPrice('0');
    await loadProducts();
  }

  useEffect(() => {
    void loadProducts();
  }, [productsUrl]);

  return (
    <main className="shell">
      <section className="toolbar" aria-label="Product controls">
        <div>
          <p className="eyebrow">ZenTekLabs</p>
          <h1>Products</h1>
        </div>
        <label className="filter">
          Colour filter
          <input value={colour} onChange={(event) => setColour(event.target.value)} placeholder="Blue" />
        </label>
      </section>

      <section className="workspace">
        <form className="panel" onSubmit={createProduct}>
          <h2>Create Product</h2>
          <label>
            Name
            <input value={name} onChange={(event) => setName(event.target.value)} minLength={2} required />
          </label>
          <label>
            Colour
            <input value={newColour} onChange={(event) => setNewColour(event.target.value)} minLength={2} required />
          </label>
          <label>
            Price
            <input
              value={price}
              onChange={(event) => setPrice(event.target.value)}
              min="0.01"
              step="0.01"
              type="number"
              required
            />
          </label>
          <button type="submit">Create</button>
        </form>

        <section className="products" aria-live="polite">
          <div className="list-header">
            <h2>Inventory</h2>
            <span>{status}</span>
          </div>
          <div className="table">
            <div className="row heading">
              <span>Name</span>
              <span>Colour</span>
              <span>Price</span>
            </div>
            {products.map((product) => (
              <div className="row" key={product.id}>
                <span>{product.name}</span>
                <span>
                  <i style={{ backgroundColor: product.colour }} />
                  {product.colour}
                </span>
                <span>{product.price.toLocaleString(undefined, { style: 'currency', currency: 'USD' })}</span>
              </div>
            ))}
            {products.length === 0 && <p className="empty">No products match this view.</p>}
          </div>
        </section>
      </section>
    </main>
  );
}
