import { useParams } from "react-router-dom";
import { useEffect, useState } from "react";
import { getProduct } from "../services/api";

export default function ProductDetails() {
  const { id } = useParams();
  const [p, setP] = useState(null);

  useEffect(() => {
    getProduct(id).then(r => setP(r.data));
  }, [id]);

  if (!p) return "Loading...";

  return (
    <div>
      <h2>{p.productName}</h2>
      <p>{p.fullDescription}</p>
      <p><b>Price:</b> ₹{p.price}</p>
    </div>
  );
}