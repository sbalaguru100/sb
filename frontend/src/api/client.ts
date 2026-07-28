import axios from "axios";

// Shared Axios instance. Base URL comes from the Vite env so the API host is
// configurable per environment. This hand-written client will later be replaced
// by a typed client generated from the backend OpenAPI spec.
export const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_BASE_URL ?? "http://localhost:5090",
  headers: { "Content-Type": "application/json" },
});
