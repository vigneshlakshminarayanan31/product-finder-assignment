import axios from "axios";
const BASE = "https://localhost:5001/api";

export const getFilters = () => axios.get(${BASE}/filters);
export const getProducts = (data) => axios.post(${BASE}/products/filter, data);
export const getProduct = (id) => axios.get(${BASE}/products/${id});