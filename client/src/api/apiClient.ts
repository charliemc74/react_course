import axios from 'axios'

// One shared axios instance for the whole app, like a configured HttpClient in .NET.
// Every resource's API file (activityApiClient.ts, and later profiles, photos...) uses this,
// so the base URL and any interceptors (auth token, error handling) are set up in one place.
// The base URL comes from .env.development, so a deployed build can point somewhere else.
const apiClient = axios.create({
  baseURL: import.meta.env.VITE_API_URL,
})

export default apiClient
