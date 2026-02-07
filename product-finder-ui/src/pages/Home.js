import { useEffect, useState } from "react";
import { getFilters, getProducts } from "../services/api";
import { useNavigate } from "react-router-dom";

export default function Home() {
  const [brands, setBrands] = useState([]);
  const [filters, setFilters] = useState({});
  const [products, setProducts] = useState([]);
  const nav = useNavigate();

  useEffect(() => {
    getFilters().then(r => setBrands(r.data.brands));
  }, []);

  useEffect(() => {
    getProducts(filters).then(r => setProducts(r.data));
  }, [filters]);

  return (
    <div style={{ display:"flex" }}>
      <div style={{ width:"25%" }}>
        <h3>Filters</h3>
        {brands.map(b =>
          <div key={b}>
            <input type="radio" name="brand"
              onChange={() => setFilters({ ...filters, Brand:b })} /> {b}
          </div>
        )}
      </div>

      <div style={{ width:"75%" }}>
        <h3>Products</h3>
        {products.map(p =>
          <div key={p.productId} style={{border:"1px solid #ccc",margin:10}}
               onClick={() => nav(/product/${p.productId})}>
            <b>{p.productName}</b>
            <p>{p.brand}</p>
            <p>₹{p.price}</p>
            <p>{p.shortDescription}</p>
          </div>
        )}
      </div>
    </div>
  );
}